using UnityEngine;

namespace AngryBall
{
    // Runs once at startup, before any scene object: frame pacing and screen behaviour for phones.
    public static class MobileBoot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            // Let the target frame rate drive pacing instead of vsync so mid-range phones hold a steady 60 fps.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Input.multiTouchEnabled = true;
        }
    }
}
