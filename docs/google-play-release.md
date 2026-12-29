# Google Play release checklist

Applies to the AngryBall Android build (Unity, IL2CPP, ARM64, Android App Bundle).
Policy dates below were checked against Google's help pages in December 2026; re-check them before each release.

## 1. Tooling

| Item | Value |
| --- | --- |
| Unity | Unity 6.3 LTS (6000.3.x) with **Android Build Support** (including **OpenJDK** and **Android SDK & NDK Tools**). Unity 2019.4 cannot target API 35/36. |
| Scripting backend | IL2CPP |
| Architectures | ARM64 (Google Play requires 64-bit) |
| Min / target API | 25 / **36** (Android 16). New apps and updates must target API 36 from 31 Aug 2026 (extension to 1 Nov 2026 can be requested). |
| Output | `.aab` (Android App Bundle), not APK |
| Orientation | Landscape (left and right). The two-thumb joystick layout needs the wide screen. |
| Frame rate | `Application.targetFrameRate = 60`, vsync off (`MobileBoot`) |

`Tools > AngryBall > Android > Apply Release Settings` applies all of the above. `Tools > AngryBall > Android > Build AAB` builds `Builds/Android/AngryBall.aab`.
Command line:

```powershell
& "C:\Program Files\Unity\Hub\Editor\<6000.3.x>\Editor\Unity.exe" -batchmode -quit -nographics `
  -projectPath . -executeMethod AngryBall.Editor.AndroidBuild.BuildAab -logFile build.log
```

## 2. Package name and versions

* Keep the application ID `com.DefaultCompany.AngryBall`. It is the ID of the app already on Google Play and cannot be changed after publishing. (If you ever start a brand-new listing, set `Player Settings > Other Settings > Package Name` first.)
* Every upload needs a higher `Bundle Version Code` than the previous one (currently 4). Bump it in Player Settings, and update `Version` (currently 1.4) for users.

## 3. Keys and signing (no secrets in git)

> **Security note:** earlier commits of this repository contain `user.keystore` and `keyStore.keystore`. They are now untracked and ignored, but they remain in git history of a public repository. Treat those keys as exposed: they are protected only by their passwords. If the app uses **Play App Signing** (default for new apps), ask Google to reset the upload key (Play Console > Test and release > App signing > Request upload key reset) and use a new keystore. If the app was published with the *app signing key* held by you (very old apps), plan a migration to Play App Signing.

1. Create a new upload keystore outside the repository (for example `D:\keys\angryball-upload.jks`):
   ```powershell
   keytool -genkeypair -v -keystore D:\keys\angryball-upload.jks -alias angryball-upload `
     -keyalg RSA -keysize 4096 -validity 10000
   ```
2. Back it up in at least two private places (password manager and offline drive). Losing the upload key is recoverable via Google; losing the app signing key of a non-Play-App-Signing app is not.
3. Provide the secrets to the build only through environment variables of your shell or CI secret store:
   ```powershell
   $env:ANGRYBALL_KEYSTORE_PATH = 'D:\keys\angryball-upload.jks'
   $env:ANGRYBALL_KEYSTORE_PASS = Read-Host 'Keystore password'
   $env:ANGRYBALL_KEY_ALIAS     = 'angryball-upload'
   $env:ANGRYBALL_KEY_PASS      = Read-Host 'Key password'
   ```
4. Enrol in **Play App Signing** on the first upload. Google keeps the real app signing key; you sign uploads with the upload key.
5. `.gitignore` blocks `*.keystore`, `*.jks`, `*.p12`, `keystore.properties`. Never put passwords in `ProjectSettings.asset`; `Apply Release Settings` only sets them in memory from the variables above.

## 4. Play Console setup (before first release)

- [ ] Developer account verified (identity, phone, and a D-U-N-S number for organisation accounts).
- [ ] Create the app (name, default language, Game, Free/Paid, declarations).
- [ ] **Privacy policy URL** (required). The game stores progress only on the device. If Unity Ads (`com.unity.ads`) stays in the project, the policy must describe ad data collection by Unity; if you remove ads, state that no personal data is collected.
- [ ] **Data safety form**: list data types collected/shared. With Unity Ads: device or other IDs and diagnostics/performance data are collected by the SDK; without ads and analytics, declare no data collected. Answers must match the SDKs in the build.
- [ ] **Content rating** (IARC questionnaire): cartoon ball physics game, no violence against characters, no user-generated content, no real-money gambling. Expected rating: Everyone / PEGI 3.
- [ ] **Target audience**: choose 13+ (or all ages if you accept the Families policy requirements, which restrict ad SDKs).
- [ ] **Ads declaration** (yes if Unity Ads remains), **News app** (no), **Government app** (no), **Financial features** (none).
- [ ] App access: all functionality available without login.
- [ ] Advertising ID declaration (needed when targeting API 33+ and using ads).

## 5. Store listing assets

| Asset | Spec |
| --- | --- |
| App icon | 512x512 PNG, 32-bit, up to 1 MB |
| Feature graphic | 1024x500 PNG or JPEG |
| Phone screenshots | 2-8, 16:9 landscape (min 320 px, max 3840 px per side); use real gameplay captures |
| Short description | up to 80 characters |
| Full description | up to 4000 characters |
| Optional | promo video (YouTube URL), 7-inch/10-inch tablet screenshots |

Only use assets you own or that are freely licensed and credited. Third-party packs already in the project (Ball Pack, Joystick Pack, Kenney UI audio, Medieval Town, Soccer Ball, Eight-ball Rack, Customizable Skybox, game-icons) must have their licences checked before the store listing is published; keep the credits in the README.

## 6. Testing tracks and the 12-tester rule

Applies to **personal** developer accounts created after 13 Nov 2023 (organisation accounts and older personal accounts are exempt).

1. **Internal testing** (optional, up to 100 testers, available within minutes): upload the `.aab`, share the opt-in link, install on real devices.
2. **Closed testing** (required): complete the app setup, create a closed track, and add testers by email list or Google Group. **At least 12 testers must be opted in continuously for 14 days.** Recruit 15-20 to be safe: testers who opt out reset the count. Release at least one build to the track at the start and keep it live for the 14 days.
3. Apply for **production access** on the Play Console dashboard (answer questions about the test, the app, and readiness). Google reviews it, usually within a few days.
4. Roll out to **Production** with a staged rollout (e.g. 20% to start).

## 7. Pre-submission technical checks

- [ ] Build on a clean checkout: `Apply Release Settings`, `Build AAB`.
- [ ] Install on a mid-range ARM64 phone (Android 8+ and Android 14+), hold 60 fps for 5 minutes (Profiler, `adb shell dumpsys gfxinfo`).
- [ ] Landscape both directions, notch/cutout, gesture navigation: UI stays inside the safe area (`SafeAreaFitter`).
- [ ] Interruptions: incoming call, home button, rotation lock, low-memory kill; progress persists (`player.json`).
- [ ] Android vitals pre-launch report in Play Console shows no crashes.
- [ ] Compressed download size: base module limit is 200 MB (Unity's validation threshold is set to 150 MB in Player Settings); keep ASTC texture compression.
- [ ] Upload symbols (`androidCreateSymbols` is enabled) so crashes are readable.
- [ ] 16 KB page-size support: Unity 6.3 builds are compatible; confirm with Play Console's warning panel (apps targeting API 35+ must support 16 KB devices from Nov 2025).

## 8. After release

- Monitor Android vitals (ANR < 0.47%, crash rate < 1.09% are the bad-behaviour thresholds) and reviews.
- Keep the target API current every August; keep the upload key and keystore backups safe.
