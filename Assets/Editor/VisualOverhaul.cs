using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor.SceneManagement;

namespace AngryBall.Editor
{
    // One-shot, idempotent art pass: URP materials, stylized palette, lighting, sky, fog and post-processing.
    public static class VisualOverhaul
    {
        const string StyleDir = "Assets/Materials/Style";
        static readonly Color Cream = H("FFF3E2"), Indigo = H("3A3F6B"), Coral = H("FF6B6B"), Leaf = H("4CD7A0"), Sun = H("FFD34D");
        static readonly Color[] Slabs = { H("8EE36B"), H("6FDB8C"), H("A4E85F"), H("7BE0A0"), H("94E67A"), H("66D98E"), H("B0EC6A") };
        static readonly Color[] Walls = { H("FFC2DD"), H("D8C8FF"), H("FFE9A8"), H("B9EFE0"), H("FFCFB0"), H("BFDFFF"), H("F5C6F0") };

        static Color H(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }

        [MenuItem("Tools/AngryBall/Apply Visual Style")]
        public static void Apply()
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
            Directory.CreateDirectory(StyleDir);
            Directory.CreateDirectory("Assets/Resources/FX");
            UpgradeAllMaterials();
            StylizePlatforms();
            StylizeBall();
            MakeFxAssets();
            StyleScene();
            TuneMobileAsset();
            AssetDatabase.SaveAssets();
            Debug.Log("AngryBall: visual style applied");
        }

        public static void FixGlobal()
        {
            var ty = typeof(UniversalRenderPipelineAsset).Assembly.GetType("UnityEngine.Rendering.Universal.UniversalRenderPipelineGlobalSettings");
            var m = ty.GetMethod("Ensure", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            var g = m.Invoke(null, m.GetParameters().Length == 0 ? null : new object[] { true }) as Object;
            Debug.Log("AngryBall: global settings " + (g ? AssetDatabase.GetAssetPath(g) : "null"));
        }

        static Material Lit(string name, Color c, float smooth = 0.35f, Color? emission = null)
        {
            string path = $"{StyleDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_Metallic", 0f);
            if (emission.HasValue)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission.Value);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        static void UpgradeAllMaterials()
        {
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null || m.shader == null) continue;
                string s = m.shader.name;
                if (!(s == "Standard" || s.StartsWith("Legacy Shaders/") || s == "Standard (Specular setup)")) continue;
                var tex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                var col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                float smooth = m.HasProperty("_Glossiness") ? m.GetFloat("_Glossiness") : 0.4f;
                float metal = m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : 0f;
                var bump = m.HasProperty("_BumpMap") ? m.GetTexture("_BumpMap") : null;
                m.shader = lit;
                m.SetTexture("_BaseMap", tex);
                m.SetColor("_BaseColor", col);
                m.SetFloat("_Smoothness", smooth);
                m.SetFloat("_Metallic", metal);
                if (bump) { m.SetTexture("_BumpMap", bump); m.EnableKeyword("_NORMALMAP"); }
                EditorUtility.SetDirty(m);
            }
        }

        static Material Role(string matName, bool isRoot, Color slab, Color wall)
        {
            if (isRoot)
                return Lit("Slab_" + ColorUtility.ToHtmlStringRGB(slab), slab, 0.25f);
            switch (matName)
            {
                case "Arrow": return Lit("Arrow", Sun, 0.2f, Sun * 1.6f);
                case "Dark_Stone": case "FrontColor": return Lit("Indigo", Indigo, 0.3f);
                case "Green_Roof": case "darken leafs": return Lit("Leaf", Leaf, 0.2f);
                case "Red_Roof": case "Red_Cotton": return Lit("Coral", Coral, 0.3f);
                default: return Lit("Wall_" + ColorUtility.ToHtmlStringRGB(wall), wall, 0.45f);
            }
        }

        static void StylizePlatforms()
        {
            int i = 0;
            foreach (var path in Directory.GetFiles("Assets/Prefabs", "Cube*.prefab"))
            {
                string p = path.Replace('\\', '/');
                var root = PrefabUtility.LoadPrefabContents(p);
                Color slab = Slabs[i % Slabs.Length], wall = Walls[i++ % Walls.Length];
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    var mats = r.sharedMaterials;
                    for (int k = 0; k < mats.Length; k++)
                        mats[k] = Role(mats[k] ? mats[k].name : "", r.transform == root.transform, slab, wall);
                    r.sharedMaterials = mats;
                    r.receiveShadows = true;
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                }
                var deco = root.GetComponent<PlatformDecor>() ?? root.AddComponent<PlatformDecor>();
                deco.props = DecorProps();
                PrefabUtility.SaveAsPrefabAsset(root, p);
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static GameObject[] DecorProps()
        {
            string[] names = { "tree_oak", "tree_pineRoundA", "tree_fat", "tree_small", "rock_smallB", "rock_largeA", "flower_redA", "flower_purpleB", "flower_yellowC", "mushroom_redGroup", "mushroom_red", "fence_simple" };
            var list = new System.Collections.Generic.List<GameObject>();
            foreach (var n in names)
            {
                var g = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/ThirdParty/NatureKit/{n}.fbx");
                if (g != null) list.Add(g);
            }
            return list.ToArray();
        }

        static void StylizeBall()
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/BallDefault.mat");
            if (m == null) return;
            m.shader = Shader.Find("Universal Render Pipeline/Lit");
            m.SetColor("_BaseColor", H("FF7A1A"));
            m.SetFloat("_Smoothness", 0.8f);
            m.SetFloat("_Metallic", 0.05f);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", H("FF5A00") * 0.35f);
            EditorUtility.SetDirty(m);
        }

        static void MakeFxAssets()
        {
            string tex = "Assets/Resources/FX/soft.png";
            if (!File.Exists(tex))
            {
                const int n = 64;
                var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                        float a = Mathf.Clamp01(1f - d); a *= a * (3 - 2 * a);
                        t.SetPixel(x, y, new Color(1, 1, 1, a));
                    }
                File.WriteAllBytes(tex, t.EncodeToPNG());
                AssetDatabase.ImportAsset(tex);
            }
            var imp = (TextureImporter)AssetImporter.GetAtPath(tex);
            imp.alphaIsTransparency = true; imp.mipmapEnabled = false;
            imp.SaveAndReimport();
            string fp = "Assets/Resources/FX/FairyLit.mat";
            var fl = AssetDatabase.LoadAssetAtPath<Material>(fp);
            if (fl == null) { fl = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(fl, fp); }
            fl.EnableKeyword("_EMISSION");
            fl.SetColor("_EmissionColor", Color.black);
            fl.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            EditorUtility.SetDirty(fl);
            string mp = "Assets/Resources/FX/Particle.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
            if (m == null) { m = new Material(Shader.Find("Sprites/Default")); AssetDatabase.CreateAsset(m, mp); }
            m.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(tex);
            EditorUtility.SetDirty(m);
        }

        static void StyleScene()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/scene.unity");

            var sky = AssetDatabase.LoadAssetAtPath<Material>($"{StyleDir}/Sky.mat");
            if (sky == null) { sky = new Material(Shader.Find("Skybox/Procedural")); AssetDatabase.CreateAsset(sky, $"{StyleDir}/Sky.mat"); }
            sky.SetColor("_SkyTint", H("6FB8FF"));
            sky.SetColor("_GroundColor", H("D9A8FF"));
            sky.SetFloat("_AtmosphereThickness", 0.55f);
            sky.SetFloat("_Exposure", 1.0f);
            sky.SetFloat("_SunSize", 0.06f);
            EditorUtility.SetDirty(sky);
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = H("8FB8F0");
            RenderSettings.ambientEquatorColor = H("B0A4D8");
            RenderSettings.ambientGroundColor = H("9A82B8");
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = H("B9A8F5");
            RenderSettings.fogStartDistance = 60f;
            RenderSettings.fogEndDistance = 200f;

            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                if (l.type != LightType.Directional) continue;
                l.color = H("FFF0D2");
                l.intensity = 1.05f;
                l.transform.rotation = Quaternion.Euler(52f, -32f, 0f);
                l.shadows = LightShadows.Soft;
                l.shadowStrength = 0.7f;
                var d = l.GetUniversalAdditionalLightData();
                d.usePipelineSettings = true;
            }

            var cam = Camera.main;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.farClipPlane = 400f;
            var cd = cam.GetUniversalAdditionalCameraData();
            cd.renderPostProcessing = false; // UberPost gets stripped in player builds, which renders black
            cd.antialiasing = AntialiasingMode.FastApproximateAntialiasing;

            // The legacy UI camera clears depth only; in URP it must be an overlay camera stacked on the main one.
            foreach (var oc in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
            {
                if (oc == cam) continue;
                var od = oc.GetUniversalAdditionalCameraData();
                od.renderType = CameraRenderType.Overlay;
                if (!cd.cameraStack.Contains(oc)) cd.cameraStack.Add(oc);
            }

            string vp = $"{StyleDir}/PostFX.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(vp);
            if (profile == null) { profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, vp); }
            Override<Bloom>(profile, b => { b.threshold.Override(0.95f); b.intensity.Override(0.55f); b.scatter.Override(0.6f); b.highQualityFiltering.Override(false); });
            Override<Vignette>(profile, v => { v.intensity.Override(0.28f); v.smoothness.Override(0.45f); v.color.Override(H("2A1F4D")); });
            Override<ColorAdjustments>(profile, c => { c.postExposure.Override(-0.35f); c.contrast.Override(18f); c.saturation.Override(38f); });
            Override<Tonemapping>(profile, t => t.mode.Override(TonemappingMode.Neutral));
            EditorUtility.SetDirty(profile);

            var old = GameObject.Find("PostFX");
            if (old) Object.DestroyImmediate(old);
            var go = new GameObject("PostFX");
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true; vol.sharedProfile = profile;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        static void Override<T>(VolumeProfile p, System.Action<T> set) where T : VolumeComponent
        {
            if (!p.TryGet(out T c))
            {
                c = p.Add<T>(true);
                if (!AssetDatabase.Contains(c)) AssetDatabase.AddObjectToAsset(c, p);
            }
            c.active = true;
            set(c);
            EditorUtility.SetDirty(c);
        }

        static void TuneMobileAsset()
        {
            var a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            if (a == null) return;
            var so = new SerializedObject(a);
            so.FindProperty("m_RenderScale").floatValue = 1f;
            so.FindProperty("m_SupportsHDR").boolValue = true;
            so.FindProperty("m_SoftShadowsSupported").boolValue = true;
            so.FindProperty("m_ShadowDistance").floatValue = 45f;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(a);
        }
    }
}
