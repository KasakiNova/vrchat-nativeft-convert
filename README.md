# VRChat NativeFT Convert

English · [Simplified Chinese](README.zh-CN.md)

Migrate a VRChat avatar from legacy OSC or VRCFaceTracking inputs to **VRChat Native Face Tracking (NativeFT)**. This agent skill uses Unity MCP to trace what drives the avatar, preserve its controls, and compare a reusable Prefab against the original.

## Quick start

1. Install this repository as a folder named `vrchat-nativeft-convert` in a skills directory your agent scans. Keep [SKILL.md](SKILL.md), `references/`, `scripts/`, and `templates/` together. For agents using `~/.agents/skills`:

   ```sh
   git clone https://github.com/KasakiNova/vrchat-nativeft-convert.git ~/.agents/skills/vrchat-nativeft-convert
   ```

2. Open your avatar project in Unity. Use an Avatars SDK with NativeFT support and keep the original tracking packages installed for comparison. Connect your agent to the correct Unity Editor through **Unity MCP**. Install [Bun](https://bun.sh/) for the included scripts. Reload the agent's skills if necessary.
3. Start with a read-only inspection. Replace `MyAvatar` with the exact hierarchy path or a project-relative Prefab path.

   > Use vrchat-nativeft-convert to inspect MyAvatar. Identify the eye and mouth drivers, record the current controls and sync cost, and report migration risks. Do not save changes.

4. Request a conversion when the source and target are clear.

   > Use vrchat-nativeft-convert to migrate MyAvatar to NativeFT. Keep the original, preserve the sliders and switches, and compare the exported Prefab with the original. Report any differences. Do not upload.

## What you get

The default output directory is `Assets/NativeFT_Convert/<Avatar Name>/`. You can specify another folder under `Assets/`. A completed migration includes a reusable Prefab, its supporting assets, and a [before/after report](templates/conversion-report.md) covering animation layers, parameters, clips, and sync cost. Keep any required Editor adapters and package dependencies with the deliverable.

The skill handles [static Hash-style controllers](references/hash-conversion.md) and [TriturboFT build-time setups](references/triturboft-conversion.md). For unfamiliar or mixed systems it traces each subsystem before choosing a strategy. The [NDMF adapter](templates/ndmf-nativeft-adapter.cs) requires a matching controller layout. Adapt it before installing it in a project.

## Verification

Run the standalone checks from the repository root:

```sh
bun scripts/self-check.js
```

This checks sample generation, expression math, and input validation. Avatar playback requires Unity MCP. The [test guide](references/acceptance-criteria.md) covers 522 eye poses, 357 facial samples, independent input keys, gain and smoothing, and local versus remote behavior. The C# files under `scripts/` are fragments assembled by [unity.js](scripts/unity.js); keep them outside Unity's Assets folder.

A matching Unity preview cannot confirm hardware reception or remote sync. Use [read-only OSCQuery diagnostics](references/runtime-oscquery.md) to investigate live input, and verify visible behavior in VRChat. Uploads require a separate explicit request.

## License

[MIT](LICENSE) · Copyright © 2026 KasakiNova. Third-party avatars, plugins, and SDKs retain their own licenses.
