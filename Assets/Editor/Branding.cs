using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

namespace AngryBall.Editor
{
    // Wires the generated app icons (tools/make_branding.py) into the player settings.
    public static class Branding
    {
        const string Dir = "Assets/Icons/";

        [MenuItem("Angry Ball/Apply App Icon")]
        public static void Apply()
        {
            AssetDatabase.Refresh();
            var legacy = Load("icon-legacy.png");
            var bg = Load("icon-adaptive-bg.png");
            var fg = Load("icon-adaptive-fg.png");

            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { legacy }, IconKind.Application);

            var android = BuildTargetGroup.Android;
            SetLayers(android, AndroidPlatformIconKind.Adaptive, bg, fg);
            AssetDatabase.SaveAssets();
            Debug.Log("Branding: app icons applied.");
        }

        static void SetLayers(BuildTargetGroup target, PlatformIconKind kind, Texture2D first, Texture2D second)
        {
            var icons = PlayerSettings.GetPlatformIcons(target, kind);
            foreach (var icon in icons)
                for (int i = 0; i < icon.maxLayerCount; i++)
                    icon.SetTexture(i == 0 ? first : second, i);
            PlayerSettings.SetPlatformIcons(target, kind, icons);
        }

        static Texture2D Load(string name)
        {
            var path = Dir + name;
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            if (imp != null && (imp.textureType != TextureImporterType.Default || imp.mipmapEnabled || imp.npotScale != TextureImporterNPOTScale.None))
            {
                imp.textureType = TextureImporterType.Default;
                imp.mipmapEnabled = false;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
