using UnityEngine;

// Scatters purely visual fairy-tale props (Kenney Nature Kit, CC0) around the edge of a platform when it spawns.
// Props have no colliders, so gameplay is unchanged.
public class PlatformDecor : MonoBehaviour
{
    public GameObject[] props;
    public int count = 18;

    void Start()
    {
        if (props == null || props.Length == 0) return;
        var slab = FindSlab();
        if (slab == null) return;
        var b = slab.bounds;
        var rng = new System.Random(Mathf.RoundToInt(b.center.x * 31f + b.center.z * 17f) ^ 7919);
        var holder = new GameObject("Decor").transform;
        holder.SetParent(transform, true);
        float top = b.max.y;
        for (int i = 0; i < count; i++)
        {
            // Keep the middle lane clear so the route stays readable.
            float x = Mathf.Lerp(b.min.x + .6f, b.max.x - .6f, (float)rng.NextDouble());
            float z = Mathf.Lerp(b.min.z + .6f, b.max.z - .6f, (float)rng.NextDouble());
            if (Mathf.Abs(x - b.center.x) < b.extents.x * .45f && Mathf.Abs(z - b.center.z) < b.extents.z * .45f) continue;
            var go = Instantiate(props[rng.Next(props.Length)], holder);
            go.transform.position = new Vector3(x, top, z);
            go.transform.rotation = Quaternion.Euler(0, rng.Next(360), 0);
            float s = 1.7f + (float)rng.NextDouble() * 1.4f;
            var ls = holder.lossyScale;
            go.transform.localScale = new Vector3(s / Mathf.Max(.0001f, ls.x), s / Mathf.Max(.0001f, ls.y), s / Mathf.Max(.0001f, ls.z));
            foreach (var c in go.GetComponentsInChildren<Collider>()) Destroy(c);
        }
    }

    Renderer FindSlab()
    {
        Renderer best = null;
        foreach (var r in GetComponentsInChildren<Renderer>())
            if (r.name == "Cube" || r.transform == transform) { best = r; break; }
        return best;
    }
}
