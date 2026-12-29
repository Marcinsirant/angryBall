# angryBall

A Unity mobile game: tilt the platform with two thumb joysticks (or the phone's accelerometer), roll the ball onto the next platform, and go as deep as you can. Every landing earns coins that unlock new balls.

https://www.youtube.com/watch?v=duZDAuUAwUM&ab_channel=MarcinSirant

https://play.google.com/store/apps/details?id=com.DefaultCompany.AngryBall&fbclid=IwAR1tCHF6dXbaT_jT35fcB9iKsVGS683eECXkVZkDv5nLH-roi4lmiB3tOjQ

## Requirements

* Unity Hub and **Unity 6.3 LTS (6000.3.x)** with the **Android Build Support** module (OpenJDK + Android SDK & NDK Tools). Google Play requires target API 36, which Unity 2019.4 (the version this project was created with) cannot build.
* An Android phone with USB debugging for testing (Unity does not support Android emulators).

## Run it

1. Clone the repo and add the project in Unity Hub (`Add > Add project from disk`). Choose Unity 6.3 LTS when asked to upgrade, and let the Package Manager upgrade packages (Cinemachine, TextMeshPro/uGUI, Test Framework). Remove the deprecated `com.unity.ads`, `com.unity.device-simulator` and unused `com.unity.modules.*` entries if the upgrade reports errors.
2. Open `Assets/Scenes/Load.unity` and press Play (scene order: `Load`, then `scene`).
3. Controls: left joystick tilts the platform sideways, right joystick tilts it forwards/backwards. The settings menu can switch to accelerometer tilt.

## Build for Android

`Tools > AngryBall > Android > Apply Release Settings` configures IL2CPP, ARM64, min API 25, target API 36, landscape orientation and AAB output. `Tools > AngryBall > Android > Build AAB` produces `Builds/Android/AngryBall.aab`. Signing keys are read from environment variables, never from the repository. See [docs/google-play-release.md](docs/google-play-release.md) for the full release checklist (keys, store listing, privacy, closed testing).

## What changed in the modernization pass

* Android release settings: target API 36, min API 25, ARM64 only, IL2CPP, landscape left and right, AAB build menu and batch-mode entry point (`Assets/Editor/AndroidBuild.cs`).
* Steady 60 fps pacing and screen-sleep prevention on phones (`MobileBoot`), safe-area handling for notches and gesture bars (`SafeAreaFitter`, to be added to the UI root).
* Saves are now JSON (`player.json`); old `player.properties` saves are still read once and migrated.
* Removed Unity-6-incompatible usings (`UnityEngine.Lumin`).
* **Security:** `user.keystore` and `keyStore.keystore` were committed to this repository. They are untracked and ignored now, but remain in git history; see the release checklist on rotating the upload key.

## Status and roadmap

The editor-independent parts above are done. Work that needs the Unity Editor (upgrade the project to Unity 6.3, wire `SafeAreaFitter` into the canvas, new main menu/pause/settings UI, volume sliders, screen shake and particles, star ratings per run, on-device 60 fps profiling) is tracked in the pull request description.

## Screenshots

![AngryBallImageStart copy 2](https://user-images.githubusercontent.com/40653886/96470760-e97cd500-122e-11eb-819e-75244b137701.jpg)


![Screenshot_20201016-175221_AngryBall](https://user-images.githubusercontent.com/40653886/96471103-411b4080-122f-11eb-9cd0-d939cdcdbacf.jpg)

![Screenshot_20201016-175349_AngryBall](https://user-images.githubusercontent.com/40653886/96471179-542e1080-122f-11eb-8af8-a54f69a77125.jpg)
