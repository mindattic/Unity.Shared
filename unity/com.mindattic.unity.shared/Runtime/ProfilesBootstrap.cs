using Unity.Shared.Core;
using UnityEngine;

namespace Unity.Shared
{
    /// <summary>
    /// Points <see cref="Profiles"/> at <c>Application.persistentDataPath/Profiles</c> before anything else runs,
    /// in a player build, in Play mode and (in the Editor) on every script reload, so a game can read
    /// <c>Profiles.Current.Settings.Common.DisplayName</c> from any Awake. A store a test or tool set first is
    /// left alone, and the <c>MINDATTIC_PROFILES_ROOT</c> / <c>-profiles-root</c> override still wins. The
    /// <c>-muted</c> session mute is <see cref="SessionSwitchesBootstrap"/>'s.
    /// </summary>
    public static class ProfilesBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void OnLoad() => Initialize();

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        static void OnEditorLoad() => Initialize();
#endif

        /// <summary>Sets the data path unless a store is already configured. Safe to call more than once.</summary>
        public static void Initialize()
        {
            if (!Profiles.IsConfigured) Profiles.UseDataPath(Application.persistentDataPath);
        }
    }
}
