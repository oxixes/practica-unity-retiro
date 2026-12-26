using System.Runtime.InteropServices;

namespace Retiro
{
    /// <summary>Calls into the web page (Assets/Plugins/WebGL/RetiroWeb.jslib); does nothing in the editor.</summary>
    public static class WebBridge
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void RetiroSetPointerCursor(int on);
        [DllImport("__Internal")] static extern int RetiroPrefersReducedMotion();

        public static void SetPointerCursor(bool on) => RetiroSetPointerCursor(on ? 1 : 0);
        public static bool PrefersReducedMotion() => RetiroPrefersReducedMotion() != 0;
#else
        public static void SetPointerCursor(bool on) { }
        public static bool PrefersReducedMotion() => false;
#endif
    }
}
