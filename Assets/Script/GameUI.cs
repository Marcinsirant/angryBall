using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Runtime-built overlay: star progress HUD, settings panel (volume sliders, toggles) and a run summary.
public class GameUI : MonoBehaviour
{
    static GameUI instance;
    static Sprite starSprite, squareSprite;

    Canvas canvas;
    CanvasScaler scaler;
    Image[] stars = new Image[3];
    Text progress, toast;
    GameObject panel;
    float toastUntil, prevScale = 1f;
    bool paused;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (instance != null) return;
        var go = new GameObject("GameUI");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<GameUI>();
    }

    public static void OpenSettings() { if (instance) instance.SetPanel(true); }

    public static void ShowResult(int level)
    {
        if (instance == null) return;
        int stars = GameSettings.StarsFor(level);
        bool record = GameSettings.RecordRun(level);
        string s = new string('*', stars).PadRight(3, '-');
        instance.toast.text = $"Level {level}   [{s}]" + (record ? "   NEW BEST!" : $"   Best {GameSettings.BestLevel}");
        instance.toastUntil = Time.realtimeSinceStartup + 3f;
    }

    void Awake()
    {
        GameSettings.Load();
        Build();
    }

    static Sprite Square()
    {
        if (squareSprite) return squareSprite;
        var t = new Texture2D(1, 1); t.SetPixel(0, 0, Color.white); t.Apply();
        return squareSprite = Sprite.Create(t, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f));
    }

    static Sprite Star()
    {
        if (starSprite) return starSprite;
        const int n = 64;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        var poly = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float a = Mathf.PI / 2 + i * Mathf.PI / 5, r = (i % 2 == 0 ? 0.48f : 0.2f) * n;
            poly[i] = new Vector2(n / 2f + Mathf.Cos(a) * r, n / 2f + Mathf.Sin(a) * r);
        }
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                t.SetPixel(x, y, Inside(poly, new Vector2(x + .5f, y + .5f)) ? Color.white : Color.clear);
        t.Apply();
        return starSprite = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f));
    }

    static bool Inside(Vector2[] p, Vector2 pt)
    {
        bool c = false;
        for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
            if ((p[i].y > pt.y) != (p[j].y > pt.y) && pt.x < (p[j].x - p[i].x) * (pt.y - p[i].y) / (p[j].y - p[i].y) + p[i].x)
                c = !c;
        return c;
    }

    RectTransform Rect(string name, Transform parent, Vector2 amin, Vector2 amax, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = amin; rt.anchorMax = amax; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    Image Img(string name, Transform parent, Color c, Vector2 amin, Vector2 amax, Vector2 pos, Vector2 size, Sprite sp = null)
    {
        var rt = Rect(name, parent, amin, amax, pos, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sp ? sp : Square(); img.color = c;
        return img;
    }

    Text Label(string name, Transform parent, string text, int size, TextAnchor anchor, Vector2 amin, Vector2 amax, Vector2 pos, Vector2 sz)
    {
        var rt = Rect(name, parent, amin, amax, pos, sz);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text; t.fontSize = size; t.alignment = anchor; t.color = Color.white;
        t.fontStyle = FontStyle.Bold;
        t.raycastTarget = false;
        var o = rt.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, .8f);
        return t;
    }

    Button MakeButton(string name, Transform parent, string text, Vector2 anchor, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction act)
    {
        var img = Img(name, parent, new Color(.15f, .2f, .35f, .95f), anchor, anchor, pos, size);
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(act);
        Label("Text", img.transform, text, 18, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        return b;
    }

    void Build()
    {
        canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800, 360);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();
        if (FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var safe = Rect("Safe", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        safe.gameObject.AddComponent<AngryBall.SafeAreaFitter>();

        var top = new Vector2(.5f, 1f);
        for (int i = 0; i < 3; i++)
            stars[i] = Img("Star" + i, safe, Color.gray, top, top, new Vector2((i - 1) * 30, -22), new Vector2(26, 26), Star());
        progress = Label("Progress", safe, "", 14, TextAnchor.MiddleCenter, top, top, new Vector2(0, -48), new Vector2(200, 20));
        MakeButton("Gear", safe, "SETTINGS", top, new Vector2(-120, -24), new Vector2(100, 30), () => SetPanel(true));
        toast = Label("Toast", safe, "", 22, TextAnchor.MiddleCenter, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(0, 90), new Vector2(600, 40));

        BuildPanel(safe);
        ApplyTextScale();
    }

    void BuildPanel(Transform parent)
    {
        var c = new Vector2(.5f, .5f);
        panel = Img("Settings", parent, new Color(0, 0, 0, .8f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
        var card = Img("Card", panel.transform, new Color(.12f, .15f, .25f, 1f), c, c, Vector2.zero, new Vector2(420, 290));
        Label("Title", card.transform, "SETTINGS", 26, TextAnchor.MiddleCenter, c, c, new Vector2(0, 118), new Vector2(300, 34));
        MakeSlider(card.transform, "Music", 80, GameSettings.MusicVolume, GameSettings.SetMusic);
        MakeSlider(card.transform, "Sound FX", 40, GameSettings.SfxVolume, GameSettings.SetSfx);
        MakeToggle(card.transform, "Haptics (vibration)", 0, GameSettings.Haptics, GameSettings.SetHaptics);
        MakeToggle(card.transform, "Screen shake", -34, GameSettings.ScreenShake, GameSettings.SetShake);
        MakeToggle(card.transform, "Large text", -68, GameSettings.LargeText, v => { GameSettings.SetLargeText(v); ApplyTextScale(); });
        MakeButton("Close", card.transform, "CLOSE", c, new Vector2(0, -118), new Vector2(160, 36), () => SetPanel(false));
        panel.SetActive(false);
    }

    void MakeSlider(Transform parent, string label, float y, float value, UnityEngine.Events.UnityAction<float> onChange)
    {
        var c = new Vector2(.5f, .5f);
        Label(label, parent, label, 18, TextAnchor.MiddleLeft, c, c, new Vector2(-110, y), new Vector2(150, 30));
        var bg = Img("Slider", parent, new Color(.3f, .35f, .5f), c, c, new Vector2(70, y), new Vector2(170, 12));
        var fillArea = Rect("Fill Area", bg.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var fill = Img("Fill", fillArea, new Color(1f, .6f, .2f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var handleArea = Rect("Handle Area", bg.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var handle = Img("Handle", handleArea, Color.white, new Vector2(0, .5f), new Vector2(0, .5f), Vector2.zero, new Vector2(26, 26));
        var s = bg.gameObject.AddComponent<Slider>();
        s.fillRect = fill.rectTransform; s.handleRect = handle.rectTransform; s.targetGraphic = handle;
        s.minValue = 0; s.maxValue = 1; s.SetValueWithoutNotify(value);
        s.onValueChanged.AddListener(onChange);
    }

    void MakeToggle(Transform parent, string label, float y, bool value, UnityEngine.Events.UnityAction<bool> onChange)
    {
        var c = new Vector2(.5f, .5f);
        Label(label, parent, label, 18, TextAnchor.MiddleLeft, c, c, new Vector2(-70, y), new Vector2(240, 30));
        var box = Img("Toggle", parent, new Color(.3f, .35f, .5f), c, c, new Vector2(120, y), new Vector2(28, 28));
        var mark = Img("Mark", box.transform, new Color(1f, .6f, .2f), Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-8, -8));
        var t = box.gameObject.AddComponent<Toggle>();
        t.targetGraphic = box; t.graphic = mark; t.SetIsOnWithoutNotify(value);
        t.onValueChanged.AddListener(onChange);
    }

    void ApplyTextScale()
    {
        scaler.referenceResolution = GameSettings.LargeText ? new Vector2(640, 288) : new Vector2(800, 360);
    }

    void SetPanel(bool open)
    {
        if (open == paused) return;
        paused = open;
        panel.SetActive(open);
        if (open) { prevScale = Time.timeScale; Time.timeScale = 0; }
        else { Time.timeScale = prevScale; PlayerPrefs.Save(); }
    }

    void Update()
    {
        int level = Manager.manager ? Manager.manager.getLevel() : 0;
        int earned = GameSettings.StarsFor(level);
        for (int i = 0; i < 3; i++)
            stars[i].color = i < earned ? new Color(1f, .85f, .2f) : new Color(.35f, .35f, .4f, .8f);
        int next = earned < 3 ? GameSettings.StarThresholds[earned] : 0;
        progress.text = next > 0 ? $"Level {level} / {next}" : $"Level {level}  MAX";
        if (toast.text.Length > 0 && Time.realtimeSinceStartup > toastUntil) toast.text = "";
        if (Input.GetKeyDown(KeyCode.Escape)) SetPanel(!paused);
    }
}

// Code-built particle bursts so no extra assets are needed.
public static class Juice
{
    static Material mat;

    public static void Burst(Vector3 pos, Color color, int count = 30, float speed = 6f)
    {
        if (mat == null) mat = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("UI/Default"));
        var go = new GameObject("Burst");
        go.transform.position = pos;
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 0.5f; main.loop = false;
        main.startLifetime = 0.8f; main.startSpeed = speed;
        main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
        main.startColor = color; main.gravityModifier = 1f;
        main.useUnscaledTime = true;
        var em = ps.emission; em.rateOverTime = 0;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.4f;
        var col = ps.colorOverLifetime; col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                  new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) });
        col.color = g;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        Object.Destroy(go, 2f);
    }
}
