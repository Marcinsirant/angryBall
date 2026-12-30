# Credits and licences

## Created for this project (no third-party licence)

All of these are generated in code or authored in the Unity project by this repository's contributors.

| Asset | Where |
| --- | --- |
| Rounded button/panel sprites, circle, star, logo ball, gradients (generated textures) | `Assets/Script/UIKit.cs`, `Assets/Script/GameUI.cs` |
| Logo, app icons (legacy and adaptive), Play feature graphic (drawn with Pillow using Lilita One) | `tools/make_branding.py`, `docs/brand/`, `Assets/Icons/` |
| Menu style mockups (HTML/CSS, Lilita One, Fredoka, Baloo 2, Rubik, Sigmar One from Google Fonts, OFL) | `docs/design/` |
| Palette materials (slab, walls, arrow, ball), procedural sky, post-processing profile | `Assets/Materials/Style/`, `Assets/Editor/VisualOverhaul.cs` |
| Particle texture and material, trail, impact bursts | `Assets/Resources/FX/`, `Assets/Script/GameUI.cs` (`Juice`) |
| Six ball types (sphere, eyes, accent band, shop icons), floating-island undersides, clouds, mushroom bumpers, spring and boost pads | `Assets/Script/BallCatalog.cs`, `Assets/Script/Fairy.cs` |
| URP render pipeline assets (Mobile and PC) | `Assets/Settings/` (derived from the Unity URP template, Unity Companion License) |

## Third-party assets that are free for commercial use

| Asset | Author | Licence | Where |
| --- | --- | --- | --- |
| Lilita One (font) | Juan Montoreano, via Google Fonts | SIL Open Font License 1.1 | `Assets/Resources/Fonts/` (licence text: `OFL.txt` there) |
| Rubik Bold (UI font) | The Rubik Project Authors, via Google Fonts | SIL Open Font License 1.1 | `Assets/Resources/Fonts/Rubik-Bold.ttf` (licence text: `OFL.txt` there) |
| Game icons (expansion) | Kenney (kenney.nl) | CC0 1.0 | `Assets/gameicons-expansion/` |
| UI Audio sound effects | Kenney (kenney.nl) | CC0 1.0 | `Assets/kenney_uiaudio/` |
| Sigmar One (font, used by the existing menu) | Vernon Adams, via Google Fonts | SIL Open Font License 1.1 | `Assets/TextMesh Pro/` |
| Liberation Sans (TextMesh Pro default font) | Red Hat | SIL Open Font License 1.1 | `Assets/TextMesh Pro/Fonts/` |
| Unity packages (URP, uGUI, TextMesh Pro, Input) | Unity Technologies | Unity Companion License / Unity package licence | `Packages/manifest.json` |

## Removed third-party packs

The old Asset Store packs with unclear licences (Medieval Town, Ball Pack, Soccer Ball, Eight-ball Rack, Joystick Pack, Customizable Skybox) and the EmojiOne sprite sheet (CC BY) were deleted. Walls and blocks are now generated candy meshes (`Assets/Editor/Sanitize.cs`, `Assets/Meshes/`), the joysticks are the original `Assets/Script/TouchStick.cs`, and the balls and sky are generated in code.

The app icon and splash art (`Assets/AngryBallImageStart.jpg`) is the owner's own artwork.

## Kenney Nature Kit

Low-poly trees, rocks and fences in `Assets/ThirdParty/NatureKit` by Kenney (kenney.nl), licence CC0 1.0 (`License.txt` included).

