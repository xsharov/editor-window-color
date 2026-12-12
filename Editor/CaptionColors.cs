using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[assembly: InternalsVisibleTo("XSharov.EditorWindowColor.Editor.Tests")]

namespace XSharov.EditorWindowColor
{
    internal readonly struct CaptionColors
    {
        internal readonly uint Caption;
        internal readonly uint Text;

        private CaptionColors(uint caption, uint text)
        {
            Caption = caption;
            Text = text;
        }

        internal static CaptionColors ForProject(string projectName)
        {
            const uint fnvOffsetBasis = 2166136261;
            const uint fnvPrime = 16777619;
            var hash = fnvOffsetBasis;

            foreach (var character in projectName.ToLowerInvariant())
                hash = unchecked((hash ^ character) * fnvPrime);

            return FromColor(Color.HSVToRGB(hash % 360 / 360f, 0.72f, 0.92f));
        }

        internal static CaptionColors FromColor(Color32 color)
        {
            var caption = (uint)(color.r | color.g << 8 | color.b << 16);
            var luminance = 0.2126 * Linear(color.r) + 0.7152 * Linear(color.g) + 0.0722 * Linear(color.b);
            var blackContrast = (luminance + 0.05) / 0.05;
            var whiteContrast = 1.05 / (luminance + 0.05);
            return new CaptionColors(caption, blackContrast >= whiteContrast ? 0u : 0xFFFFFFu);
        }

        private static double Linear(byte channel)
        {
            var value = channel / 255.0;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
    }
}
