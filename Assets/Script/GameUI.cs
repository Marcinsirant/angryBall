using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Runtime-built overlay: star progress HUD, settings panel (volume sliders, toggles) and the level-complete card.
public class GameUI : MonoBehaviour
{
    static GameUI instance;
    static Sprite starSprite;

    Canvas canvas;
    CanvasScaler scaler;
    Image[] stars = new Image[3];
    Text progress, banner;
    GameObject panel, result;
    Image[] resultStars = new Image[3];
    Text resultTitle, resultLevel, resultBest;
    RectTransform resultCard;
    float prevScale = 1f, bannerT = 9f;
    int lastEarned = -1;
    bool paused;
    Coroutine resultRoutine;
    CanvasGroup hud;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (instance != null) return;
        var go = new GameObject("GameUI");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<GameUI>();
        UIKit.StyleScene();
        MenuUI.Boot();
    }

    public static void OpenSettings() { if (instance) instance.SetPanel(true); }

    public static void ShowResult(int level)
    {
        if (instance == null) return;
        int stars = GameSettings.StarsFor(level);
        bool record = GameSettings.RecordRun(level);
        if (instance.resultRoutine != null) instance.StopCoroutine(instance.resultRoutine);
        instance.resultRoutine = instance.StartCoroutine(instance.ResultRoutine(level, stars, record));
    }

    void Awake()
    {
        GameSettings.Load();
        Build();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += SceneLoaded;
        Manager.LevelChanged += RefreshLevel;
        ResetProgress();
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
        Manager.LevelChanged -= RefreshLevel;
        SetPanel(false);
        HideResult();
    }

    void OnDestroy()
    {
        if (instance != this) return;
        instance = null;
        UIKit.Release(starSprite);
        starSprite = null;
        UIKit.ReleaseSprites();
    }

    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetPanel(false);
        UIKit.StyleScene();
        ResetProgress();
    }

    void ResetProgress()
    {
        bannerT = 9f;
        banner.text = "";
        lastEarned = -1;
        RefreshLevel(Manager.manager ? Manager.manager.getLevel() : 0);
    }

    internal static Sprite Star()
    {
        if (starSprite) return starSprite;
        const int n = 96;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var poly = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float a = Mathf.PI / 2 + i * Mathf.PI / 5, r = (i % 2 == 0 ? 0.47f : 0.24f) * n;
            poly[i] = new Vector2(n / 2f + Mathf.Cos(a) * r, n / 2f + Mathf.Sin(a) * r);
        }
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                // 2x2 supersampling for soft edges
                float cov = 0;
                for (int s = 0; s < 4; s++)
                    if (Inside(poly, new Vector2(x + .25f + (s % 2) * .5f, y + .25f + (s / 2) * .5f))) cov += .25f;
                float shade = Mathf.Lerp(.85f, 1f, y / (float)n);
                t.SetPixel(x, y, new Color(shade, shade, shade, cov));
            }
        t.Apply(false, true);
        return starSprite = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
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
        img.sprite = sp ? sp : UIKit.Circle(); img.color = c;
        return img;
    }

    Image Panel(string name, Transform parent, Color c, Vector2 amin, Vector2 amax, Vector2 pos, Vector2 size)
    {
        var img = Img(name, parent, c, amin, amax, pos, size);
        UIKit.Round(img, c);
        UIKit.Toy(img, 2.5f);
        return img;
    }

    Text Label(string name, Transform parent, string text, int size, TextAnchor anchor, Vector2 amin, Vector2 amax, Vector2 pos, Vector2 sz)
    {
        var rt = Rect(name, parent, amin, amax, pos, sz);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = UIKit.Font;
        t.text = text; t.fontSize = size; t.alignment = anchor; t.color = Color.white;
        t.raycastTarget = false;
        UIKit.Toy(t, 1.5f);
        return t;
    }

    static Text Dark(Text t)
    {
        t.color = UIKit.Ink;
        t.GetComponent<Outline>().enabled = false;
        return t;
    }

    Button MakeButton(string name, Transform parent, string text, Color color, Vector2 anchor, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction act, int fontSize = 20)
    {
        var img = Panel(name, parent, color, anchor, anchor, pos, size);
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(act);
        img.gameObject.AddComponent<PressScale>();
        var lt = Label("Text", img.transform, text, fontSize, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        lt.color = color == UIKit.Coral ? Color.white : UIKit.Ink;
        lt.GetComponent<Outline>().enabled = false;
        var sh = img.gameObject.AddComponent<Shadow>(); sh.effectColor = Color.Lerp(color, UIKit.Ink, .35f); sh.effectDistance = new Vector2(0, -4);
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
        var hudRoot = Rect("Hud", safe, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        hud = hudRoot.gameObject.AddComponent<CanvasGroup>();
        safe = hudRoot;
        var pill = Panel("StarPill", safe, UIKit.Cream, top, top, new Vector2(0, -26), new Vector2(150, 40));
        pill.raycastTarget = false;
        for (int i = 0; i < 3; i++)
            stars[i] = Img("Star" + i, pill.transform, Color.gray, top, top, new Vector2((i - 1) * 42 + 0, -20), new Vector2(32, 32), Star());
        progress = Label("Progress", safe, "", 15, TextAnchor.MiddleCenter, top, top, new Vector2(0, -56), new Vector2(200, 20));
        MakeButton("Gear", safe, "SETTINGS", UIKit.Violet, top, new Vector2(-130, -26), new Vector2(104, 48), () => SetPanel(true), 17);
        banner = Label("Banner", safe, "", 34, TextAnchor.MiddleCenter, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(0, 100), new Vector2(600, 50));
        banner.color = UIKit.Gold;

        AbilityHud.Create(safe);
        BuildResult(transform);
        BuildPanel(transform);
        ApplyTextScale();
    }

    void BuildPanel(Transform parent)
    {
        var c = new Vector2(.5f, .5f);
        panel = Img("Settings", parent, new Color(.23f, .16f, .12f, .6f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, UIKit.Flat()).gameObject;
        var card = Panel("Card", panel.transform, UIKit.Cream, c, c, Vector2.zero, new Vector2(440, 310));
        card.gameObject.AddComponent<PopIn>();
        Dark(Label("Title", card.transform, "SETTINGS", 32, TextAnchor.MiddleCenter, c, c, new Vector2(0, 124), new Vector2(300, 40)));
        MakeSlider(card.transform, "Music", 78, GameSettings.MusicVolume, GameSettings.SetMusic);
        MakeSlider(card.transform, "Sound FX", 40, GameSettings.SfxVolume, GameSettings.SetSfx);
        MakeToggle(card.transform, "Haptics (vibration)", 2, GameSettings.Haptics, GameSettings.SetHaptics);
        MakeToggle(card.transform, "Screen shake", -32, GameSettings.ScreenShake, GameSettings.SetShake);
        MakeToggle(card.transform, "Large text", -66, GameSettings.LargeText, v => { GameSettings.SetLargeText(v); ApplyTextScale(); });
        MakeButton("Close", card.transform, "CLOSE", UIKit.Coral, c, new Vector2(0, -116), new Vector2(170, 48), () => SetPanel(false), 22);
        panel.SetActive(false);
    }

    void BuildResult(Transform parent)
    {
        var c = new Vector2(.5f, .5f);
        result = Img("Result", parent, new Color(.23f, .16f, .12f, .65f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, UIKit.Flat()).gameObject;
        var card = Panel("Card", result.transform, UIKit.Cream, c, c, Vector2.zero, new Vector2(400, 290));
        resultCard = card.rectTransform;
        var ribbon = Panel("Ribbon", card.transform, UIKit.Coral, c, c, new Vector2(0, 138), new Vector2(300, 46));
        resultTitle = Label("Title", ribbon.transform, "LEVEL COMPLETE", 28, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        for (int i = 0; i < 3; i++)
        {
            var s = Img("Star" + i, card.transform, Color.gray, c, c, new Vector2((i - 1) * 92, 52 + (i == 1 ? 14 : 0)), new Vector2(84, 84), Star());
            s.rectTransform.localRotation = Quaternion.Euler(0, 0, (1 - i) * 10f);
            resultStars[i] = s;
        }
        resultLevel = Dark(Label("Level", card.transform, "", 36, TextAnchor.MiddleCenter, c, c, new Vector2(0, -22), new Vector2(360, 44)));
        resultBest = Label("Best", card.transform, "", 22, TextAnchor.MiddleCenter, c, c, new Vector2(0, -58), new Vector2(360, 30));
        resultBest.color = UIKit.Ink; resultBest.GetComponent<Outline>().enabled = false;
        MakeButton("Continue", card.transform, "CONTINUE", UIKit.Coral, c, new Vector2(0, -108), new Vector2(190, 48), HideResult, 26);
        result.SetActive(false);
    }

    // The legacy Back button sits behind the result and settings cards, so it is hidden while they are open.
    static void LegacyBack(bool show)
    {
        if (!show)
        {
            foreach (var r in Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include))
                if ((r.name == "Back" || r.name == "Back (1)") && r.gameObject.activeSelf && !hiddenBack.Contains(r.gameObject)) { hiddenBack.Add(r.gameObject); r.gameObject.SetActive(false); }
            return;
        }
        foreach (var g in hiddenBack) if (g) g.SetActive(true);
        hiddenBack.Clear();
    }
    static readonly System.Collections.Generic.List<GameObject> hiddenBack = new System.Collections.Generic.List<GameObject>();

    void HideResult()
    {
        LegacyBack(true);
        if (resultRoutine != null) StopCoroutine(resultRoutine);
        resultRoutine = null;
        if (result) result.SetActive(false);
    }

    IEnumerator ResultRoutine(int level, int earned, bool record)
    {
        resultTitle.text = record ? "NEW BEST!" : "LEVEL COMPLETE";
        resultLevel.text = $"Level {level}";
        resultBest.text = record ? "A new personal record" : $"Best level {GameSettings.BestLevel}";
        foreach (var s in resultStars) { s.color = UIKit.EmptyStar; s.rectTransform.localScale = Vector3.one; }
        LegacyBack(false);
        result.SetActive(true);
        for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / .3f)
        {
            resultCard.localScale = Vector3.one * Mathf.LerpUnclamped(.7f, 1f, UIKit.EaseOutBack(t));
            yield return null;
        }
        resultCard.localScale = Vector3.one;
        for (int i = 0; i < earned; i++)
        {
            yield return new WaitForSecondsRealtime(.18f);
            var s = resultStars[i];
            s.color = UIKit.Gold;
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / .35f)
            {
                s.rectTransform.localScale = Vector3.one * Mathf.LerpUnclamped(1.9f, 1f, UIKit.EaseOutBack(t));
                yield return null;
            }
            s.rectTransform.localScale = Vector3.one;
        }
        resultRoutine = null;
    }

    void MakeSlider(Transform parent, string label, float y, float value, UnityEngine.Events.UnityAction<float> onChange)
    {
        var c = new Vector2(.5f, .5f);
        Dark(Label(label, parent, label, 21, TextAnchor.MiddleLeft, c, c, new Vector2(-120, y), new Vector2(150, 30)));
        var bg = Img("Slider", parent, new Color(.85f, .76f, .6f), c, c, new Vector2(80, y), new Vector2(180, 14), UIKit.Round());
        bg.type = Image.Type.Sliced;
        var fillArea = Rect("Fill Area", bg.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var fill = Img("Fill", fillArea, UIKit.Amber, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, UIKit.Round());
        fill.type = Image.Type.Sliced;
        var handleArea = Rect("Handle Area", bg.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var handle = Img("Handle", handleArea, Color.white, new Vector2(0, .5f), new Vector2(0, .5f), Vector2.zero, new Vector2(28, 28), UIKit.Circle());
        var s = bg.gameObject.AddComponent<Slider>();
        s.fillRect = fill.rectTransform; s.handleRect = handle.rectTransform; s.targetGraphic = handle;
        s.minValue = 0; s.maxValue = 1; s.SetValueWithoutNotify(value);
        s.onValueChanged.AddListener(onChange);
    }

    void MakeToggle(Transform parent, string label, float y, bool value, UnityEngine.Events.UnityAction<bool> onChange)
    {
        var c = new Vector2(.5f, .5f);
        Dark(Label(label, parent, label, 21, TextAnchor.MiddleLeft, c, c, new Vector2(-70, y), new Vector2(260, 30)));
        var box = Panel("Toggle", parent, new Color(.85f, .76f, .6f), c, c, new Vector2(150, y), new Vector2(32, 32));
        var mark = Panel("Mark", box.transform, UIKit.Green, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-9, -9));
        mark.rectTransform.anchorMin = Vector2.zero; mark.rectTransform.anchorMax = Vector2.one; mark.rectTransform.sizeDelta = new Vector2(-9, -9);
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
        if (panel) panel.SetActive(open);
        LegacyBack(!open && !(result && result.activeSelf));
        if (open) { prevScale = Time.timeScale; Time.timeScale = 0; }
        else { Time.timeScale = prevScale; PlayerPrefs.Save(); }
    }

    void RefreshLevel(int level)
    {
        int earned = GameSettings.StarsFor(level);
        for (int i = 0; i < 3; i++)
            stars[i].color = i < earned ? UIKit.Gold : UIKit.EmptyStar;
        if (lastEarned >= 0 && earned > lastEarned) { bannerT = 0; banner.text = "STAR EARNED!"; Juice.Pulse(stars[earned - 1].rectTransform); }
        lastEarned = earned;
        int next = earned < 3 ? GameSettings.StarThresholds[earned] : 0;
        progress.text = next > 0 ? $"Level {level} / {next}" : $"Level {level}  MAX";
    }

    void Update()
    {
        Juice.ReleaseIdleEmitter();
        if ((paused || result.activeSelf) && Time.frameCount % 4 == 0) LegacyBack(false);
        bool showHud = !UIKit.MenuVisible() && (Time.timeScale > 0f || paused || result.activeSelf);
        if (hud.blocksRaycasts != showHud)
        {
            hud.alpha = showHud ? 1f : 0f;
            hud.blocksRaycasts = showHud;
            hud.interactable = showHud;
        }
        if (bannerT < 2f)
        {
            bannerT += Time.unscaledDeltaTime;
            float k = UIKit.EaseOutBack(bannerT / .35f);
            banner.rectTransform.localScale = Vector3.one * k;
            banner.color = new Color(UIKit.Gold.r, UIKit.Gold.g, UIKit.Gold.b, Mathf.Clamp01((2f - bannerT) * 3f));
        }
        else if (banner.text.Length > 0) banner.text = "";
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (paused) SetPanel(false);
        else if (result.activeSelf) HideResult();
        else if (Time.timeScale > 0f) SetPanel(true);
        else if (MenuPanelController.PausedMenu && MenuPanelController.PausedMenu.resumeMenu.activeInHierarchy)
            MenuPanelController.PausedMenu.StartGameWithoutResetLevel();
    }
}

// Code-built particle bursts so no extra assets are needed.
public static class Juice
{
    public static void Pulse(RectTransform rt) { if (!rt.TryGetComponent<Pulser>(out _)) rt.gameObject.AddComponent<Pulser>(); }

    static Material mat;
    static ParticleSystem emitter;
    static float releaseAt;

    internal static void ReleaseIdleEmitter()
    {
        if (!emitter || Time.unscaledTime < releaseAt) return;
        Object.Destroy(emitter.gameObject);
        emitter = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init() => mat = Resources.Load<Material>("FX/Particle");

    public static void Burst(Vector3 pos, Color color, int count = 30, float speed = 6f)
    {
        if (!mat) return;
        if (!emitter) emitter = CreateEmitter();
        emitter.transform.position = pos;
        var main = emitter.main;
        main.startSpeed = speed;
        main.startColor = color;
        releaseAt = Time.unscaledTime + 8f;
        emitter.Emit(count);
    }

    static ParticleSystem CreateEmitter()
    {
        var go = new GameObject("Burst");
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.maxParticles = 120;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = 0.8f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
        main.gravityModifier = 1f;
        main.useUnscaledTime = true;
        var em = ps.emission; em.enabled = false;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.4f;
        var col = ps.colorOverLifetime; col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                  new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) });
        col.color = g;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
        return ps;
    }

    public static void AttachTrail(GameObject ball)
    {
        if (!mat || !ball) return;
        var tr = ball.AddComponent<TrailRenderer>();
        tr.sharedMaterial = mat;
        tr.time = 0.35f;
        tr.widthCurve = new AnimationCurve(new Keyframe(0, 0.9f), new Keyframe(1, 0f));
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, .75f, .3f) * 1.6f, 0), new GradientColorKey(new Color(1f, .3f, .2f), 1) },
                  new[] { new GradientAlphaKey(.9f, 0), new GradientAlphaKey(0, 1) });
        tr.colorGradient = g;
        tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        tr.receiveShadows = false;
        tr.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
        tr.generateLightingData = false;
        tr.minVertexDistance = 0.35f;
    }
}

public class Pulser : MonoBehaviour
{
    float t;
    void OnEnable() { t = 0; }
    void Update()
    {
        t += Time.unscaledDeltaTime / .45f;
        transform.localScale = Vector3.one * (1f + .6f * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI));
        if (t >= 1f) { transform.localScale = Vector3.one; Destroy(this); }
    }
}
