using System.Collections.Generic;
using UnityEngine;

public enum Ability { Jump, DoubleJump, SuperJump, Glide, Dash, Slam }

public class BallDef
{
    public string name, abilityName, desc;
    public Color color, accent;
    public float scale = 1f, mass = 50f, damping, bounce, cooldown;
    public Ability ability;
    public int price;
}

// All balls are generated in code (no models needed): a cute faced sphere with its own physics and ability.
public static class BallCatalog
{
    static Color H(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }

    public static readonly BallDef[] All =
    {
        new BallDef { name = "Sunny", color = H("FF8A1F"), accent = H("FFE08A"), ability = Ability.Jump, abilityName = "JUMP", desc = "Hop while rolling on the ground.", price = 0 },
        new BallDef { name = "Berry", color = H("FF5FA2"), accent = H("FFD1E6"), mass = 40f, bounce = .75f, ability = Ability.DoubleJump, abilityName = "DOUBLE JUMP", desc = "Jump again in mid-air. Very bouncy.", price = 300 },
        new BallDef { name = "Feather", color = H("5FE0B8"), accent = H("E8FFF6"), scale = .85f, mass = 25f, ability = Ability.Glide, abilityName = "GLIDE", desc = "Float slowly down for 2 seconds.", cooldown = 3.5f, price = 600 },
        new BallDef { name = "Comet", color = H("3A86FF"), accent = H("BFE0FF"), mass = 45f, ability = Ability.Dash, abilityName = "DASH", desc = "A quick burst of speed forward.", cooldown = 2.2f, price = 900 },
        new BallDef { name = "Boulder", color = H("F5B82E"), accent = H("FFF0B0"), scale = 1.2f, mass = 120f, ability = Ability.Slam, abilityName = "SLAM", desc = "Smash down hard, shaking the island.", cooldown = 3f, price = 1300 },
        new BallDef { name = "Rocket", color = H("9B6BFF"), accent = H("E4D4FF"), scale = .95f, mass = 55f, bounce = .3f, ability = Ability.SuperJump, abilityName = "SUPER JUMP", desc = "Launch high above the clouds.", cooldown = 4f, price = 1800 },
    };

    static readonly Dictionary<int, Sprite> icons = new Dictionary<int, Sprite>();

    public static int Clamp(int i) => Mathf.Clamp(i, 0, All.Length - 1);

    public static GameObject Create(int index)
    {
        var d = All[Clamp(index)];
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Ball_" + d.name;
        go.transform.localScale = Vector3.one * 2f * d.scale;
        go.GetComponent<Renderer>().sharedMaterial = Fairy.Mat(d.color, .12f, .75f);

        var rb = go.AddComponent<Rigidbody>();
        rb.mass = d.mass;
        rb.linearDamping = d.damping;
        rb.angularDamping = .05f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        var col = go.GetComponent<SphereCollider>();
        col.material = new PhysicsMaterial("Ball") { bounciness = d.bounce, dynamicFriction = .5f, staticFriction = .5f, bounceCombine = PhysicsMaterialCombine.Maximum };

        Part(go.transform, new Vector3(0, 0, 0), new Vector3(1.01f, .13f, 1.01f), Quaternion.Euler(0, 0, 35), Fairy.Mat(d.accent, .1f));
        for (int s = -1; s <= 1; s += 2)
        {
            Part(go.transform, new Vector3(.17f * s, .14f, .45f), new Vector3(.2f, .24f, .12f), Quaternion.identity, Fairy.Mat(Color.white, .2f));
            Part(go.transform, new Vector3(.17f * s, .13f, .5f), new Vector3(.1f, .13f, .06f), Quaternion.identity, Fairy.Mat(new Color(.1f, .08f, .25f), 0f));
        }
        go.AddComponent<BallAbility>().def = d;
        return go;
    }

    static void Part(Transform parent, Vector3 pos, Vector3 scale, Quaternion rot, Material m)
    {
        var p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Object.DestroyImmediate(p.GetComponent<Collider>());
        p.GetComponent<Renderer>().sharedMaterial = m;
        p.transform.SetParent(parent, false);
        p.transform.localPosition = pos;
        p.transform.localRotation = rot;
        p.transform.localScale = scale;
    }

    // Flat shaded ball picture for the shop cards.
    public static Sprite Icon(int index)
    {
        index = Clamp(index);
        if (icons.TryGetValue(index, out var cached) && cached) return cached;
        var d = All[index];
        const int n = 128;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        var px = new Color[n * n];
        Vector2 c = new Vector2(n / 2f, n / 2f);
        float r = n / 2f - 3f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 p = new Vector2(x, y) - c;
                float dist = p.magnitude;
                float edge = Mathf.Clamp01(r - dist + 1f);
                if (edge <= 0f) { px[y * n + x] = Color.clear; continue; }
                Vector2 nrm = p / r;
                float z = Mathf.Sqrt(Mathf.Max(0f, 1f - nrm.sqrMagnitude));
                float light = Mathf.Clamp01(Vector3.Dot(new Vector3(nrm.x, nrm.y, z), new Vector3(-.4f, .6f, .7f).normalized));
                Color col = Color.Lerp(d.color * .55f, Color.Lerp(d.color, Color.white, .35f), light);
                float band = Mathf.Abs((p.x * .82f - p.y * .57f)) / r;
                if (band < .09f) col = Color.Lerp(col, d.accent, .9f);
                float spec = Mathf.Clamp01(1f - Vector2.Distance(nrm, new Vector2(-.38f, .45f)) * 4.5f);
                col = Color.Lerp(col, Color.white, spec * .7f);
                col.a = edge;
                px[y * n + x] = col;
            }
        for (int s = -1; s <= 1; s += 2)
        {
            Blob(px, n, new Vector2(n / 2f + 20f * s, n / 2f + 6f), 10f, 13f, Color.white);
            Blob(px, n, new Vector2(n / 2f + 20f * s, n / 2f + 4f), 5.5f, 7.5f, new Color(.1f, .08f, .25f));
        }
        tex.SetPixels(px);
        tex.Apply(false, true);
        var sp = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(.5f, .5f), 100f);
        icons[index] = sp;
        return sp;
    }

    static void Blob(Color[] px, int n, Vector2 center, float rx, float ry, Color col)
    {
        for (int y = Mathf.Max(0, (int)(center.y - ry - 1)); y < Mathf.Min(n, (int)(center.y + ry + 1)); y++)
            for (int x = Mathf.Max(0, (int)(center.x - rx - 1)); x < Mathf.Min(n, (int)(center.x + rx + 1)); x++)
            {
                float e = new Vector2((x - center.x) / rx, (y - center.y) / ry).magnitude;
                float a = Mathf.Clamp01((1f - e) * Mathf.Min(rx, ry));
                if (a > 0f) px[y * n + x] = Color.Lerp(px[y * n + x], col, a);
            }
    }
}
