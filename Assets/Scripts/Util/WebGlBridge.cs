using System.Runtime.InteropServices;
using UnityEngine;

namespace GateRush.Util
{
    /// <summary>Tells the screenshot harness that the game has painted its first frame.</summary>
    public static class WebGlBridge
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void GateRushReady(string screen);
#endif

        public static void Ready(string screen)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            try { GateRushReady(screen); }
            catch (System.Exception) { }
#else
            Debug.Log("[GateRush] ready: " + screen);
#endif
        }
    }
}
