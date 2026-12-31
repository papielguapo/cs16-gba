# CS 1.6 for Game Boy Advance

**[Download the English / Spanish ROM · 32 MiB](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/CS16-GBA-EN-ES.gba)** · [Leer en español](README.es.md) · [Watch on YouTube](https://youtu.be/SCmvJp9FAH4)

**Press L on the main menu to switch between English and Spanish.** The game starts in Spanish and saves your choice. The language setting covers menus, controls, match messages and the HUD. Voice clips and embedded artwork are unchanged.

Play Dust II against bots, rescue four hostages on Assault or set up a 2v2 match with friends. Link4 includes nine maps and supports two to four systems. Link play has been tested in emulation and still needs verification on physical hardware.

<p align="center">
  <a href="https://youtu.be/SCmvJp9FAH4"><img src="img/link4/portada.png" width="46%" alt="Watch the Game Boy Advance gameplay video"></a>
  <a href="https://youtu.be/SCmvJp9FAH4?t=94"><img src="img/link4/dust2.png" width="46%" alt="Watch a 2v2 round on Dust II"></a>
</p>

[Quick start](#quick-start) · [Controls](#controls) · [Armory](#armory) · [Maps](#maps) · [Game modes](#game-modes) · [Cable Link](#cable-link) · [Tools](#windows-tools) · [Performance](#performance)

## Quick start

1. Open `CS16-GBA-EN-ES.gba` in mGBA. Press a button to skip the [intro](img/intro.gif). Press **L** for English, then **A** on **New game**.
2. On **Map**, press **← / →** to change maps. Press **Select** for the overview and **B** to return. Press **↑** from Map to jump to **Mode**.
3. Try **Dust II**, **Classic / 8** and **3 vs 3**. Press **A** and choose a side. Terrorists (T) start with an AK-47 and Glock 18. Counter-Terrorists (CT) start with an M4A1 and USP.
4. In the shop, switch categories with **← / →**, select an item with **↑ / ↓** and press **A** to buy. Press **Start** to join the round.

| Main menu | Match setup | Shop |
|:---:|:---:|:---:|
| ![English menu](img/link4/en-menu.png) | ![Setup](img/link4/en-setup.png) | ![Shop](img/link4/en-buy.png) |

Back up your battery save before upgrading. To keep your profile, copy the old `.sav` file to `CS16-GBA-EN-ES.sav` next to the new ROM. Start from a fresh boot. Avoid loading save states from other versions.

## Controls

| In a match | Action |
|---|---|
| ↑ / ↓ and ← / → | Move forward or backward and turn |
| Hold L + ↑ / ↓ | Aim up or down |
| Hold L + ← / → | Strafe |
| Tap L | Center the view or cycle zoom levels |
| Hold L without a direction | Use [aim assist](#aim-assist) if enabled |
| A / hold B | Jump / crouch. Combine for a crouch jump |
| R | Fire. Hold to prime a grenade and release to throw |
| L + R together without a direction | Toggle the M4A1 or USP suppressor, or toggle three-round burst on the Glock 18 or FAMAS |
| Tap Select / L + Select | Cycle weapons / switch to the previous weapon |
| Hold Select | Reload, use C4 or rescue hostages |
| Start | Pause, check the map or resume. Press L while paused for scores |
| R / L while spectating | Switch teammates / toggle first-person and chase cameras |

### Picking up weapons

When **SEL > AK-47** appears, release the trigger, wait for the current animation to finish and press **Select + →**. You get the loaded magazine and reserve ammo. Your previous weapon in that slot drops to the ground. This also works in Link play. [Watch P4 swap an M4A1 for an AK-47](https://youtu.be/SCmvJp9FAH4?t=103).

Under **Profile → Weapon pickup**, choose **Manual** to decide each time, **Empty** to fill empty slots or **Better** to also accept higher-priced weapons. Gun Game and the shooting range use their own loadouts.

### Select shortcuts

Hold **Select**, then tap the second button 0.1 to 0.25 seconds later. For pickup, you can press both buttons together when prompted.

| Second button | Action |
|---|---|
| R | Draw the knife or switch back |
| A | Drop your primary weapon or pistol while idle in local play |
| B | Drop C4 for another T to pick up |
| → / ← | Pick up the indicated weapon / inspect your weapon |
| ↑ / ↓ | Toggle quiet walking / turn 180° |

### Aim assist

Press **R** on the main menu. Set **Aim assist L** to **Low**, **Medium** or **High** and press **A** to save. Line up horizontally with an enemy and hold **L** without pressing the D-pad for about 0.3 seconds. When **LOCKED** appears, the game adjusts your vertical aim. Keep holding L and press R to fire. Smoke blocks detection. Aim assist is disabled in Link play.

In local play, press **Start**, then **A** to adjust crosshair shape, color, size, width, gap and outline. While paused, use **← / →** to order bots to follow, hold a position or attack an objective.

| Crosshair | Profile | Team orders |
|:---:|:---:|:---:|
| ![Crosshair settings](img/link4/en-crosshair.png) | ![Sensitivity and aim assist](img/link4/en-profile.png) | ![Team orders](img/link4/en-pause.png) |

## Armory

Try 24 firearms, a knife, three grenade types, C4 and a shield with a USP. Use **↑ / ↓** to switch categories and **← / →** to choose a weapon. **R** previews an attack. **L** previews reloading or drawing. On the knife, press **Select** to switch between **Classic** and **Butterfly Vanilla**.

| Classic | Butterfly Vanilla | Inspection |
|:---:|:---:|:---:|
| ![Classic knife](img/link4/clasico.png) | ![Butterfly selection](img/link4/vanilla.png) | ![Butterfly inspection](img/link4/butterfly.png) |

Press **R** on the main menu to change your finish. Amber, Glacier and Ruby unlock at 3, 12 and 30 kills. Press **R** again to see weapon stats and challenges.

### Scopes and suppressors

- **AUG and SG 552** toggle between normal and 2× zoom with **L**. The weapon stays visible.
- **AWP, Scout, G3SG1 and SG 550** cycle through normal, 2× and 4×. The black scope reticle replaces your custom crosshair.
- **M4A1 and USP** remember their suppressor settings separately. Release L if using aim assist, then press **L + R** together without touching the D-pad.

| AUG at 2× | AWP at 4× | Suppressed M4A1 |
|:---:|:---:|:---:|
| ![AUG](img/link4/aug.png) | ![AWP scope](img/link4/awp.png) | ![Suppressed M4A1](img/link4/m4.png) |

Grenades bounce. HE damages nearby players, flashbangs blind them and [smoke](img/link4/smoke.png) blocks vision for players and bots. You can carry one HE, two flashbangs and one smoke grenade.

## Maps

| Dust II · `de_dust2` | Inferno · `de_inferno` | Aztec · `de_aztec` |
|:---:|:---:|:---:|
| ![Dust II](img/link4/dust2.png) | ![Inferno](img/link4/inferno.png) | ![Aztec](img/link4/aztec.png) |
| **Nuke · `de_nuke`** | **Train · `de_train`** | **Dust · `de_dust`** |
| ![Nuke](img/link4/nuke.png) | ![Train](img/link4/train.png) | ![Dust](img/link4/dust.png) |
| **Italy · `cs_italy`** | **Vertigo · `de_vertigo`** | **Assault · `cs_assault`** |
| ![Chicken on Italy](img/link4/italy.png) | ![Vertigo](img/link4/vertigo.png) | ![Assault warehouse](img/link4/assault.png) |

**Bomb defusal.** On the seven `de_` maps, stand still at A or B with C4 and hold **Select** for 3 seconds to plant. As a CT, hold **Select** near the bomb for 10 seconds to defuse it, or 5 seconds with a kit.

**Hostage rescue.** On Italy and Assault, CTs hold **Select** near the [four hostages](img/link4/rescate.png) and cover their escape. The overview marks hostages with **H** and the rescue zone with **R**. In Link play these two maps use elimination rules.

## Game modes

| Local mode | Objective |
|---|---|
| Classic | Win 8 or 16 rounds with your team |
| Deathmatch | Reach 20 kills or finish with more kills than deaths |
| Gun Game | Get one kill with each of ten weapons, from the Glock to the knife |
| Survival | Survive waves with resupplies and a tougher leader every third wave |
| Accuracy | Land at least 15 of 20 shots in 60 seconds |
| Speed | Get 10 kills with firearms in 30 seconds |
| Competitive | Win 9 rounds. Switch sides after round 8 and play a tiebreaker at 8–8 |
| Tournament | Win two rounds per map in the quarterfinal, semifinal and final against Falcon, Cobra and Titan |
| Training | Practice on targets without affecting your weapon stats |

## Cable Link

For **2v2 without bots**, use four GBAs running the same ROM version and three GBA Game Link cables with the official setup. Connect the cables with the consoles powered off. The [Link4 guide in Spanish](Guia-Link4.md) includes a wiring diagram link and team combinations with bots.

1. Open **Cable Link / 2P** on each console. Despite the menu label, the lobby supports **2, 3 or 4 players**.
2. Select the same console count on each system with **← / →**. Choose a preferred team with **↑ / ↓** and press **A**.
3. P1 selects the map, team size, starting money and round time. In a four-player 2v2 with everyone on **Auto**, P1 and P3 play T, while P2 and P4 play CT.
4. Check the teams and press **A**. Everyone buys equipment and presses **Start**. The round starts when all players are ready.

**Start** pauses for everyone. While paused, **B** ends the session for everyone. If you disconnect, return to the main menu and create a new room.

![Four-player lobby, teams, weapon pickup and scoreboard in mGBA](Link4-GBA.png)

## Windows tools

**[Download the original Link4 ROM for both tools](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/CS16-GBA.gba)** · [Arcos P5 and Skin Studio for Windows x64](https://github.com/papielguapo/cs16-gba/releases/download/arcos-p5-v1.0.0/Arcos-P5-Skin-Studio-win64.zip) · [Individual downloads](https://github.com/papielguapo/cs16-gba/releases/tag/arcos-p5-v1.0.0)

Both tools require .NET Framework 4.8 and use Spanish labels. Start each tool with the original `CS16-GBA.gba`. The current tools reject the bilingual ROM and cannot apply one patch on top of the other.

### CS Arcos P5

Run `Arcos-P5.exe` to create a copy with **cs_arcos** in place of Assault. Choose classic hostages or four custom adult characters in underwear. Go up to the fifth floor and hold **Select** near each group to start the rescue. Everyone in a Link session must use the same patched copy. The rescue was tested with two and four emulated systems.

### Skin Studio

**[Download the editor](https://github.com/papielguapo/cs16-gba/releases/download/skin-studio-v1.0.0/CS16-Skin-Studio.exe)** · [Editor with original ROM](https://github.com/papielguapo/cs16-gba/releases/download/skin-studio-v1.0.0/CS16-Skin-Studio-win64.zip) · [Spanish guide and source](skin-studio/)

Open the original Link4 ROM and drag in a CS 1.6 `v_*.mdl` file or ZIP. Choose a weapon slot. Click **Calcular** to check capacity and **Compilar ROM** to save a new copy. In that copy, open **Armería**, choose the weapon and press **Select** to cycle through skins. The game remembers your choice.

<a href="skin-studio/"><img src="img/link4/studio.png" width="840" alt="Butterfly preview with position and animation controls"></a>

| Classic knife | Butterfly Vanilla | Imported Butterfly Fade |
|:---:|:---:|:---:|
| ![Classic](img/link4/skin-classic.png) | ![Vanilla](img/link4/skin-vanilla.png) | ![Fade](img/link4/skin-fade.png) |

Import up to 15 variants per weapon if space permits. Choose one player model per side in Windows. **Ampliar espacio** frees space by reusing some frames in stock reload and draw animations. The screenshots show tests with models by alton1k and crazyPigeon. Their skin packs are not included.

## Video

**[I Put Counter-Strike 1.6 on Game Boy Advance](https://youtu.be/SCmvJp9FAH4)** has English narration and subtitles. The recording shows the original Spanish interface.

| Time | Chapter |
|---|---|
| [0:00](https://youtu.be/SCmvJp9FAH4?t=0) | The 32 MiB ROM and intro |
| [0:12](https://youtu.be/SCmvJp9FAH4?t=12) | Crosshair settings, aiming and movement |
| [0:22](https://youtu.be/SCmvJp9FAH4?t=22) | Shopping, bot orders and the 20-shot challenge |
| [0:34](https://youtu.be/SCmvJp9FAH4?t=34) | Butterfly knife, AK recoil and M4A1 suppressor |
| [0:52](https://youtu.be/SCmvJp9FAH4?t=52) | AWP zoom, HE, flashbang and smoke. **Bright flash around 1:04** |
| [1:12](https://youtu.be/SCmvJp9FAH4?t=72) | All nine maps, chickens on Italy and hostage rescue on Assault |
| [1:34](https://youtu.be/SCmvJp9FAH4?t=94) | Four-player 2v2 and weapon pickup |
| [1:50](https://youtu.be/SCmvJp9FAH4?t=110) | Planting and defusing at B |

Footage and screenshots were captured in mGBA. Some scenes use preset positions and inventories. The 2v2 demonstration simulates a link between four emulator instances. Sound generated the English narration and original music.

[Earlier Dust II video with sound](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/video/CS16-GBA-Dust2.mp4) shows an older ROM build. **Bright flash at 0:50.**

## Performance

| Original Link4 test in mGBA | Nine-map average |
|---|---:|
| Single-player movement | 15.58 FPS |
| Single-player combat | 15.85 FPS |
| Turning with four simulated players | 13.38 FPS |

**Sustained 30 FPS remains a goal.** The counter can rise when the camera is stationary. See the [per-map benchmarks in Spanish](Guia-Link4.md#rendimiento-en-los-nueve-mapas) for routes and measurements.

All 630 reference views matched the Competitive build in scene color and depth. One Train interface comparison showed a different radar dot and radio notification. Across 16 simulated Link tests, all 38,094 position comparisons matched. Simulation excludes physical cable transmission time.

<details>
<summary>Verify the ROM downloads</summary>

Both files are 33,554,432 bytes. Compare the SHA-256 hash of your unmodified download with the corresponding value below.

```text
7394a06f615f3fe178f6f473472d178f442d2668af82765bec43a4773979137d  CS16-GBA-EN-ES.gba
dc20d61934476b99237678f3330c5e3f8fded4e7dac221bb1a139d6d6b1ebb37  CS16-GBA.gba
```

</details>

Fan project by papielguapo. Unaffiliated with Valve or Nintendo. Counter-Strike and its maps, models, textures and sounds belong to their respective owners.
