# angryBall

A Unity mobile game: tilt the platform with two thumb joysticks (or the phone's accelerometer), roll the ball onto the next platform, and go as deep as you can. Every landing earns coins that unlock new balls.

https://www.youtube.com/watch?v=duZDAuUAwUM&ab_channel=MarcinSirant

https://play.google.com/store/apps/details?id=com.DefaultCompany.AngryBall&fbclid=IwAR1tCHF6dXbaT_jT35fcB9iKsVGS683eECXkVZkDv5nLH-roi4lmiB3tOjQ

## Requirements

* Unity Hub and **Unity 6000.7.1f1** with the **Android Build Support** module (OpenJDK + Android SDK & NDK Tools). Google Play requires target API 36, which the original Unity 2019.4 cannot build.
* Android phone with USB debugging for device testing (Unity has no Android emulator support).

## Run it

1. Clone the repo and add the project in Unity Hub (`Add > Add project from disk`) using 6000.7.1f1.
2. Open `Assets/Scenes/Load.unity` and press Play (scene order: `Load`, then `scene`).
3. Controls: left joystick tilts the platform sideways, right joystick forwards/backwards (or switch to accelerometer in Options). `Esc` or the SETTINGS button opens settings.

## Build (batch mode)

```powershell
$u = "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe"
$m = "AngryBall.Editor.AndroidBuild"
# Windows standalone -> Builds\Windows\AngryBall.exe
Start-Process $u -Wait -ArgumentList '-batchmode','-nographics','-quit','-projectPath',"$PWD",'-executeMethod',"$m.BuildWindows",'-logFile',"$PWD\Logs\win.log"
# Sideloadable APK (debug-signed) -> Builds\Android\AngryBall-test.apk   (use BuildApk)
# Play Store bundle -> Builds\Android\AngryBall.aab                      (use BuildAab)
```

The same builds are in the editor under `Tools > AngryBall`. `BuildAab` signs with the keystore from environment variables if set (see [docs/google-play-release.md](docs/google-play-release.md)); otherwise it uses the Unity debug key, which Google Play rejects. Sideload the APK with `adb install -r Builds\Android\AngryBall-test.apk`.

## Features of the modernized version

* Unity 6 upgrade; Android: target API 36, min API 26, ARM64 only, IL2CPP, 60 fps pacing, safe-area handling, AAB output.
* New smooth follow camera (replaces Cinemachine) with screen shake on landings.
* Particle bursts on landings and falls, haptic feedback on Android.
* Settings panel: music and sound-effect volume sliders, haptics, screen shake and large-text toggles, all saved locally.
* Stars (1/2/3 at levels 5/15/30) shown live in the HUD, with a run summary and best level saved on the device.
* Responsive overlay UI scaled to any aspect ratio.
* **Six collectible balls** in a code-built shop (Sunny, Berry, Feather, Comet, Boulder, Rocket), each with its own physics (bounce, weight, drag) and a special ability: Jump, Double Jump, Glide, Dash, Slam, Super Jump. Use the round ability button at the bottom centre (or Space) in game; it has a cooldown ring.
* **Fairy-tale platforms:** green grass slabs on floating earth islands with crystals and clouds, plus board elements that act on the ball: pink mushroom bumpers (bounce it away), spring pads (launch it up) and cyan boost pads (speed it forward).
* Post-processing is disabled in player builds (the stripped UberPost shader renders black in batch-built players); lighting, fog and sky provide the look.
* Saves are JSON (`player.json`); old saves are migrated.
* Dev tool: `AngryBall.exe -capture <dir> [-capturefps n]` plays a scripted session and saves screenshots.

![menu](docs/media/after-menu.png)
![gameplay](docs/media/after-gameplay.png)
![level complete](docs/media/after-result.png)
![settings](docs/media/after-settings.png)

Short clip: [docs/media/gameplay.mp4](docs/media/gameplay.mp4) (`gameplay.gif` also included).

## Notes

* **Ads removed:** Unity Ads is no longer supported by the new Unity setup. The "watch ad" buttons now grant the reward directly; integrate a current ads SDK (e.g. LevelPlay or AdMob) if you want ads back.
* **Security:** `user.keystore` and `keyStore.keystore` were committed in the past. They are untracked and ignored but remain in git history; treat them as compromised and rotate the upload key (see the release checklist).
* Not tested on a physical phone yet; test the APK before releasing.

## Credits

Third-party assets bundled in `Assets` (Ball Pack, Joystick Pack, Kenney UI audio, Medieval Town, Soccer Ball, Eight-ball Rack, Customizable Skybox, game-icons, SigmarOne font and others) keep their original authors' licences; Kenney assets are CC0. Verify each licence before commercial release. In-game particles, stars and UI shapes are generated in code.
## Visual overhaul

Universal Render Pipeline (Mobile/PC assets), bright procedural sky, fog, soft shadows, Kenney Nature Kit props (CC0) on the platforms, Lilita One UI font, rounded gradient UI kit, animated level-complete screen with stars. Before: `docs/media/before-*`. All asset licences are listed in [CREDITS.md](CREDITS.md).
