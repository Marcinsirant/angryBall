using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum StickAxis { Both, Horizontal, Vertical }

// Touch stick that tilts the platform. Original code, drawn at runtime: a rounded track and a round thumb.
public class TouchStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public StickAxis axisOptions = StickAxis.Both;
    Vector2 input;
    RectTransform handle;
    Image track, thumb;

    public float Horizontal => axisOptions == StickAxis.Vertical ? 0f : input.x;
    public float Vertical => axisOptions == StickAxis.Horizontal ? 0f : input.y;
    public Vector2 Direction => new Vector2(Horizontal, Vertical);

    void Awake()
    {
        track = GetComponent<Image>();
        if (!track) track = gameObject.AddComponent<Image>();
        track.sprite = UIKit.Round(); track.type = Image.Type.Sliced;
        track.color = new Color(1f, 1f, 1f, .16f);
        var go = new GameObject("Thumb", typeof(RectTransform), typeof(Image));
        handle = (RectTransform)go.transform;
        handle.SetParent(transform, false);
        handle.anchorMin = handle.anchorMax = handle.pivot = new Vector2(.5f, .5f);
        float d = Mathf.Min(((RectTransform)transform).rect.width, ((RectTransform)transform).rect.height) * .82f;
        handle.sizeDelta = new Vector2(d, d);
        thumb = go.GetComponent<Image>();
        thumb.sprite = UIKit.Circle(); thumb.color = new Color(1f, 1f, 1f, .55f); thumb.raycastTarget = false;
    }

    void OnDisable() { input = Vector2.zero; if (handle) handle.anchoredPosition = Vector2.zero; }

    public void OnPointerDown(PointerEventData e) => OnDrag(e);

    public void OnDrag(PointerEventData e)
    {
        var rt = (RectTransform)transform;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var p)) return;
        var half = (rt.rect.size - handle.sizeDelta) * .5f;
        var n = new Vector2(half.x > 1f ? p.x / half.x : 0f, half.y > 1f ? p.y / half.y : 0f);
        if (axisOptions == StickAxis.Horizontal) n.y = 0f;
        if (axisOptions == StickAxis.Vertical) n.x = 0f;
        if (n.sqrMagnitude > 1f) n.Normalize();
        n.x = Mathf.Clamp(n.x, -1f, 1f); n.y = Mathf.Clamp(n.y, -1f, 1f);
        input = n;
        handle.anchoredPosition = new Vector2(n.x * half.x, n.y * half.y);
    }

    public void OnPointerUp(PointerEventData e) => OnDisable();
}
