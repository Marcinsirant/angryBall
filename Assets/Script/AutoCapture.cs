using System.Collections;
using System.IO;
using UnityEngine;

// Developer tool: run the player with "-capture <folder>" to save a screenshot sequence of a scripted session.
// Optional "-capturefps <n>" records every frame at n fps for video. Not active in normal play.
public class AutoCapture : MonoBehaviour
{
    public static bool BotActive;
    public static Vector2 BotAxes;

    string folder;
    int frame;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] != "-capture") continue;
            var go = new GameObject("AutoCapture");
            DontDestroyOnLoad(go);
            var c = go.AddComponent<AutoCapture>();
            c.folder = args[i + 1];
            Directory.CreateDirectory(c.folder);
            for (int j = 0; j < args.Length - 1; j++)
                if (args[j] == "-capturefps") { Time.captureFramerate = int.Parse(args[j + 1]); c.video = true; }
            return;
        }
    }

    bool video;

    IEnumerator Start()
    {
        yield return Wait(3f);
        Shot("01-menu");
        yield return Wait(1f);
        foreach (var b in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Exclude))
        {
            var t = b.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            var u = b.GetComponentInChildren<UnityEngine.UI.Text>();
            string s = (t ? t.text : u ? u.text : "").ToUpper();
            if (s.Contains("STORE") || s.Contains("SHOP")) { b.onClick.Invoke(); break; }
        }
        yield return Wait(2f);
        Shot("01b-store");
        foreach (var label in new[] { "STATS" })
        {
            ClickLabel("BACK");
            yield return Wait(.6f);
            ClickLabel(label);
            yield return Wait(1.2f);
            Shot("01c-" + label.ToLower());
        }
        ClickLabel("BACK");
        yield return Wait(.6f);
        var menu = FindFirstObjectByType<MenuPanelController>(FindObjectsInactive.Include);
        if (menu) menu.StartGame();
        BotActive = true;
        yield return Wait(1.5f);
        Shot("02-gameplay");
        yield return Wait(.5f);
        foreach (var b in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Exclude))
            if (b.name == "Stop") { b.onClick.Invoke(); break; }
        yield return Wait(1.2f);
        Shot("02b-pause");
        ClickLabel("RESUME");
        yield return Wait(.5f);
        BallAbility.Request = true;
        yield return Wait(12f);
        Shot("03-gameplay-later");
        yield return Wait(8f);
        Shot("04-gameplay-end");
        yield return Wait(0.3f);
        GameUI.ShowResult(16);
        yield return Wait(2.2f);
        Shot("04b-result");
        GameUI.OpenSettings();
        yield return Wait(0.3f);
        Shot("05-settings");
        yield return Wait(0.3f);
        Application.Quit();
    }


    static void ClickLabel(string label)
    {
        foreach (var b in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Exclude))
        {
            var t = b.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (t && t.text.ToUpper().Contains(label)) { b.onClick.Invoke(); return; }
        }
    }
    IEnumerator Wait(float seconds)
    {
        float t = 0;
        while (t < seconds)
        {
            if (video) Shot("v", true);
            t += video ? 1f / Time.captureFramerate : Time.unscaledDeltaTime;
            yield return null;
        }
    }

    public void Shot(string name, bool numbered = false)
    {
        string file = numbered ? $"frame_{frame++:D5}.png" : name + ".png";
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, file));
    }
}
