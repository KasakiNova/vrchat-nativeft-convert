# Read-only in-client verification

1. Confirm that the current user has loaded the intended avatar. Use only the authorized local VRChat OSCQuery HTTP service. Obtain its current port from the VRChat-Client service announcement or the client's startup log. It may change at every launch. Do not guess a fixed address, scan ports, or substitute an OSC UDP port for HTTP. Query only required keys for the target. Do not enumerate accounts or send OSC writes. If the service is unavailable, report it.
2. Use Unity MCP to compare the target's `PipelineManager.blueprintId` with `/avatar/change` locally. Report only whether they match. A match confirms the blueprint, not the deployed revision. Stop attributing readings to this target on a mismatch. Keep identifiers out of the skill, report, and command line. Check defaults, saved settings, and eye and mouth switches, then arrange straight gaze, four directions, blinking, jaw opening, and return to neutral.
3. Take the actual forwarded parameter names from the build, preserving case and slashes. Add UserEyeTracking, UserFaceTracking, the actual menu switches, smoothing, and any readable internal values. Use the [read-only sampler](../scripts/oscquery-check.js). Standalone CLI: `bun scripts/oscquery-check.js <verified-http-port> UserEyeTracking UserFaceTracking <actual-eye-and-mouth-keys...>`. The CLI does not know the Unity target. Verify the blueprint separately when `confirmed=null`. In Bun, you can instead call `await sample({port,keys,count:20,interval:250,matches:async id=>…})` with a local comparison callback that returns only a boolean. The sampler does not return the blueprint ID. Discard the batch if the active avatar changes.
4. Compare valid sample counts, distinct values (`unique`), minima, maxima, and missing readings for each key. Hidden, missing, write-only, denied, and timed-out values are not zero. A write-only raw input stream cannot establish device readings through OSCQuery. Changes across 20 samples show forwarding activity, not correct direction or visuals. Sample each action separately and compare it with observed motion.

| Symptom | Next discriminating check |
| --- | --- |
| Neither eyes nor mouth receive data | Check the blueprint and revision, native protocol support at the source, permissions, enable state, sender, and active mode. |
| Mouth changes but gaze and lids stay at neutral | Check the real eye source, Tracking Control in the enabled state, Eye Gaze Mode, Eyelids Type, and forwarding. Successful manual Animator injection does not rule out upstream failures. |
| Forwarded values change but intermediate axes do not | Inspect extreme smoothing, zero gain, gates, layers writing back values, and build-time renaming. |
| Axes change but eyes are frozen or protrude | Check FX and bone ownership, lid correctives, and shaders. Run the eye isolation test. |
| Only remote behavior is wrong | Check local and remote smoothing separately, replacement of legacy encoding, manual puppet sync, and an actual remote observer. |

After the user confirms the fixed revision was uploaded and selected, repeat the same action sequence.
