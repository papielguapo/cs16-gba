# Skin Studio 2 for Windows x64

[Download the editor](https://github.com/papielguapo/cs16-gba/releases/download/world-v2.0.0/CS16-Skin-Studio.exe) · [ROM and editor](https://github.com/papielguapo/cs16-gba/releases/download/world-v2.0.0/CS16-GBA-Windows.zip)

Use Windows x64 with .NET Framework 4.8. Put the clean CS16-GBA.gba next to the executable or choose **Change ROM**. Keep the original file and back up your save.

1. Drop a CS 1.6 first-person v_*.mdl or ZIP onto the window. Choose a weapon slot and preview each animation. Adjust scale, position and sampling. Add multiple skins to switch between them with **Select** in the Armory.
2. Optionally select **Add spray** or drop a PNG, JPEG or BMP. A spray alone also works. The editor fits it inside 32 × 32 pixels and converts colors to GBA RGB555 with binary transparency. Images must fit within 16 MiB and 16 megapixels. Use a transparent PNG for clean edges.
3. Choose **Calculate** to check space. **Expand space** reuses poses. Choose **Build ROM** to write a new 32 MiB copy. Save skin collections as .cspack files. Reattach the spray separately each session.
4. Face a nearby wall and hold **Select** while tapping **Start**. One spray is visible at a time on your own screen. Placing another replaces it. The next round clears it. Link does not send the image or placement to other systems.

## Build the editor

Run `./build.ps1` from PowerShell in this source directory. The script embeds the supplied Link4.engine resource. The historical arm.patch documents the original skin changes only. Regenerating the engine resource with engine.py requires the original Link4 base and a separate compiled game tree. Neither is needed to compile the editor.
