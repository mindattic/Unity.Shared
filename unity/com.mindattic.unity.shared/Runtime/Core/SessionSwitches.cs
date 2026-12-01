using System;
using System.Collections.Generic;

namespace Unity.Shared.Core
{
    /// <summary>
    /// The one reader of this process's session switches: the environment variables and command-line switches a
    /// CLI, agent or script sets when it launches a game. It owns the session mute (<see cref="Muted"/>, read from
    /// <see cref="MutedEnvironmentVariable"/> or <see cref="MutedCommandLineSwitch"/>) and the shared tests every
    /// switch uses (<see cref="IsTruthy"/>, <see cref="HasSwitch"/>, <see cref="CommandLineArgs"/>), which
    /// <see cref="Headless.Requested()"/> and the Profiles root override read too. In Unity the package's
    /// <c>SessionSwitchesBootstrap</c> applies the mute before the first scene loads.
    /// </summary>
    public static class SessionSwitches
    {
        /// <summary>An environment variable that, set to <c>1</c> (or <c>true</c>/<c>yes</c>/<c>on</c>), mutes all audio for this session (see <see cref="Muted"/>).</summary>
        public const string MutedEnvironmentVariable = "MINDATTIC_CLI_MUTED";

        /// <summary>A command-line switch that mutes all audio for this session, as <c>-muted</c> (any case; see <see cref="Muted"/>).</summary>
        public const string MutedCommandLineSwitch = "-muted";

        /// <summary>
        /// A session-only audio mute: while true, every profile's <see cref="CommonSettings"/> reports music and
        /// sound effects muted at volume 0, but the stored values are untouched, so nothing reaches settings.json
        /// (saving writes the player's real values). The Unity bootstrap turns it on from
        /// <see cref="MutedEnvironmentVariable"/> or <see cref="MutedCommandLineSwitch"/> before the first scene
        /// loads, and headless mode turns it on too, so a CLI or agent launching a game does not play sound.
        /// </summary>
        public static bool Muted { get; set; }

        /// <summary>Whether this process's environment variable or command line asks for a muted session.</summary>
        public static bool MuteRequested() =>
            MuteRequested(CommandLineArgs(), Environment.GetEnvironmentVariable(MutedEnvironmentVariable));

        /// <summary>
        /// Whether <paramref name="commandLineArgs"/> (holding <see cref="MutedCommandLineSwitch"/>) or
        /// <paramref name="environmentValue"/> (the value of <see cref="MutedEnvironmentVariable"/>, truthy) asks
        /// for a muted session. Null or empty inputs ask for nothing.
        /// </summary>
        public static bool MuteRequested(IEnumerable<string> commandLineArgs, string environmentValue) =>
            IsTruthy(environmentValue) || HasSwitch(commandLineArgs, MutedCommandLineSwitch);

        /// <summary>Turns <see cref="Muted"/> on if <see cref="MuteRequested()"/> asks for it (never turns it off). Returns <see cref="Muted"/>.</summary>
        public static bool ApplyMuteRequest()
        {
            if (MuteRequested()) Muted = true;
            return Muted;
        }

        /// <summary>Whether an environment value turns a switch on: <c>1</c>, <c>true</c>, <c>yes</c> or <c>on</c>, ignoring case and surrounding spaces.</summary>
        public static bool IsTruthy(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            switch (value.Trim().ToLowerInvariant())
            {
                case "1": case "true": case "yes": case "on": return true;
                default: return false;
            }
        }

        /// <summary>Whether <paramref name="commandLineArgs"/> holds any of <paramref name="switches"/>, ignoring case. Null arguments hold nothing.</summary>
        public static bool HasSwitch(IEnumerable<string> commandLineArgs, params string[] switches)
        {
            if (commandLineArgs == null || switches == null) return false;
            foreach (string a in commandLineArgs)
                foreach (string s in switches)
                    if (string.Equals(a, s, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        /// <summary>This process's command line, or none on a platform that does not support reading it.</summary>
        public static string[] CommandLineArgs()
        {
            try
            {
                return Environment.GetCommandLineArgs();
            }
            catch (NotSupportedException)
            {
                return Array.Empty<string>();
            }
        }
    }
}
