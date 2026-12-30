using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Home screen drawn over the live 3D scene. The old scene buttons stay in place (hidden) and receive the clicks.
public class MenuUI : MonoBehaviour
{
    static MenuUI instance;

    Canvas canvas;
    GameObject home;
    CanvasGroup oldButtons;
    Image oldBackground;
    Text coins;
    Button start;
    bool shown;
    readonly System.Collections.Generic.List<CanvasGroup> hud = new System.Collections.Generic.List<CanvasGroup>();
    readonly System.Collections.Generic.Dictionary<string, Button> map = new System.Collections.Generic.Dictionary<string, Button>();

    internal static void Boot()
    {
        if (instance) return;
        var go = new GameObject("MenuUI");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<MenuUI>();
    }

    void Awake()
    {
        canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 12;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800, 360);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();

        var shade = Rt("Shade", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        home = shade.gameObject;
        var shadeImg = home.AddComponent<Image>();
        shadeImg.sprite = UIKit.MenuGradient();
        shadeImg.color = Color.white;
        shadeImg.raycastTarget = false;

        var safe = Rt("Safe", shade, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        safe.gameObject.AddComponent<AngryBall.SafeAreaFitter>();

        var bc = new Vector2(.5f, 0f);
        var plat = Rt("Platform", shade, bc, bc, new Vector2(0, 8), new Vector2(460, 30));
        var pi = plat.gameObject.AddComponent<Image>(); UIKit.Round(pi, UIKit.Green); pi.raycastTarget = false;
        UIKit.Toy(pi, 3f);
        var ps = plat.gameObject.AddComponent<Shadow>(); ps.effectColor = new Color32(0x4A, 0x8F, 0x33, 255); ps.effectDistance = new Vector2(0, -10);
        var tex = Resources.Load<Texture2D>("UI/ball");
        if (tex)
        {
            var ball = Rt("Ball", shade, bc, bc, new Vector2(250, 52), new Vector2(84, 84));
            var bi = ball.gameObject.AddComponent<Image>();
            bi.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(.5f, .5f));
            bi.raycastTarget = false;
            ball.gameObject.AddComponent<Bob>();
        }

        var top = new Vector2(.5f, 1f);
        var l1 = Label("Logo1", safe, "ANGRY", 60, top, new Vector2(0, -42), new Vector2(420, 64), UIKit.Coral, true, TextAnchor.MiddleCenter);
        var l2 = Label("Logo2", safe, "BALL", 60, top, new Vector2(0, -96), new Vector2(420, 64), UIKit.Coral, true, TextAnchor.MiddleCenter);
        l1.font = l2.font = UIKit.LogoFont;
        Label("Tag", safe, "TILT \u00B7 ROLL \u00B7 DROP", 14, top, new Vector2(0, -136), new Vector2(380, 22), UIKit.Ink, false, TextAnchor.MiddleCenter);

        var play = MakeButton("Play", safe, "Play", UIKit.Coral, top, new Vector2(0, -184), new Vector2(240, 56), 30, "START");
        play.gameObject.AddComponent<Pulser>();
        MakeButton("Shop", safe, "Shop", UIKit.Amber, top, new Vector2(-136, -246), new Vector2(124, 40), 18, "STORE");
        MakeButton("Runs", safe, "Best runs", UIKit.Green, top, new Vector2(0, -246), new Vector2(124, 40), 18, "STATS");
        MakeButton("Settings", safe, "Settings", UIKit.Amber, top, new Vector2(136, -246), new Vector2(124, 40), 18, null, () => GameUI.OpenSettings());
        if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
            MakeButton("Quit", safe, "Quit", UIKit.Coral, new Vector2(1f, 0f), new Vector2(-60, 24), new Vector2(90, 32), 14, "EXIT");

        var tr = new Vector2(1f, 1f);
        var chip = Rt("Coins", safe, tr, tr, new Vector2(-84, -34), new Vector2(124, 40));
        var ci = chip.gameObject.AddComponent<Image>(); UIKit.Round(ci, UIKit.Cream); UIKit.Toy(ci, 2.5f); ci.raycastTarget = false;
        coins = Label("Value", chip, "", 24, Vector2.zero, Vector2.zero, Vector2.zero, UIKit.Ink, false, TextAnchor.MiddleCenter);
        var cr = coins.rectTransform; cr.anchorMin = Vector2.zero; cr.anchorMax = Vector2.one; cr.offsetMin = cr.offsetMax = Vector2.zero;

        home.SetActive(false);
    }

    float nextSweep;

    void BindOld()
    {
        var sb = UIKit.StartButton;
        if (sb == start) return;
        start = sb;
        shown = false;
        home.SetActive(false);
        map.Clear();
        oldButtons = null; oldBackground = null;
        if (!sb) return;
        var group = sb.transform.parent;
        oldButtons = group.GetComponent<CanvasGroup>() ?? group.gameObject.AddComponent<CanvasGroup>();
        foreach (var b in group.GetComponentsInChildren<Button>(true))
        {
            var t = b.GetComponentInChildren<TMP_Text>(true);
            if (!t) continue;
            string s = t.text.ToUpperInvariant();
            foreach (var key in new[] { "START", "STORE", "STATS", "EXIT" })
                if (s.Contains(key)) map[key] = b;
        }
        hud.Clear();
        foreach (var tf in FindObjectsByType<Transform>(FindObjectsInactive.Include))
        {
            bool named = tf.name == "Stop" || tf.name == "CoinText" || tf.name == "LevelText" || tf.name == "CoinImage" || tf.name == "LevelImage" || tf.GetComponent<TouchStick>();
            if (!named || tf.GetComponentInParent<MenuPanelController>(true) || tf.GetComponentInParent<GameUI>(true) || tf.GetComponentInParent<MenuUI>(true)) continue;
            hud.Add(tf.GetComponent<CanvasGroup>() ?? tf.gameObject.AddComponent<CanvasGroup>());
        }
        var mpc = sb.GetComponentInParent<MenuPanelController>(true);
        if (mpc && mpc.background) oldBackground = mpc.background.GetComponent<Image>();
        if (mpc) FixStore(mpc.transform);
        foreach (var im in FindObjectsByType<Image>(FindObjectsInactive.Include))
            if (im.name.StartsWith("CoinImage") && im.GetComponentInParent<GameUI>(true) == null) im.color = UIKit.Gold;
    }

    // The legacy store page was laid out for taller cards; give the card list its own band and shrink the footer controls.
    static void FixStore(Transform root)
    {
        var scroll = root.Find("Store/ScrollArea") as RectTransform;
        if (scroll) { scroll.sizeDelta = new Vector2(720, 268); scroll.anchoredPosition = new Vector2(0, -140); }
        var back = root.Find("Store/Back (1)") as RectTransform;
        if (back) { back.sizeDelta = new Vector2(170, 50); back.anchoredPosition = new Vector2(0, -152); }
        var back0 = root.Find("Back") as RectTransform;
        if (back0) { back0.sizeDelta = new Vector2(170, 50); back0.anchoredPosition = new Vector2(0, -152); }
        var coin = root.Find("Store/CoinImage") as RectTransform;
        if (coin) { coin.anchoredPosition = new Vector2(200, -152); coin.localScale = Vector3.one; coin.sizeDelta = new Vector2(40, 40); }

        // Legacy text sat on a dark background; on the cream toy-box pages it needs the ink colour and a size that fits.
        foreach (var t in root.GetComponentsInChildren<TMPro.TMP_Text>(true))
        {
            if (t.GetComponentInParent<Button>(true) != null) { t.font = UIKit.TmpFont; t.enableAutoSizing = true; t.fontSizeMax = t.fontSize; t.fontSizeMin = 8; t.fontSize = Mathf.Min(t.fontSize, 30); continue; }
            if (System.Text.RegularExpressions.Regex.IsMatch(t.text ?? "", "^(WEIGHT|Size)|- BUY")) { t.enabled = false; continue; }
            t.color = UIKit.Ink;
            t.font = UIKit.TmpFont;
            t.enableAutoSizing = true; t.fontSizeMax = Mathf.Min(t.fontSize, 40); t.fontSizeMin = 8;
        }
        var grid = root.Find("Stats/Grid") as RectTransform;
        if (grid)
        {
            grid.localScale = Vector3.one * .62f;
            var glg = grid.GetComponent<GridLayoutGroup>();
            if (glg) { glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount; glg.constraintCount = 1; glg.cellSize = new Vector2(700, 64); glg.spacing = Vector2.zero; glg.childAlignment = TextAnchor.UpperCenter; }
        }
        var stats = root.Find("Stats");
        if (stats && !stats.Find("Card"))
        {
            var card = Rt("Card", stats, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(0, 12), new Vector2(580, 290));
            var ci = card.gameObject.AddComponent<Image>(); UIKit.Round(ci, UIKit.Cream); UIKit.Toy(ci, 3f); ci.raycastTarget = false;
            card.SetAsFirstSibling();
        }

        var pause = root.Find("Resume");
        if (pause)
        {
            string[] names = { "Level", "Resume", "Restart" };
            float[] ys = { 84, 18, -44 };
            for (int i = 0; i < names.Length; i++)
            {
                var r = pause.Find(names[i]) as RectTransform;
                if (!r) continue;
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f);
                r.anchoredPosition = new Vector2(0, ys[i]); r.sizeDelta = new Vector2(240, 48); r.localScale = Vector3.one;
                foreach (Transform c in r) if (c.GetComponent<Image>() && c.GetComponent<TMPro.TMP_Text>() == null) c.gameObject.SetActive(false);
                var im = r.GetComponent<Image>();
                if (names[i] == "Level") { UIKit.Round(im, UIKit.Cream); UIKit.Toy(im, 3f); }
            }
        }
    }

    void Update()
    {
        BindOld();
        if (Time.unscaledTime > nextSweep) { nextSweep = Time.unscaledTime + 1f; UIKit.SweepStyle(); }
        bool vis = start && start.isActiveAndEnabled && start.gameObject.activeInHierarchy;
        if (vis != shown)
        {
            shown = vis;
            home.SetActive(vis);
            if (oldButtons) { oldButtons.alpha = vis ? 0f : 1f; oldButtons.blocksRaycasts = !vis; oldButtons.interactable = !vis; }
            if (oldBackground) oldBackground.enabled = !vis;
            foreach (var g in hud) if (g) g.alpha = vis ? 0f : 1f;
        }
        if (vis && Manager.manager) coins.text = "\u2605 " + Manager.manager.coin;
    }

    static RectTransform Rt(string name, Transform parent, Vector2 min, Vector2 max, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = min; rt.anchorMax = max;
        if (min == Vector2.zero && max == Vector2.one) { rt.offsetMin = rt.offsetMax = Vector2.zero; }
        else { rt.anchoredPosition = pos; rt.sizeDelta = size; }
        return rt;
    }

    static Text Label(string name, Transform parent, string text, int size, Vector2 anchor, Vector2 pos, Vector2 sz, Color color, bool outline, TextAnchor align)
    {
        var rt = Rt(name, parent, anchor, anchor, pos, sz);
        if (anchor.x == 0f && align == TextAnchor.MiddleLeft) rt.pivot = new Vector2(.5f, .5f);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = UIKit.Font; t.text = text; t.fontSize = size; t.alignment = align; t.color = color; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        if (outline)
        {
            var o = rt.gameObject.AddComponent<Outline>();
            o.effectColor = UIKit.Ink; o.effectDistance = new Vector2(2.5f, -2.5f);
        }
        return t;
    }

    Button MakeButton(string name, Transform parent, string label, Color color, Vector2 anchor, Vector2 pos, Vector2 size, int fontSize, string target, UnityEngine.Events.UnityAction action = null)
    {
        var rt = Rt(name, parent, anchor, anchor, pos, size);
        var img = rt.gameObject.AddComponent<Image>();
        UIKit.Round(img, color);
        UIKit.Toy(img, 3f);
        var sh = rt.gameObject.AddComponent<Shadow>(); sh.effectColor = Color.Lerp(color, UIKit.Ink, .35f); sh.effectDistance = new Vector2(0, -6);
        var b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        rt.gameObject.AddComponent<PressScale>();
        rt.gameObject.AddComponent<MenuEntrance>().delay = parent.childCount * .04f;
        var t = Label("Label", rt, label, fontSize, new Vector2(.5f, .5f), Vector2.zero, size, color == UIKit.Coral ? Color.white : UIKit.Ink, false, TextAnchor.MiddleCenter);
        t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
        t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;
        if (action != null) b.onClick.AddListener(action);
        else if (target != null) b.onClick.AddListener(() => { if (map.TryGetValue(target, out var old) && old) old.onClick.Invoke(); });
        return b;
    }
}

// Slides and fades a menu element in each time the menu opens.
public class MenuEntrance : MonoBehaviour
{
    public float delay;
    CanvasGroup g;
    RectTransform rt;
    Vector2 home;
    float t;

    void Awake()
    {
        rt = (RectTransform)transform;
        home = rt.anchoredPosition;
        g = gameObject.AddComponent<CanvasGroup>();
    }

    void OnEnable() { t = -delay; Apply(0f); }

    void Update()
    {
        if (t >= 1f) return;
        t += Time.unscaledDeltaTime / .45f;
        Apply(Mathf.Clamp01(t));
    }

    void Apply(float k)
    {
        float e = UIKit.EaseOutBack(k);
        g.alpha = Mathf.Clamp01(k * 2f);
        rt.anchoredPosition = home + new Vector2(-70f * (1f - e), 0f);
    }
}
