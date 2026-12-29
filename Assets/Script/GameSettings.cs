using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Player preferences (PlayerPrefs) and progression (best level / stars) stored locally.
public static class GameSettings
{
    public static float MusicVolume { get; private set; } = 0.7f;
    public static float SfxVolume { get; private set; } = 1f;
    public static bool Haptics { get; private set; } = true;
    public static bool ScreenShake { get; private set; } = true;
    public static bool LargeText { get; private set; }

    public static readonly int[] StarThresholds = { 5, 15, 30 };

    static readonly Dictionary<AudioSource, float> baseVolumes = new Dictionary<AudioSource, float>();
    static bool loaded;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        Load();
        SceneManager.sceneLoaded += (s, m) => ApplyAudio();
    }

    public static void Load()
    {
        if (loaded) return;
        loaded = true;
        MusicVolume = PlayerPrefs.GetFloat("musicVolume", 0.7f);
        SfxVolume = PlayerPrefs.GetFloat("sfxVolume", 1f);
        Haptics = PlayerPrefs.GetInt("haptics", 1) == 1;
        ScreenShake = PlayerPrefs.GetInt("shake", 1) == 1;
        LargeText = PlayerPrefs.GetInt("largeText", 0) == 1;
    }

    public static void SetMusic(float v) { MusicVolume = Mathf.Clamp01(v); PlayerPrefs.SetFloat("musicVolume", MusicVolume); ApplyAudio(); }
    public static void SetSfx(float v) { SfxVolume = Mathf.Clamp01(v); PlayerPrefs.SetFloat("sfxVolume", SfxVolume); ApplyAudio(); }
    public static void SetHaptics(bool v) { Haptics = v; PlayerPrefs.SetInt("haptics", v ? 1 : 0); }
    public static void SetShake(bool v) { ScreenShake = v; PlayerPrefs.SetInt("shake", v ? 1 : 0); }
    public static void SetLargeText(bool v) { LargeText = v; PlayerPrefs.SetInt("largeText", v ? 1 : 0); }

    // Looping sources count as music, everything else as sound effects.
    public static void ApplyAudio()
    {
        foreach (var src in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include))
        {
            if (!baseVolumes.ContainsKey(src)) baseVolumes[src] = src.volume;
            src.volume = baseVolumes[src] * (src.loop ? MusicVolume : SfxVolume);
        }
    }

    public static void Vibrate()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Haptics) return;
        // View haptic feedback needs no VIBRATE permission.
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                {
                    using (var window = activity.Call<AndroidJavaObject>("getWindow"))
                    using (var view = window.Call<AndroidJavaObject>("getDecorView"))
                        view.Call<bool>("performHapticFeedback", 0);
                }));
            }
        }
        catch (System.Exception) { }
#endif
    }

    public static int StarsFor(int level)
    {
        int stars = 0;
        for (int i = 0; i < StarThresholds.Length; i++)
            if (level >= StarThresholds[i]) stars = i + 1;
        return stars;
    }

    public static int BestStars => PlayerPrefs.GetInt("bestStars", 0);
    public static int BestLevel => PlayerPrefs.GetInt("bestLevel", 0);

    // Records a finished run; returns true when it set a new best.
    public static bool RecordRun(int level)
    {
        bool best = level > BestLevel;
        if (best) PlayerPrefs.SetInt("bestLevel", level);
        int stars = StarsFor(level);
        if (stars > BestStars) PlayerPrefs.SetInt("bestStars", stars);
        PlayerPrefs.Save();
        return best;
    }
}