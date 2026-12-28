using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace GateRush.Util
{
    /// <summary>Tells the screenshot harness that the game painted a frame, and reads the capture param.</summary>
    public static class WebGlBridge
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void GateRushReady(string screen);

        [DllImport("__Internal")]
        private static extern IntPtr GateRushCaptureParam();
#endif

        public static void Ready(string screen)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            try { GateRushReady(screen); }
            catch (Exception) { }
#else
            Debug.Log("[GateRush] ready: " + screen);
#endif
        }

        public static string CaptureParam()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            try
            {
                IntPtr ptr = GateRushCaptureParam();
                if (ptr == IntPtr.Zero) return null;
                return Marshal.PtrToStringAnsi(ptr);
            }
            catch (Exception)
            {
                return null;
            }
#else
            return null;
#endif
        }
    }
}
