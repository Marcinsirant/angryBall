using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Special move of the current ball. Triggered by the on-screen ability button or the Space key.
public class BallAbility : MonoBehaviour
{
    public static BallAbility Current;
    public static bool Request;

    public BallDef def;
    Rigidbody rb;
    float radius, cooldown, glide, lastJump;
    int airJumps;
    bool slamming;

    public bool Ready => cooldown <= 0f && (def.ability != Ability.DoubleJump || airJumps < 1 || Grounded);
    public float CooldownFill => def.cooldown > 0f ? Mathf.Clamp01(cooldown / def.cooldown) : 0f;

    bool Grounded => Physics.Raycast(transform.position, Vector3.down, radius + .3f, ~0, QueryTriggerInteraction.Ignore);

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Current = this;
    }

    void Start() => radius = GetComponent<SphereCollider>().radius * transform.lossyScale.x;

    void OnDestroy() { if (Current == this) Current = null; }

    void Update()
    {
        bool press = Request || Input.GetKeyDown(KeyCode.Space);
        Request = false;
        if (Time.timeScale <= 0f) return;
        if (cooldown > 0f) cooldown -= Time.deltaTime;
        if (Time.time > lastJump + .15f && Grounded) airJumps = 0;
        if (press) Use();
    }

    void FixedUpdate()
    {
        if (glide <= 0f) return;
        glide -= Time.fixedDeltaTime;
        rb.AddForce(-Physics.gravity * .88f, ForceMode.Acceleration);
        var v = rb.linearVelocity;
        if (v.y < -2.2f) { v.y = -2.2f; rb.linearVelocity = v; }
    }

    void Use()
    {
        bool grounded = Grounded;
        switch (def.ability)
        {
            case Ability.Jump:
                if (grounded) Jump(8f);
                break;
            case Ability.DoubleJump:
                if (grounded) Jump(8f);
                else if (airJumps < 1) { airJumps++; Jump(8f); }
                break;
            case Ability.SuperJump:
                if (cooldown <= 0f) { cooldown = def.cooldown; Jump(13f); }
                break;
            case Ability.Glide:
                if (cooldown <= 0f) { cooldown = def.cooldown; glide = 2f; if (grounded) Jump(3.5f); Juice.Burst(transform.position, def.accent, 16, 3f); }
                break;
            case Ability.Dash:
                if (cooldown <= 0f)
                {
                    cooldown = def.cooldown;
                    Vector3 dir = rb.linearVelocity; dir.y = 0;
                    if (dir.sqrMagnitude < .5f && Camera.main) { dir = Camera.main.transform.forward; dir.y = 0; }
                    dir.Normalize();
                    rb.linearVelocity += dir * 13f;
                    Juice.Burst(transform.position, def.color, 24, 6f);
                    Shake(.2f, .15f);
                }
                break;
            case Ability.Slam:
                if (cooldown > 0f) break;
                cooldown = def.cooldown;
                if (grounded) StartCoroutine(HopSlam());
                else StartSlam();
                break;
        }
    }

    IEnumerator HopSlam()
    {
        Jump(6f);
        yield return new WaitForSeconds(.3f);
        StartSlam();
    }

    void StartSlam()
    {
        var v = rb.linearVelocity; v.y = -22f; rb.linearVelocity = v;
        slamming = true;
    }

    void Jump(float speed)
    {
        var v = rb.linearVelocity; v.y = speed; rb.linearVelocity = v;
        lastJump = Time.time;
        Juice.Burst(transform.position + Vector3.down * radius, def.accent, 14, 3f);
        GameSettings.Vibrate();
    }

    void OnCollisionEnter(Collision c)
    {
        if (!slamming) return;
        slamming = false;
        Juice.Burst(c.GetContact(0).point, def.color, 40, 8f);
        Shake(.7f, .35f);
        GameSettings.Vibrate();
    }

    static void Shake(float amount, float time) { if (FollowCamera.Instance) FollowCamera.Instance.Shake(amount, time); }
}

// Round ability button in the HUD, with a cooldown sweep.
public class AbilityHud : MonoBehaviour
{
    Image fill, face;
    Text label;
    CanvasGroup group;
    BallAbility shown;

    public static void Create(Transform parent)
    {
        var go = new GameObject("AbilityButton", typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(.5f, 0f);
        rt.pivot = new Vector2(.5f, 0f);
        rt.anchoredPosition = new Vector2(0, 34);
        rt.sizeDelta = new Vector2(76, 76);
        var h = go.AddComponent<AbilityHud>();
        h.face = go.AddComponent<Image>();
        h.face.sprite = UIKit.Circle();
        h.face.color = UIKit.Violet;
        var b = go.AddComponent<Button>();
        b.targetGraphic = h.face;
        b.onClick.AddListener(() => BallAbility.Request = true);
        go.AddComponent<PressScale>();
        h.group = go.AddComponent<CanvasGroup>();

        var f = new GameObject("Cooldown", typeof(RectTransform), typeof(Image));
        f.transform.SetParent(go.transform, false);
        var frt = (RectTransform)f.transform;
        frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = frt.offsetMax = Vector2.zero;
        h.fill = f.GetComponent<Image>();
        h.fill.sprite = UIKit.Circle();
        h.fill.type = Image.Type.Filled;
        h.fill.fillMethod = Image.FillMethod.Radial360;
        h.fill.fillOrigin = 2;
        h.fill.color = new Color(.05f, .04f, .2f, .65f);
        h.fill.raycastTarget = false;

        var t = new GameObject("Label", typeof(RectTransform), typeof(Text));
        t.transform.SetParent(go.transform, false);
        var trt = (RectTransform)t.transform;
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = new Vector2(4, 4); trt.offsetMax = new Vector2(-4, -4);
        h.label = t.GetComponent<Text>();
        h.label.font = UIKit.Font;
        h.label.fontSize = 15;
        h.label.alignment = TextAnchor.MiddleCenter;
        h.label.horizontalOverflow = HorizontalWrapMode.Wrap;
        h.label.color = Color.white;
        h.label.raycastTarget = false;
        var o = t.AddComponent<Outline>();
        o.effectColor = new Color(UIKit.Ink.r, UIKit.Ink.g, UIKit.Ink.b, .9f);
        o.effectDistance = new Vector2(1.5f, -1.5f);
    }

    void Update()
    {
        var a = BallAbility.Current;
        bool on = a != null && Time.timeScale > 0f;
        group.alpha = on ? 1f : 0f;
        group.blocksRaycasts = on;
        if (!on) return;
        if (a != shown) { shown = a; label.text = a.def.abilityName.Replace(" ", "\n"); }
        fill.fillAmount = a.CooldownFill;
        face.color = a.Ready ? UIKit.Violet : new Color(.45f, .4f, .65f);
    }
}
