using Unity.Shared.Core;
using UnityEngine;

namespace Unity.Shared
{
    /// <summary>Unity colour conversions for the engine-free <see cref="RgbColor"/> and the player colour setting.</summary>
    public static class UnityColorExtensions
    {
        /// <summary>The colour as a Unity <see cref="Color"/> (alpha 1).</summary>
        public static Color ToUnityColor(this RgbColor color) => new Color(color.RedFloat, color.GreenFloat, color.BlueFloat, 1f);

        /// <summary>A Unity <see cref="Color"/> as an <see cref="RgbColor"/> (alpha dropped).</summary>
        public static RgbColor ToRgbColor(this Color color) => RgbColor.FromFloats(color.r, color.g, color.b);

        /// <summary>The player's colour as a Unity <see cref="Color"/>: <c>Profiles.Current.Settings.Common.GetUnityColor()</c>.</summary>
        public static Color GetUnityColor(this CommonSettings common) => common.Color.ToUnityColor();

        /// <summary>Sets the player's colour from a Unity <see cref="Color"/> (call <c>SaveSettings()</c> to keep it).</summary>
        public static void SetUnityColor(this CommonSettings common, Color color) => common.Color = color.ToRgbColor();
    }
}
