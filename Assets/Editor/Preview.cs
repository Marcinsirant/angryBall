using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AngryBall.Editor
{
    // Renders the game camera of the main scene to a PNG in edit mode (needs a graphics-enabled batch run).
    public static class Preview
    {
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/scene.unity");
            var cam = Camera.main;
            var fc = cam.GetComponent<FollowCamera>();
            if (fc && fc.target) cam.transform.position = fc.target.position + new Vector3(0, 13.9f, -13f);
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude)) { var s = ""; foreach (var m in r.sharedMaterials) s += (m ? m.name + "[" + m.shader.name + "]" : "null") + " "; Debug.Log("PV " + r.name + " : " + s + r.bounds.center); }
            var rt = new RenderTexture(1600, 720, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1600, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1600, 720), 0, 0);
            tex.Apply();
            Directory.CreateDirectory("Logs");
            File.WriteAllBytes("Logs/preview.png", tex.EncodeToPNG());
            Debug.Log("AngryBall: preview saved; cam pos " + cam.transform.position + " rp=" + UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline);
        }
    }
}
