using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[assembly: InternalsVisibleTo("XSharov.EditorWindowColor.Editor.Tests")]

namespace XSharov.EditorWindowColor
{
    internal readonly struct CaptionColors
    {
        internal readonly Color32 Background;
        internal readonly Color32 Foreground;
        internal uint Caption => ToColorRef(Background);
        internal uint Text => ToColorRef(Foreground);

        private CaptionColors(Color32 background, Color32 foreground)
        {
            Background = background;
            Foreground = foreground;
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
            color.a = 255;
            var luminance = 0.2126 * Linear(color.r) + 0.7152 * Linear(color.g) + 0.0722 * Linear(color.b);
            var blackContrast = (luminance + 0.05) / 0.05;
            var whiteContrast = 1.05 / (luminance + 0.05);
            return new CaptionColors(color, blackContrast >= whiteContrast ? Color.black : Color.white);
        }

        private static uint ToColorRef(Color32 color)
        {
            return (uint)(color.r | color.g << 8 | color.b << 16);
        }

        private static double Linear(byte channel)
        {
            var value = channel / 255.0;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
    }
}
