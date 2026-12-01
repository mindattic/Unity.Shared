using Unity.Shared.Core;
using UnityEngine;

namespace Unity.Shared
{
    /// <summary>
    /// Applies the <see cref="SessionSwitches"/> a launcher set before anything else runs, in a player build, in
    /// Play mode and (in the Editor) on every script reload: <c>-muted</c> or <c>MINDATTIC_CLI_MUTED=1</c> turns
    /// on <see cref="SessionSwitches.Muted"/> (in memory only; settings.json is never written). Headless mode's
    /// own mute is <see cref="HeadlessBootstrap"/>'s.
    /// </summary>
    public static class SessionSwitchesBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void OnLoad() => Initialize();

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        static void OnEditorLoad() => Initialize();
#endif

        /// <summary>Turns the session mute on when the environment or command line asks for it. Safe to call more than once.</summary>
        public static void Initialize() => SessionSwitches.ApplyMuteRequest();
    }
}
