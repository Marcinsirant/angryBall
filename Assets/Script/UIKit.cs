using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Shared look for every UI screen: rounded flat-shaded sprites, one palette, press/pop animations.
// All art is generated in code; the only imported asset is the Lilita One font (SIL OFL).
public static class UIKit
{
    public static readonly Color Ink = new Color32(0x3B, 0x2A, 0x1E, 255);
    public static readonly Color Gold = new Color32(0xFF, 0xC8, 0x3D, 255);
    public static readonly Color Green = new Color32(0x6C, 0xC2, 0x4A, 255);
    public static readonly Color Coral = new Color32(0xF2, 0x5C, 0x54, 255);
    public static readonly Color Blue = new Color32(0xFF, 0x9F, 0x1C, 255);
    public static readonly Color Violet = new Color32(0xFF, 0x9F, 0x1C, 255);
    public static readonly Color Teal = new Color32(0x6C, 0xC2, 0x4A, 255);
    public static readonly Color Cream = new Color32(0xFF, 0xF9, 0xEC, 255);
    public static readonly Color Amber = new Color32(0xFF, 0x9F, 0x1C, 255);

    static Sprite round, circle, ball, gradient;
    static Font font;

    static Font logo, ui;
    public static Font LogoFont => logo ? logo : (logo = Resources.Load<Font>("Fonts/LilitaOne-Regular") ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
    static TMP_FontAsset tmpFont;
    public static TMP_FontAsset TmpFont => tmpFont ? tmpFont : (tmpFont = TMP_FontAsset.CreateFontAsset(Font));
    public static Font Font_Old => font ? font : (font = Resources.Load<Font>("Fonts/LilitaOne-Regular") ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
    public static Font Font => ui ? ui : (ui = Resources.Load<Font>("Fonts/Rubik-Bold") ?? LogoFont);

    public static Sprite Round()
    {
        if (round) return round;
        const int n = 64; const float r = 14f;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x + .5f - n / 2f) - (n / 2f - r), 0), dy = Mathf.Max(Mathf.Abs(y + .5f - n / 2f) - (n / 2f - r), 0);
                float a = Mathf.Clamp01(.5f - (Mathf.Sqrt(dx * dx + dy * dy) - r));
                float shade = 1f;
                t.SetPixel(x, y, new Color(shade, shade, shade, a));
            }
        t.Apply(false, true);
        return round = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(18, 18, 18, 18));
    }

    static Sprite flat;
    public static Sprite Flat()
    {
        if (flat) return flat;
        var t = new Texture2D(1, 1, TextureFormat.RGBA32, false); t.SetPixel(0, 0, Color.white); t.Apply(false, true);
        return flat = Sprite.Create(t, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
    }

    public static Sprite Circle()
    {
        if (circle) return circle;
        const int n = 64;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(n / 2f, n / 2f)) - n / 2f + 1f;
                t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(.5f - d)));
            }
        t.Apply(false, true);
        return circle = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
    }

    // The logo: a glossy orange ball with a grumpy face.
    public static Sprite Ball()
    {
        if (ball) return ball;
        const int n = 256;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var lit = new Vector2(.36f * n, .66f * n);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var p = new Vector2(x + .5f, y + .5f);
                float d = Vector2.Distance(p, new Vector2(n / 2f, n / 2f)) - n / 2f + 2f;
                float a = Mathf.Clamp01(.5f - d);
                float k = Mathf.Clamp01(Vector2.Distance(p, lit) / (n * .8f));
                var c = Color.Lerp(new Color32(0xFF, 0xB3, 0x47, 255), new Color32(0xE2, 0x4A, 0x1B, 255), k);
                float rim = Mathf.Clamp01(Vector2.Distance(p, new Vector2(n / 2f, n / 2f)) / (n / 2f));
                c = Color.Lerp(c, new Color32(0x7A, 0x1E, 0x2E, 255), Mathf.Pow(rim, 6f));
                float gloss = Mathf.Clamp01(1f - Vector2.Distance(p, new Vector2(.32f * n, .74f * n)) / (n * .1f));
                c = Color.Lerp(c, Color.white, gloss * .8f);
                // eyes and angry brows
                for (int eye = 0; eye < 2; eye++)
                {
                    float ex = eye == 0 ? .36f : .64f;
                    var e = new Vector2(ex * n, .5f * n);
                    float ed = Vector2.Distance(new Vector2(p.x, p.y * 1.15f), new Vector2(e.x, e.y * 1.15f));
                    if (ed < n * .075f) c = Color.white;
                    if (Vector2.Distance(p, e + new Vector2((ex < .5f ? 1 : -1) * n * .015f, -n * .01f)) < n * .033f) c = new Color32(0x3B, 0x2A, 0x1E, 255);
                    float dir = ex < .5f ? 1f : -1f;
                    var q = p - new Vector2(ex * n, .62f * n);
                    float along = q.x * dir, across = q.y - (-along * .55f);
                    if (Mathf.Abs(along) < n * .1f && Mathf.Abs(across) < n * .022f) c = new Color32(0x3B, 0x2A, 0x1E, 255);
                }
                if (Mathf.Abs(p.x - n / 2f) < n * .1f && Mathf.Abs(p.y - .3f * n - Mathf.Abs(p.x - n / 2f) * .6f) < n * .018f) c = new Color32(0x3B, 0x2A, 0x1E, 255);
                c.a = a;
                t.SetPixel(x, y, c);
            }
        t.Apply(false, true);
        return ball = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
    }

    internal static Sprite MenuGradient()
    {
        if (gradient) return gradient;
        Color top = new Color32(0xFF, 0xE7, 0xB8, 255), bottom = new Color32(0xCF, 0xE8, 0xB0, 255);
        const int h = 128;
        var t = new Texture2D(2, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        for (int y = 0; y < h; y++)
        {
            float k = y / (h - 1f);
            Color mid = new Color32(0xFF, 0xF3, 0xDC, 255);
            var c = k > .45f ? Color.Lerp(mid, top, (k - .45f) / .55f) : Color.Lerp(bottom, mid, k / .45f);
            t.SetPixel(0, y, c); t.SetPixel(1, y, c);
        }
        t.Apply(false, true);
        return gradient = Sprite.Create(t, new Rect(0, 0, 2, h), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
    }

    internal static void Release(Sprite sprite)
    {
        if (!sprite) return;
        Object.Destroy(sprite.texture);
        Object.Destroy(sprite);
    }

    internal static void ReleaseSprites()
    {
        Release(round); Release(circle); Release(ball); Release(flat); Release(gradient);
        round = circle = ball = flat = gradient = null;
    }

    public static readonly Color EmptyStar = new Color(.85f, .76f, .6f, 1f);

    // Keeps one typeface (Rubik) on every screen and re-skins the legacy HUD icons; the logo keeps Lilita One.
    internal static void SweepStyle()
    {
        foreach (var t in Object.FindObjectsByType<Text>(FindObjectsInactive.Include))
            if (!t.name.StartsWith("Logo") && t.font != Font) t.font = Font;
        foreach (var t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (t.characterSpacing != 0f) t.characterSpacing = 0f;
            if (t.font == TmpFont) continue;
            t.font = TmpFont;
            if (t.GetComponentInParent<MenuPanelController>(true) == null && t.GetComponentInParent<GameUI>(true) == null)
            {
                t.color = Color.white; t.outlineWidth = .28f; t.outlineColor = (Color32)Ink; t.fontStyle = FontStyles.Bold;
            }
        }
        foreach (var im in Object.FindObjectsByType<Image>(FindObjectsInactive.Include))
        {
            if (im.GetComponentInParent<GameUI>(true) != null || im.GetComponentInParent<MenuUI>(true) != null) continue;
            bool hud = im.transform.parent && im.transform.parent.name == "HudSafeArea";
            if (im.name.StartsWith("CoinImage") && im.sprite != GameUI.Star())
            {
                im.sprite = GameUI.Star(); im.color = Gold; Toy(im, 2f);
                if (hud)
                {
                    var chip = new GameObject("CoinChip", typeof(RectTransform), typeof(Image));
                    chip.transform.SetParent(im.transform.parent, false);
                    chip.transform.SetSiblingIndex(im.transform.GetSiblingIndex());
                    var cr = (RectTransform)chip.transform;
                    cr.anchorMin = cr.anchorMax = cr.pivot = Vector2.one; cr.anchoredPosition = new Vector2(-70, -14); cr.sizeDelta = new Vector2(150, 36);
                    var chipImg = chip.GetComponent<Image>(); Round(chipImg, Cream); Toy(chipImg, 2.5f); chipImg.raycastTarget = false;
                    var r = im.rectTransform;
                    r.anchorMin = r.anchorMax = r.pivot = Vector2.one; r.anchoredPosition = new Vector2(-76, -14); r.sizeDelta = new Vector2(36, 36); r.localScale = Vector3.one;
                }
                var tx = im.GetComponentInChildren<TMP_Text>(true);
                if (tx)
                {
                    var tr = tx.rectTransform;
                    tr.anchorMin = tr.anchorMax = new Vector2(0f, .5f); tr.pivot = new Vector2(1f, .5f); tr.anchoredPosition = new Vector2(-6, 0); tr.sizeDelta = new Vector2(140, 36); tr.localScale = Vector3.one;
                    tx.enableAutoSizing = false; tx.fontSize = 24; tx.color = Ink; tx.outlineWidth = 0f; tx.alignment = TextAlignmentOptions.Right; tx.textWrappingMode = TextWrappingModes.NoWrap;
                }
            }
            else if (im.name.StartsWith("LevelImage") && hud) im.gameObject.SetActive(false);
            else if (im.name == "Stop" && im.sprite != Round())
            {
                var sb = im.GetComponent<Button>();
                if (sb) { var cb = sb.colors; cb.normalColor = Color.white; sb.colors = cb; }
                var sr = im.rectTransform;
                sr.anchorMin = sr.anchorMax = sr.pivot = Vector2.one; sr.anchoredPosition = new Vector2(-14, -14);
                Round(im, Cream); Toy(im, 2.5f);
                foreach (var c in im.GetComponentsInChildren<Image>(true)) if (c != im && c.name != "PauseBar") c.gameObject.SetActive(false);
                sr.sizeDelta = new Vector2(64, 64);
                for (int i = 0; i < 2; i++)
                {
                    var bar = new GameObject("PauseBar", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                    bar.SetParent(sr, false);
                    bar.anchorMin = bar.anchorMax = bar.pivot = new Vector2(.5f, .5f);
                    bar.sizeDelta = new Vector2(10, 28); bar.anchoredPosition = new Vector2(i == 0 ? -9 : 9, 0);
                    var bi = bar.GetComponent<Image>(); Round(bi, Ink); bi.raycastTarget = false;
                }
            }
        }
    }

    // Thick dark outline: the toy-box look.
    public static void Toy(Graphic g, float d = 2.5f)
    {
        var o = g.GetComponent<Outline>() ?? g.gameObject.AddComponent<Outline>();
        o.effectColor = Ink; o.effectDistance = new Vector2(d, -d);
    }

    public static void Round(Image img, Color c)
    {
        img.sprite = Round(); img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 1f; img.color = c;
    }

    public static float EaseOutBack(float t)
    {
        t = Mathf.Clamp01(t) - 1f;
        return 1f + 2.70158f * t * t * t + 1.70158f * t * t;
    }

    static Color ForLabel(string s)
    {
        s = s.ToUpperInvariant();
        if (s.Contains("START") || s.Contains("RESUME") || s.Contains("CONTINUE")) return Green;
        if (s.Contains("EXIT") || s.Contains("BACK") || s.Contains("CLOSE")) return Coral;
        if (s.Contains("STORE") || s.Contains("RESTART")) return Amber;
        if (s.Contains("PLAY")) return Blue;
        if (s.Contains("OPTION")) return Violet;
        if (s.Contains("STAT")) return Teal;
        return Blue;
    }

    static Button startButton;
    internal static Button StartButton => startButton;
    static bool visible;
    static float nextCheck;
    internal static void InvalidateMenu() => nextCheck = 0f;
    public static bool MenuVisible()
    {
        if (Time.unscaledTime < nextCheck) return visible;
        nextCheck = Time.unscaledTime + .25f;
        return visible = startButton && startButton.isActiveAndEnabled;
    }

    // Re-skins the buttons, backgrounds and joysticks that live in the scene so they match the runtime UI.
    public static void StyleScene()
    {
        startButton = null;
        InvalidateMenu();
        foreach (var mpc in Object.FindObjectsByType<MenuPanelController>(FindObjectsInactive.Include))
        {
            if (mpc.background)
            {
                var bg = mpc.background.GetComponent<Image>();
                if (bg && (bg.sprite == null || bg.sprite.name != "UIKitGradient"))
                {
                    bg.sprite = MenuGradient();
                    bg.sprite.name = "UIKitGradient";
                    bg.type = Image.Type.Simple; bg.color = Color.white;
                    for (int i = bg.transform.childCount - 1; i >= 0; i--)
                        if (bg.transform.GetChild(i).GetComponent<Button>() == null && bg.transform.GetChild(i).name.StartsWith("Stripe"))
                            Object.Destroy(bg.transform.GetChild(i).gameObject);
                }
            }
            foreach (var p in mpc.pages) if (p && p.GetComponent<PopIn>() == null) p.AddComponent<PopIn>();
            if (mpc.resumeMenu && mpc.resumeMenu.GetComponent<PopIn>() == null) mpc.resumeMenu.AddComponent<PopIn>();
        }

        foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
        {
            if (b.GetComponentInParent<GameUI>(true) != null) continue;
            if (b.GetComponent<PressScale>() == null) b.gameObject.AddComponent<PressScale>();
            var img = b.targetGraphic as Image;
            var tmp = b.GetComponentInChildren<TMP_Text>(true);
            if (tmp && string.Equals(tmp.text?.Trim(), "START", System.StringComparison.OrdinalIgnoreCase))
            {
                startButton = b;
                if (!b.GetComponent<MenuWatcher>()) b.gameObject.AddComponent<MenuWatcher>();
            }
            if (img == null || tmp == null) continue;
            if (b.transform.childCount > 4) continue;
            var fill = ForLabel(tmp.text);
            Round(img, fill);
            Toy(img);
            tmp.color = fill == Coral ? Color.white : Ink;
        }

        SweepStyle();
        foreach (var img in Object.FindObjectsByType<Image>(FindObjectsInactive.Include))
        {
            string path = img.name;
            for (var t = img.transform.parent; t != null; t = t.parent) path = t.name + "/" + path;
            if (path.Contains("Joystick") && !img.GetComponentInParent<TouchStick>()) img.color = new Color(1f, 1f, 1f, .45f);
        }
    }

    static void AddLogo(Transform parent)
    {
        if (parent.Find("Logo") != null) return;
        var go = new GameObject("Logo", typeof(RectTransform), typeof(LogoVisibility));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(.74f, .42f);
        rt.sizeDelta = new Vector2(420, 420);
        var ballImg = new GameObject("Ball", typeof(RectTransform), typeof(Image), typeof(Bob));
        ballImg.transform.SetParent(rt, false);
        var br = (RectTransform)ballImg.transform;
        br.anchoredPosition = new Vector2(0, 40); br.sizeDelta = new Vector2(180, 180);
        var im = ballImg.GetComponent<Image>(); im.sprite = Ball(); im.raycastTarget = false;
        var title = new GameObject("Title", typeof(RectTransform), typeof(Text), typeof(Outline));
        title.transform.SetParent(rt, false);
        var tr = (RectTransform)title.transform;
        tr.anchoredPosition = new Vector2(0, -90); tr.sizeDelta = new Vector2(420, 90);
        var tx = title.GetComponent<Text>();
        tx.font = Font; tx.text = "ANGRY BALL"; tx.fontSize = 64; tx.alignment = TextAnchor.MiddleCenter;
        tx.color = Color.white; tx.raycastTarget = false; tx.resizeTextForBestFit = false;
        var o = title.GetComponent<Outline>(); o.effectColor = Ink; o.effectDistance = new Vector2(3, -3);
    }
}

public class MenuWatcher : MonoBehaviour
{
    void OnEnable() => UIKit.InvalidateMenu();
    void OnDisable() => UIKit.InvalidateMenu();
}

public class LogoVisibility : MonoBehaviour
{
    CanvasGroup g;
    void Awake() { g = gameObject.AddComponent<CanvasGroup>(); }
    void Update()
    {
        float alpha = UIKit.MenuVisible() ? 1f : 0f;
        if (g.alpha != alpha) g.alpha = alpha;
    }
}
public class Bob : MonoBehaviour
{
    Vector2 home;
    void Start() { home = ((RectTransform)transform).anchoredPosition; }
    void Update()
    {
        var rt = (RectTransform)transform;
        float t = Time.unscaledTime;
        rt.anchoredPosition = home + new Vector2(0, Mathf.Sin(t * 2f) * 10f);
        rt.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 1.3f) * 6f);
    }
}

public class PressScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    Vector3 baseScale;
    float target = 1f, cur = 1f;

    Graphic graphic;
    void Awake()
    {
        baseScale = transform.localScale;
        graphic = GetComponent<Button>().targetGraphic;
    }
    public void Rebase(float s) { baseScale = Vector3.one * s; transform.localScale = baseScale; }
    void OnEnable() => Canvas.willRenderCanvases += SizeHitArea;
    void OnDisable()
    {
        Canvas.willRenderCanvases -= SizeHitArea;
        cur = target = 1f;
        transform.localScale = baseScale;
    }

    void SizeHitArea()
    {
        Canvas.willRenderCanvases -= SizeHitArea;
        if (!graphic) return;
        var canvas = graphic.canvas;
        var rt = graphic.transform as RectTransform;
        if (!canvas || !rt) return;
        var scale = rt.lossyScale;
        float pixels = 48f * (Screen.dpi > 0f ? Screen.dpi / 160f : canvas.scaleFactor);
        float x = Mathf.Min(0f, (rt.rect.width - pixels / Mathf.Max(.001f, Mathf.Abs(scale.x))) * .5f);
        float y = Mathf.Min(0f, (rt.rect.height - pixels / Mathf.Max(.001f, Mathf.Abs(scale.y))) * .5f);
        graphic.raycastPadding = new Vector4(x, y, x, y);
    }
    public void OnPointerDown(PointerEventData e) { target = .92f; }
    public void OnPointerUp(PointerEventData e) { target = 1f; }
    public void OnPointerEnter(PointerEventData e) { if (target > .99f) target = 1.05f; }
    public void OnPointerExit(PointerEventData e) { target = 1f; }

    void Update()
    {
        if (Mathf.Approximately(cur, target)) return;
        cur = Mathf.MoveTowards(cur, target, Time.unscaledDeltaTime * 3f);
        cur = Mathf.Lerp(cur, target, Time.unscaledDeltaTime * 18f);
        transform.localScale = baseScale * cur;
    }
}

// Pops a panel in with a small overshoot whenever it becomes visible.
public class PopIn : MonoBehaviour
{
    float t;
    Vector3 baseScale;
    bool captured;

    void OnEnable()
    {
        if (!captured) { baseScale = transform.localScale; captured = true; }
        t = 0; transform.localScale = baseScale * .86f;
    }

    void Update()
    {
        if (t >= 1f) return;
        t += Time.unscaledDeltaTime / .28f;
        transform.localScale = baseScale * Mathf.LerpUnclamped(.86f, 1f, UIKit.EaseOutBack(t));
        if (t >= 1f) transform.localScale = baseScale;
    }
}
