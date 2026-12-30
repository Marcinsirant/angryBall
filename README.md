<p align="center">
  <img src="docs/brand/logo.png" alt="Angry Ball" width="260">
</p>

<p align="center">
  <img src="docs/brand/feature-graphic-1024x500.png" alt="Angry Ball: tilt the island, guide the ball down" width="100%">
</p>

# Angry Ball

Tilt the island and guide a very cross ball down a stack of floating platforms. Land well to earn coins, then spend them on new balls that each have their own ability.

Built with Unity 6 for Android and Windows. [Trailer](https://www.youtube.com/watch?v=duZDAuUAwUM) · [Google Play listing](https://play.google.com/store/apps/details?id=com.DefaultCompany.AngryBall)

![Main menu](docs/media/after-menu.png)

| Gameplay | Ball shop | Level complete |
|---|---|---|
| ![Gameplay](docs/media/after-gameplay.png) | ![Shop](docs/media/after-store.png) | ![Result](docs/media/after-result.png) |

![Gameplay clip](docs/media/gameplay.gif)

Full clip: [docs/media/gameplay.mp4](docs/media/gameplay.mp4)

## Features

* **Six balls with abilities:** Sunny (hop), Berry (double jump), Feather (glide), Comet (dash), Boulder (slam) and Rocket (super jump). Each ball has its own bounce, weight and drag.
* **Board elements that push back:** mushroom bumpers, spring pads and boost pads.
* **Stars and best runs:** earn up to three stars per run; your best level, coins and settings are saved on the device.
* **Settings:** music and sound volume, haptics, screen shake and large text.
* **Made for phones:** touch joysticks or accelerometer, safe-area handling, any aspect ratio, ARM64, IL2CPP.
* **Toy-box art style:** cream paper, thick ink outlines and a coral logo; Lilita One font.
* **Juice:** camera shake and particle bursts on landings, vibration on Android.

The game is an endless descent, so there is a depth counter and stars instead of numbered level select.

## Controls

| Action | Touch | Keyboard / mouse |
|---|---|---|
| Tilt the platform | Left and right joysticks (or tilt the phone, switchable in Options) | Mouse or joystick on screen |
| Use ball ability | Round button at the bottom centre | Space |
| Settings | SETTINGS button | Esc |

## Build and run

Needs Unity Hub and **Unity 6000.7.1f1** with Android Build Support (OpenJDK, Android SDK and NDK). Google Play requires target API 36, which older Unity versions cannot build.

**In the editor:** add the folder in Unity Hub, open `Assets/Scenes/Load.unity` and press Play.

**Windows build (`Builds\Windows\AngryBall.exe`):**

```powershell
$u = "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe"
Start-Process $u -Wait -ArgumentList '-batchmode','-nographics','-quit','-projectPath',"$PWD",'-executeMethod','AngryBall.Editor.AndroidBuild.BuildWindows','-logFile',"$PWD\Logs\win.log"
```

**Android:** use `BuildApk` instead of `BuildWindows` for a debug-signed test APK (`Builds\Android\AngryBall-test.apk`), then `adb install -r Builds\Android\AngryBall-test.apk`. Use `BuildAab` for the Play Store bundle; it signs with the keystore from environment variables when set. The same commands are under `Tools > AngryBall` in the editor. See [docs/google-play-release.md](docs/google-play-release.md) for the release checklist.

**Brand art:** `python tools/make_branding.py` regenerates the logo, app icons and the 1024x500 feature graphic in `docs/brand`, then run `AngryBall.Editor.Branding.Apply` to set the app icon.

Dev tool: `AngryBall.exe -capture <dir> [-capturefps n]` plays a scripted session and saves screenshots.

## Notes

* Ads are removed: Unity Ads is no longer supported in this setup, so the "watch ad" buttons grant the reward directly.
* `user.keystore` and `keyStore.keystore` were committed in the past. They are ignored now but remain in git history. Treat them as compromised and rotate the upload key.
* Post-processing is off in player builds; lighting, fog and sky provide the look.
* Not yet tested on a physical phone.

## Credits and licences

Every bundled asset is CC0, OFL or generated in code: Kenney Nature Kit, icons and UI audio (CC0); Lilita One, Sigmar One and Liberation Sans fonts (OFL); generated candy walls, balls, sky, UI shapes, logo and icons. Old packs with unclear licences were removed. Full list: [CREDITS.md](CREDITS.md).

Style proposals that led to the current look are in [docs/design](docs/design/index.html).
