#if UNITY_EDITOR && UNITY_6000_0_OR_NEWER
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds a signed Android App Bundle (.aab) for Google Play.
//
//   Menu:   Tools > AngryBall > Android > Apply Release Settings / Build AAB
//   CLI:    Unity -batchmode -quit -nographics -projectPath . -executeMethod AngryBall.Editor.AndroidBuild.BuildAab
//
// Signing secrets are read from environment variables and are never stored in the project:
//   ANGRYBALL_KEYSTORE_PATH, ANGRYBALL_KEYSTORE_PASS, ANGRYBALL_KEY_ALIAS, ANGRYBALL_KEY_PASS
// If they are not set, the bundle is built unsigned/debug-signed so it can still be tested locally.
namespace AngryBall.Editor
{
    public static class AndroidBuild
    {
        const string OutputPath = "Builds/Android/AngryBall.aab";

        [MenuItem("Tools/AngryBall/Android/Apply Release Settings")]
        public static void ApplyReleaseSettings()
        {
            var target = NamedBuildTarget.Android;

            PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApiCompatibilityLevel(target, ApiCompatibilityLevel.NET_Standard);
            PlayerSettings.SetManagedStrippingLevel(target, ManagedStrippingLevel.Medium);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            // Google Play requires API 36 for new apps and updates from 31 Aug 2026.
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;

            // The game uses two thumb joysticks, so it is landscape-only (both directions).
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            // Draw behind display cutouts; SafeAreaFitter keeps the UI inside the safe area.
            PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.Android.startInFullscreen = true;

            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { UnityEngine.Rendering.GraphicsDeviceType.Vulkan, UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);

            EditorUserBuildSettings.buildAppBundle = true;
            EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Public;
            PlayerSettings.Android.useAPKExpansionFiles = false;

            ApplySigning();
            Debug.Log("AngryBall: Android release settings applied (IL2CPP, ARM64, API 36, AAB).");
        }

        [MenuItem("Tools/AngryBall/Android/Build AAB")]
        public static void BuildAab()
        {
            ApplyReleaseSettings();

            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0)
                throw new InvalidOperationException("No enabled scenes in Build Settings.");

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"AngryBall: build failed ({report.summary.result}).");
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }
            Debug.Log($"AngryBall: built {OutputPath} ({report.summary.totalSize / (1024 * 1024)} MB).");
        }

        static void ApplySigning()
        {
            string path = Environment.GetEnvironmentVariable("ANGRYBALL_KEYSTORE_PATH");
            if (string.IsNullOrEmpty(path))
            {
                PlayerSettings.Android.useCustomKeystore = false;
                Debug.LogWarning("AngryBall: ANGRYBALL_KEYSTORE_PATH not set; not using a release keystore.");
                return;
            }

            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = path;
            PlayerSettings.Android.keystorePass = Environment.GetEnvironmentVariable("ANGRYBALL_KEYSTORE_PASS");
            PlayerSettings.Android.keyaliasName = Environment.GetEnvironmentVariable("ANGRYBALL_KEY_ALIAS");
            PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("ANGRYBALL_KEY_PASS");
        }
    }
}
#endif
