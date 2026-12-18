namespace Retiro
{
    /// <summary>Global flags shared by locomotion, interaction and interface.</summary>
    public static class UIState
    {
        /// <summary>A full-screen panel (start, map, help) is open: the visitor does not move.</summary>
        public static bool MenuOpen;
        /// <summary>The visitor is looking at a point of interest (verb "Ver").</summary>
        public static bool Inspecting;
        /// <summary>A fast-travel fade is running.</summary>
        public static bool Travelling;

        public static bool BlocksMovement => MenuOpen || Inspecting || Travelling;

        /// <summary>The project enters Play Mode without domain reload, so static state is reset explicitly.</summary>
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetState() => MenuOpen = Inspecting = Travelling = false;
    }
}
