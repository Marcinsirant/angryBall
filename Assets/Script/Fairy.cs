using System.Collections.Generic;
using UnityEngine;

// Fairy-tale floating-island look and the interactive board elements (bumpers, spring mushrooms, boost pads).
public static class Fairy
{
    static Material baseMat;
    static readonly Dictionary<int, Material> cache = new Dictionary<int, Material>();

    public static Material Mat(Color c, float glow = 0f, float smooth = .35f)
    {
        var c32 = (Color32)c;
        int key = (c32.r | c32.g << 8 | c32.b << 16 | c32.a << 24) * 31 + Mathf.RoundToInt(glow * 100f) * 7 + Mathf.RoundToInt(smooth * 100f);
        if (cache.TryGetValue(key, out var m) && m) return m;
        if (!baseMat) baseMat = Resources.Load<Material>("FX/FairyLit");
        m = baseMat ? new Material(baseMat) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", c);
        m.SetFloat("_Smoothness", smooth);
        m.SetColor("_EmissionColor", c * glow);
        cache[key] = m;
        return m;
    }

    public static GameObject Prim(PrimitiveType type, Transform parent, Vector3 pos, Vector3 size, Material m, bool keepCollider = false)
    {
        var go = GameObject.CreatePrimitive(type);
        if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        go.GetComponent<Renderer>().sharedMaterial = m;
        go.transform.SetParent(parent, true);
        go.transform.position = pos;
        go.transform.localScale = size;
        return go;
    }
}

public class PlatformFairy : MonoBehaviour
{
    static readonly Color[] Earth = { new Color32(0xB9, 0x7C, 0x55, 255), new Color32(0x9C, 0x62, 0x47, 255), new Color32(0x7C, 0x4D, 0x3E, 255) };
    static readonly Color Pink = new Color32(0xF2, 0x5C, 0x54, 255), Coral = new Color32(0xFF, 0x9F, 0x1C, 255), Cyan = new Color32(0x6C, 0xC2, 0x4A, 255);

    void Start()
    {
        var slab = FindSlab();
        if (slab == null) return;
        var b = slab.bounds;
        var holder = new GameObject("Fairy").transform;
        holder.SetParent(transform, false);
        var ls = transform.lossyScale;
        holder.localScale = new Vector3(1f / Mathf.Max(.0001f, ls.x), 1f / Mathf.Max(.0001f, ls.y), 1f / Mathf.Max(.0001f, ls.z));
        var rng = new System.Random(Mathf.RoundToInt(b.center.x * 13f + b.center.z * 29f) ^ 4177);

        Physics.SyncTransforms();
        Gimmicks(holder, b, rng);
        Island(holder, b);
        cloudRoot = new GameObject("Clouds").transform;
        Clouds(cloudRoot, b, rng);
    }

    // Clouds live in sky space, so they are not parented to the tilting platform.
    Transform cloudRoot;
    void OnDestroy() { if (cloudRoot) Destroy(cloudRoot.gameObject); }

    void Island(Transform h, Bounds b)
    {
        float w = b.size.x, d = b.size.z, y = b.min.y;
        Fairy.Prim(PrimitiveType.Sphere, h, new Vector3(b.center.x, y - 2.6f, b.center.z), new Vector3(w * .92f, 5f, d * .92f), Fairy.Mat(Earth[0], 0f, .15f));
        Fairy.Prim(PrimitiveType.Sphere, h, new Vector3(b.center.x, y - 6.4f, b.center.z), new Vector3(w * .62f, 7f, d * .62f), Fairy.Mat(Earth[1], 0f, .15f));
        Fairy.Prim(PrimitiveType.Sphere, h, new Vector3(b.center.x, y - 12f, b.center.z), new Vector3(w * .3f, 9f, d * .3f), Fairy.Mat(Earth[2], 0f, .15f));
        // Glowing crystal hanging below the island.
        Fairy.Prim(PrimitiveType.Sphere, h, new Vector3(b.center.x, y - 18f, b.center.z), new Vector3(2.4f, 6f, 2.4f), Fairy.Mat(new Color32(0x7B, 0xF5, 0xFF, 255), 1.4f, .8f));
    }

    void Clouds(Transform h, Bounds b, System.Random rng)
    {
        var white = Fairy.Mat(new Color(1f, .97f, 1f), .35f, .1f);
        for (int i = 0; i < 3; i++)
        {
            float side = rng.Next(2) == 0 ? -1f : 1f;
            Vector3 c = new Vector3(b.center.x + side * (b.extents.x + 6f + (float)rng.NextDouble() * 8f), b.min.y - 2f - (float)rng.NextDouble() * 10f, b.center.z + ((float)rng.NextDouble() - .5f) * b.size.z * 1.3f);
            for (int k = 0; k < 4; k++)
            {
                float s = 4f + (float)rng.NextDouble() * 3f;
                Fairy.Prim(PrimitiveType.Sphere, h, c + new Vector3((k - 1.5f) * 3f, (k % 2) * 1.2f, 0), new Vector3(s * 1.3f, s * .8f, s), white);
            }
        }
    }

    void Gimmicks(Transform h, Bounds b, System.Random rng)
    {
        float top = b.max.y;
        Spawn(h, b, rng, 2.6f, p => MakeBumper(h, p), 2);
        Spawn(h, b, rng, 2.6f, p => MakeSpring(h, p), 1);
        Spawn(h, b, rng, 3.2f, p => MakeBoost(h, p, rng.Next(4) * 90f), 1);
    }

    void Spawn(Transform h, Bounds b, System.Random rng, float radius, System.Action<Vector3> make, int count)
    {
        int placed = 0;
        for (int tries = 0; tries < 40 && placed < count; tries++)
        {
            float x = Mathf.Lerp(b.min.x + radius + .5f, b.max.x - radius - .5f, (float)rng.NextDouble());
            float z = Mathf.Lerp(b.min.z + radius + .5f, b.max.z - radius - .5f, (float)rng.NextDouble());
            if (Mathf.Abs(x - b.center.x) < b.extents.x * .3f && Mathf.Abs(z - b.center.z) < b.extents.z * .3f) continue;
            var p = new Vector3(x, b.max.y, z);
            if (Physics.CheckSphere(p + Vector3.up * (radius + .4f), radius, ~0, QueryTriggerInteraction.Ignore)) continue;
            make(p);
            placed++;
        }
    }

    void MakeBumper(Transform h, Vector3 p)
    {
        var stem = Fairy.Mat(new Color(1f, .93f, .86f), 0f, .2f);
        var cap = Fairy.Mat(Pink, .45f, .7f);
        var root = new GameObject("Bumper").transform;
        root.SetParent(h, true); root.position = p; root.localScale = Vector3.one;
        Fairy.Prim(PrimitiveType.Cylinder, root, p + Vector3.up * .6f, new Vector3(1.1f, .6f, 1.1f), stem);
        var capGo = Fairy.Prim(PrimitiveType.Sphere, root, p + Vector3.up * 1.5f, new Vector3(2.8f, 1.9f, 2.8f), cap, true);
        var col = capGo.GetComponent<SphereCollider>();
        col.material = new PhysicsMaterial("Bumper") { bounciness = 1f, bounceCombine = PhysicsMaterialCombine.Maximum };
        capGo.AddComponent<Bumper>();
        for (int i = 0; i < 4; i++)
        {
            float a = i * 1.57f + .5f;
            Fairy.Prim(PrimitiveType.Sphere, capGo.transform, p + new Vector3(Mathf.Cos(a) * .85f, 2.1f, Mathf.Sin(a) * .85f), new Vector3(.4f, .25f, .4f), stem);
        }
    }

    void MakeSpring(Transform h, Vector3 p)
    {
        var root = new GameObject("SpringMushroom").transform;
        root.SetParent(h, true); root.position = p; root.localScale = Vector3.one;
        Fairy.Prim(PrimitiveType.Cylinder, root, p + Vector3.up * .3f, new Vector3(1.4f, .3f, 1.4f), Fairy.Mat(new Color(1f, .93f, .86f), 0f, .2f));
        var cap = Fairy.Prim(PrimitiveType.Sphere, root, p + Vector3.up * .45f, new Vector3(3.4f, 1.1f, 3.4f), Fairy.Mat(Coral, .3f, .6f));
        for (int i = 0; i < 5; i++)
        {
            float a = i * 1.26f;
            Fairy.Prim(PrimitiveType.Sphere, cap.transform, p + new Vector3(Mathf.Cos(a) * .9f, .95f, Mathf.Sin(a) * .9f), new Vector3(.5f, .15f, .5f), Fairy.Mat(Color.white, .2f));
        }
        var trig = root.gameObject.AddComponent<BoxCollider>();
        trig.isTrigger = true;
        trig.center = root.InverseTransformPoint(p + Vector3.up * .9f);
        trig.size = new Vector3(3f, 1.3f, 3f);
        root.gameObject.AddComponent<SpringPad>().visual = cap.transform;
    }

    void MakeBoost(Transform h, Vector3 p, float yaw)
    {
        var root = new GameObject("BoostPad").transform;
        root.SetParent(h, true); root.position = p; root.rotation = Quaternion.Euler(0, yaw, 0); root.localScale = Vector3.one;
        var glow = Fairy.Mat(Cyan, 1.1f, .6f);
        Fairy.Prim(PrimitiveType.Cube, root, p + Vector3.up * .06f, new Vector3(3f, .12f, 4f), glow);
        for (int i = 0; i < 3; i++)
            foreach (int s in new[] { -1, 1 })
            {
                var chev = Fairy.Prim(PrimitiveType.Cube, root, p + root.rotation * new Vector3(s * .55f, .16f, -1.1f + i * 1.1f), new Vector3(1.4f, .1f, .28f), Fairy.Mat(Color.white, .8f));
                chev.transform.rotation = root.rotation * Quaternion.Euler(0, s * 40f, 0);
            }
        var trig = root.gameObject.AddComponent<BoxCollider>();
        trig.isTrigger = true;
        trig.center = Vector3.up * .6f / 1f;
        trig.size = new Vector3(3f, 1.2f, 4f);
        root.gameObject.AddComponent<BoostPad>();
    }

    Renderer FindSlab()
    {
        Renderer best = null; float area = 0f;
        foreach (var r in GetComponentsInChildren<Renderer>())
        {
            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null || mf.sharedMesh.name != "Cube") continue;
            float a = r.bounds.size.x * r.bounds.size.z;
            if (a > area) { area = a; best = r; }
        }
        return best;
    }
}

public class Bumper : MonoBehaviour
{
    float t;
    Vector3 baseScale;

    void Awake() => baseScale = transform.localScale;

    void OnCollisionEnter(Collision c)
    {
        if (!c.gameObject.CompareTag("Player") || c.rigidbody == null) return;
        Vector3 d = c.transform.position - transform.position; d.y = 0;
        if (d.sqrMagnitude < .01f) d = Vector3.forward;
        d.Normalize();
        var v = c.rigidbody.linearVelocity;
        c.rigidbody.linearVelocity = new Vector3(d.x * 12f, Mathf.Max(v.y, 3.5f), d.z * 12f);
        t = .35f;
        Juice.Burst(c.GetContact(0).point, new Color(1f, .5f, .8f), 20, 5f);
        if (FollowCamera.Instance) FollowCamera.Instance.Shake(.2f, .12f);
        GameSettings.Vibrate();
    }

    void Update()
    {
        if (t <= 0f) return;
        t -= Time.deltaTime;
        float k = Mathf.Max(0f, t) / .35f;
        transform.localScale = baseScale * (1f + .3f * Mathf.Sin(k * Mathf.PI));
    }
}

public class SpringPad : MonoBehaviour
{
    public Transform visual;
    float t;
    Vector3 baseScale;

    void Start() { if (visual) baseScale = visual.localScale; }

    void OnTriggerEnter(Collider o)
    {
        if (!o.CompareTag("Player") || o.attachedRigidbody == null) return;
        var v = o.attachedRigidbody.linearVelocity;
        v.y = 12.5f;
        o.attachedRigidbody.linearVelocity = v;
        t = .4f;
        Juice.Burst(transform.position + Vector3.up, new Color(1f, .85f, .3f), 24, 5f);
        GameSettings.Vibrate();
    }

    void Update()
    {
        if (t <= 0f || !visual) return;
        t -= Time.deltaTime;
        float k = Mathf.Max(0f, t) / .4f;
        visual.localScale = new Vector3(baseScale.x, baseScale.y * (1f + .8f * Mathf.Sin(k * Mathf.PI)), baseScale.z);
    }
}

public class BoostPad : MonoBehaviour
{
    void OnTriggerStay(Collider o)
    {
        var rb = o.attachedRigidbody;
        if (!o.CompareTag("Player") || rb == null) return;
        var v = rb.linearVelocity;
        if (new Vector3(v.x, 0, v.z).magnitude < 16f)
            rb.AddForce(transform.forward * 45f, ForceMode.Acceleration);
    }
}
