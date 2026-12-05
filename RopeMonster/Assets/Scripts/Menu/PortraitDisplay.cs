using UnityEngine;

namespace RopeMonster.Menu
{
    /// <summary>
    /// Rope Monster is a portrait (9:16) mobile game: the level camera keeps a fixed
    /// width, so a landscape window makes it zoom in. On desktop builds this opens the
    /// game in a portrait window sized to the monitor, ignoring the resolution Windows
    /// remembers from earlier runs.
    /// </summary>
    public static class PortraitDisplay
    {
        public const int AspectWidth = 9;
        public const int AspectHeight = 16;

        /// <summary>Largest window height used, in pixels.</summary>
        public const int MaxWindowHeight = 960;

        /// <summary>Share of the monitor height the window may use (leaves room for the taskbar).</summary>
        public const float MonitorHeightShare = 0.85f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyOnStartup()
        {
#if UNITY_STANDALONE && !UNITY_EDITOR
            Vector2Int size = WindowSize(Screen.currentResolution.height);
            Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
#endif
        }

        /// <summary>Portrait 9:16 window that fits a monitor of the given height.</summary>
        public static Vector2Int WindowSize(int monitorHeight)
        {
            int height = Mathf.Min(MaxWindowHeight, Mathf.RoundToInt(monitorHeight * MonitorHeightShare));
            height -= height % AspectHeight;                  // keep an exact 9:16 ratio
            height = Mathf.Max(height, AspectHeight * 20);    // never smaller than 180x320

            return new Vector2Int(height / AspectHeight * AspectWidth, height);
        }
    }
}
