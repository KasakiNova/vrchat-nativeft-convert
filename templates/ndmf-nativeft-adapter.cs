using System;
using System.Collections.Generic;
using System.Linq;
using nadena.dev.ndmf;
using UnityEditor.Animations;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

[assembly: ExportsPlugin(typeof(NativeFTConversion.TriturboNativeFTAdapter))]

namespace NativeFTConversion
{
    public sealed class TriturboNativeFTAdapter : Plugin<TriturboNativeFTAdapter>
    {
        public override string QualifiedName => "nativeft.triturbo.migration";
        public override string DisplayName => "Triturbo NativeFT";
        const string Input = "ConvertedFT/";
        const string Legacy = "FT/v2/";

        protected override void Configure()
        {
            InPhase(BuildPhase.Optimizing).AfterPlugin("nadena.dev.modular-avatar")
                .Run("Connect native tracking to TriturboFT", ConvertInputs);
        }

        static void ConvertInputs(BuildContext ctx)
        {
            var avatar = ctx.AvatarRootObject.GetComponent<VRCAvatarDescriptor>();
            if (!avatar || !avatar.enableFaceTracking || avatar.faceTrackingParameterBehaviors == null) return;
            var inputs = new HashSet<string>(avatar.faceTrackingParameterBehaviors
                .Where(b => b.targetMode == VRCAvatarDescriptor.ParameterBehaviorTargetMode.ForwardToAnimator
                    && b.outputParameterName != null && b.outputParameterName.StartsWith(Input, StringComparison.Ordinal))
                .Select(b => b.outputParameterName));
            if (inputs.Count == 0) return;

            var fx = avatar.baseAnimationLayers.Single(l => l.type == VRCAvatarDescriptor.AnimLayerType.FX)
                .animatorController as AnimatorController;
            var ep = avatar.expressionParameters;
            if (!fx || !ep || !ctx.IsTemporaryAsset(fx) || !ctx.IsTemporaryAsset(ep))
                throw new InvalidOperationException("Triturbo NativeFT requires Modular Avatar's merged FX and parameters.");

            var layers = fx.layers.Where(l => l.name != "FT/v2/TongueX Control" && l.name != "FT/v2/TongueY Control").ToArray();
            var tracking = layers.Where(l => l.name == "Quantization Parameters").ToArray();
            if (tracking.Length != 2) throw new InvalidOperationException("Expected eye and mouth input layers.");

            // TriturboFT's OSC state takes over the eyes, suppressing NativeFT gaze and blinks.
            var eyes = layers.Single(l => l.name == "Eye Tracking State").stateMachine.states
                .Single(s => s.state.name == "Eye Tracking Enable").state.behaviours
                .OfType<VRCAnimatorTrackingControl>().Single();
            if (!ctx.IsTemporaryAsset(eyes)) throw new InvalidOperationException("Shared eye tracking control");
            eyes.trackingEyes = VRC.SDKBase.VRC_AnimatorTrackingControl.TrackingType.Tracking;
            var used = new HashSet<string>();
            var required = new HashSet<string>();
            var visited = new HashSet<BlendTree>();
            string Route(string name)
            {
                if (string.IsNullOrEmpty(name)) return name;
                if (name.StartsWith(Legacy, StringComparison.Ordinal))
                {
                    name = Input + name.Substring(Legacy.Length);
                    required.Add(name);
                }
                used.Add(name);
                return name;
            }
            void Bind(BlendTree tree)
            {
                if (!tree || !visited.Add(tree)) return;
                if (!ctx.IsTemporaryAsset(tree)) throw new InvalidOperationException("Unexpected shared input tree: " + tree.name);
                tree.blendParameter = Route(tree.blendParameter);
                tree.blendParameterY = Route(tree.blendParameterY);
                var children = tree.children;
                for (int i = 0; i < children.Length; i++)
                {
                    children[i].directBlendParameter = Route(children[i].directBlendParameter);
                    Bind(children[i].motion as BlendTree);
                }
                tree.children = children;
            }

            foreach (var layer in tracking)
            {
                var states = layer.stateMachine.states.Select(s => s.state).ToArray();
                var local = (BlendTree)states.Single(s => s.name == "Local").motion;
                var remote = (BlendTree)states.Single(s => s.name == "Remote").motion;
                if (!ctx.IsTemporaryAsset(remote)) throw new InvalidOperationException("Shared remote tree");
                Bind(local);
                // NativeFT supplies both peers. Reuse the generated scale and linked curves, but keep remote smoothing.
                var children = local.children;
                for (int i = 0; i < children.Length; i++)
                {
                    var t = children[i].motion as BlendTree;
                    if (!t || !t.blendParameter.StartsWith("FT/Local/", StringComparison.Ordinal)) continue;
                    var smooth = UnityEngine.Object.Instantiate(t);
                    smooth.name = t.name + " Remote";
                    smooth.blendParameter = t.blendParameter.Replace("FT/Local/", "FT/Remote/");
                    ctx.AssetSaver.SaveAsset(smooth);
                    children[i].motion = smooth;
                }
                remote.children = children;
                layer.name = local.children.Any(c => c.motion.name == "JawOpen_Root") ? "NativeFT Mouth Input" : "NativeFT Eye Input";
            }
            fx.layers = layers;
            var parameters = new List<AnimatorControllerParameter>();
            foreach (var p in fx.parameters)
            {
                if (p.name.StartsWith(Legacy, StringComparison.Ordinal))
                {
                    string name = Input + p.name.Substring(Legacy.Length);
                    if (!inputs.Contains(name)) continue;
                    p.name = name;
                }
                if (p.name.StartsWith("Generated/FT/v2/", StringComparison.Ordinal) && !used.Contains(p.name)) continue;
                parameters.Add(p);
            }
            if (!required.IsSubsetOf(inputs) || !inputs.IsSubsetOf(used) || !inputs.IsSubsetOf(parameters.Where(p => p.type == AnimatorControllerParameterType.Float).Select(p => p.name)))
                throw new InvalidOperationException("Incomplete Triturbo NativeFT input bindings. Check the HD channel settings.");
            fx.parameters = parameters.ToArray();
            // The manual tongue puppet previously sent its axes via the removed OSC bit drivers.
            ep.parameters = ep.parameters.Where(p => !p.name.StartsWith(Legacy, StringComparison.Ordinal)).ToArray();
            foreach (var p in ep.parameters)
                if (p.name == "TongueControlActive" || p.name == "TongueXControl" || p.name == "TongueYControl") p.networkSynced = true;
        }
    }
}
