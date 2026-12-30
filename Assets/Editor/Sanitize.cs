using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AngryBall.Editor
{
    // One-shot clean-up: replaces the unverified third-party art with generated geometry and deletes the old packs.
    public static class Sanitize
    {
        static readonly string[] Doomed =
        {
            "Assets/Ball Pack", "Assets/Customizable Skybox", "Assets/Eight-ball Rack", "Assets/Joystick Pack",
            "Assets/Medieval Town (base)", "Assets/Soccer Ball",
        };
        static readonly string[] DoomedFiles =
        {
            "Assets/Prefabs/15.prefab", "Assets/Prefabs/2.prefab", "Assets/Prefabs/8.prefab", "Assets/Prefabs/AtomBall Variant.prefab",
            "Assets/Prefabs/BallToBuy.prefab", "Assets/Prefabs/BuckyBallLines.prefab", "Assets/Prefabs/Soccer Ball.prefab",
            "Assets/Prefabs/SpikeBall.prefab", "Assets/Prefabs/SplitMetalBall.prefab", "Assets/Prefabs/WheelBall 1 1.prefab",
            "Assets/Prefabs/WoodenBall.prefab", "Assets/Materials/Night1.mat", "Assets/Materials/Night1.mat",
            "Assets/Materials/digital-background-4799592_1280.mat", "Assets/digital-background-4799592_1280.jpg",
            "Assets/AngryBallImage.jpg", "Assets/AngryBallImageStart copy 2.jpg", "Assets/AngryBallImageStart copy.jpg",
        };

        static bool IsDoomed(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            return Doomed.Any(d => path.StartsWith(d)) || DoomedFiles.Contains(path);
        }

        public static void Run()
        {
            Directory.CreateDirectory("Assets/Meshes");
            var meshes = new Dictionary<string, Mesh>();
            foreach (var g in AssetDatabase.FindAssets("Cube t:Prefab", new[] { "Assets/Prefabs" }))
                Prefab(AssetDatabase.GUIDToAssetPath(g), meshes);

            foreach (var scenePath in new[] { "Assets/Scenes/scene.unity", "Assets/Scenes/Load.unity" })
            {
                var sc = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                if (scenePath.EndsWith("scene.unity")) Joysticks(sc);
                ClearReferences();
                if (RenderSettings.skybox == null || IsDoomed(AssetDatabase.GetAssetPath(RenderSettings.skybox)))
                    RenderSettings.skybox = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Style/Sky.mat");
                EditorSceneManager.MarkSceneDirty(sc);
                EditorSceneManager.SaveScene(sc);
            }

            foreach (var f in DoomedFiles) AssetDatabase.DeleteAsset(f);
            foreach (var d in Doomed) AssetDatabase.DeleteAsset(d);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("sanitize done");
        }

        static void Prefab(string path, Dictionary<string, Mesh> meshes)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            while (true)
            {
                var inst = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != root.transform && PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject));
                if (!inst) break;
                PrefabUtility.UnpackPrefabInstance(inst.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            }
            var wallMat = root.GetComponentsInChildren<Renderer>(true).Select(r => r.sharedMaterial).FirstOrDefault(m => m && AssetDatabase.GetAssetPath(m).Contains("Style/Wall_"));
            int n = 0;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = mf.sharedMesh;
                if (mesh == null || !IsDoomed(AssetDatabase.GetAssetPath(mesh))) continue;
                var b = mesh.bounds;
                string key = $"{Mathf.Round(b.center.x * 100)}_{Mathf.Round(b.center.y * 100)}_{Mathf.Round(b.center.z * 100)}_{Mathf.Round(b.size.x * 100)}_{Mathf.Round(b.size.y * 100)}_{Mathf.Round(b.size.z * 100)}";
                if (!meshes.TryGetValue(key, out var candy))
                {
                    candy = Candy(b.center, b.size);
                    candy.name = "Candy_" + key;
                    AssetDatabase.CreateAsset(candy, $"Assets/Meshes/{candy.name}.asset");
                    meshes[key] = candy;
                }
                mf.sharedMesh = candy;
                var r = mf.GetComponent<MeshRenderer>();
                if (r)
                {
                    var m = r.sharedMaterials.FirstOrDefault(x => x && !IsDoomed(AssetDatabase.GetAssetPath(x))) ?? wallMat;
                    r.sharedMaterials = new[] { m };
                }
                var mc = mf.GetComponent<MeshCollider>();
                if (mc)
                {
                    Object.DestroyImmediate(mc);
                    var bc = mf.gameObject.AddComponent<BoxCollider>();
                    bc.center = b.center; bc.size = b.size;
                }
                n++;
            }
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                if (r.sharedMaterials.Any(m => m && IsDoomed(AssetDatabase.GetAssetPath(m)))) r.sharedMaterials = new[] { wallMat };
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            Debug.Log($"{path}: replaced {n} meshes");
        }

        static void Joysticks(Scene sc)
        {
            foreach (var name in new[] { "JoystickLeft", "JoystickRight" })
            {
                var old = sc.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t => t.name == name);
                if (!old) { Debug.LogWarning("missing " + name); continue; }
                var parent = old.parent;
                bool left = name == "JoystickLeft";
                bool active = old.gameObject.activeSelf;
                var inst = PrefabUtility.GetOutermostPrefabInstanceRoot(old.gameObject);
                Object.DestroyImmediate(inst ? inst : old.gameObject);
                var go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(TouchStick));
                var rt = (RectTransform)go.transform;
                rt.SetParent(parent, false);
                var ax = left ? new Vector2(0f, 0f) : new Vector2(1f, 0f);
                rt.anchorMin = rt.anchorMax = rt.pivot = ax;
                rt.anchoredPosition = new Vector2(left ? 70f : -70f, 70f);
                rt.sizeDelta = left ? new Vector2(300f, 130f) : new Vector2(130f, 300f);
                go.GetComponent<TouchStick>().axisOptions = left ? StickAxis.Horizontal : StickAxis.Vertical;
                go.SetActive(active);
            }
        }

        // Nulls every serialized reference that points into a doomed asset, so nothing keeps the old files alive.
        static void ClearReferences()
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var c in root.GetComponentsInChildren<Component>(true))
                {
                    if (c == null) continue;
                    var so = new SerializedObject(c);
                    var it = so.GetIterator();
                    bool changed = false;
                    while (it.Next(true))
                    {
                        if (it.propertyType != SerializedPropertyType.ObjectReference || it.objectReferenceValue == null) continue;
                        if (!IsDoomed(AssetDatabase.GetAssetPath(it.objectReferenceValue))) continue;
                        it.objectReferenceValue = null; changed = true;
                    }
                    if (changed) so.ApplyModifiedPropertiesWithoutUndo();
                }
        }

        // Rounded-edge block with the same footprint as the source mesh bounds.
        static Mesh Candy(Vector3 center, Vector3 size)
        {
            var h = size * .5f;
            float bv = Mathf.Max(.01f, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * .35f);
            bv = Mathf.Min(bv, .12f);
            var verts = new List<Vector3>(); var norms = new List<Vector3>(); var tris = new List<int>();
            void Poly(Vector3 want, params Vector3[] p)
            {
                var n = Vector3.Cross(p[1] - p[0], p[2] - p[0]);
                if (Vector3.Dot(n, want) < 0) System.Array.Reverse(p);
                int s = verts.Count;
                foreach (var v in p) { verts.Add(v + center); norms.Add(want.normalized); }
                for (int i = 1; i < p.Length - 1; i++) { tris.Add(s); tris.Add(s + i); tris.Add(s + i + 1); }
            }
            Vector3 V(int a, float sa, int b, float sb, int c, float sc)
            {
                var v = Vector3.zero; v[a] = sa; v[b] = sb; v[c] = sc; return v;
            }
            var hv = h; var inn = h - Vector3.one * bv;
            for (int a = 0; a < 3; a++)
            {
                int b = (a + 1) % 3, c = (a + 2) % 3;
                foreach (float s in new[] { -1f, 1f })
                {
                    var want = V(a, s, b, 0, c, 0);
                    Poly(want, V(a, s * h[a], b, -inn[b], c, -inn[c]), V(a, s * h[a], b, inn[b], c, -inn[c]), V(a, s * h[a], b, inn[b], c, inn[c]), V(a, s * h[a], b, -inn[b], c, inn[c]));
                }
            }
            for (int a = 0; a < 3; a++)
            {
                int b = (a + 1) % 3, c = (a + 2) % 3;
                foreach (float sa in new[] { -1f, 1f })
                    foreach (float sb in new[] { -1f, 1f })
                    {
                        var want = V(a, sa, b, sb, c, 0);
                        var q1 = V(a, sa * h[a], b, sb * inn[b], c, -inn[c]); var q2 = V(a, sa * inn[a], b, sb * h[b], c, -inn[c]);
                        var q3 = V(a, sa * inn[a], b, sb * h[b], c, inn[c]); var q4 = V(a, sa * h[a], b, sb * inn[b], c, inn[c]);
                        Poly(want, q1, q2, q3, q4);
                    }
            }
            foreach (float sx in new[] { -1f, 1f })
                foreach (float sy in new[] { -1f, 1f })
                    foreach (float sz in new[] { -1f, 1f })
                    {
                        var want = new Vector3(sx, sy, sz);
                        Poly(want, new Vector3(sx * h.x, sy * inn.y, sz * inn.z), new Vector3(sx * inn.x, sy * h.y, sz * inn.z), new Vector3(sx * inn.x, sy * inn.y, sz * h.z));
                    }
            var m = new Mesh();
            m.SetVertices(verts); m.SetNormals(norms); m.SetTriangles(tris, 0);
            m.RecalculateBounds();
            return m;
        }
    }
}
