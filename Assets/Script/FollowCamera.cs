using UnityEngine;

// Replaces the old Cinemachine FreeLook rig: a smooth third-person follow camera with screen shake.
public class FollowCamera : MonoBehaviour
{
    public static FollowCamera Instance;

    public Transform target;
    public Vector3 offset = new Vector3(0f, 13.9f, -13f);
    public float followSharpness = 4f;

    float shakeTime;
    float shakeDuration;
    float shakeMagnitude;
    Vector3 basePosition;
    bool hasBase;
    float menuBlend;

    void Awake()
    {
        Instance = this;
    }

    public void Shake(float magnitude, float duration = 0.35f)
    {
        if (!GameSettings.ScreenShake) return;
        shakeMagnitude = Mathf.Max(shakeMagnitude * (shakeTime > 0 ? 1 : 0), magnitude);
        shakeDuration = duration;
        shakeTime = duration;
    }

    void LateUpdate()
    {
        if (target == null) return;
        bool menu = UIKit.MenuVisible();
        menuBlend = Mathf.MoveTowards(menuBlend, menu ? 1f : 0f, Time.unscaledDeltaTime * 1.5f);
        Vector3 orbit = Quaternion.Euler(0f, Time.unscaledTime * 12f, 0f) * new Vector3(0f, 6f, -11f);
        Vector3 desired = target.position + Vector3.Lerp(offset, orbit, menuBlend);
        float k = 1f - Mathf.Exp(-followSharpness * Time.unscaledDeltaTime);
        if (!hasBase) { basePosition = desired; hasBase = true; }
        basePosition = Vector3.Lerp(basePosition, desired, Time.timeScale > 0 || menuBlend > 0f ? k : 1f);

        Vector3 pos = basePosition;
        if (shakeTime > 0f)
        {
            shakeTime -= Time.unscaledDeltaTime;
            float fade = Mathf.Clamp01(shakeTime / shakeDuration);
            pos += Random.insideUnitSphere * (shakeMagnitude * fade * fade);
        }
        transform.position = pos;
        transform.rotation = Quaternion.LookRotation(target.position - basePosition, Vector3.up);
    }
}