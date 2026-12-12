using System;
using NUnit.Framework;
using UnityEngine;

namespace XSharov.EditorWindowColor.Tests
{
    public class CaptionColorsTests
    {
        [Test]
        public void ProjectColorsAreStableAndIgnoreCase()
        {
            var first = CaptionColors.ForProject("Indigo");
            var repeated = CaptionColors.ForProject("Indigo");
            var upper = CaptionColors.ForProject("INDIGO");

            Assert.That(repeated.Caption, Is.EqualTo(first.Caption));
            Assert.That(repeated.Text, Is.EqualTo(first.Text));
            Assert.That(upper.Caption, Is.EqualTo(first.Caption));
            Assert.That(upper.Text, Is.EqualTo(first.Text));
        }

        [Test]
        public void OrangeProjectRetainsItsCaptionWithReadableText()
        {
            var colors = CaptionColors.ForProject("Example 206");

            Assert.That(colors.Caption & 255, Is.EqualTo(235).Within(1));
            Assert.That((colors.Caption >> 8) & 255, Is.EqualTo(125).Within(1));
            Assert.That(colors.Caption >> 16, Is.EqualTo(66).Within(1));
            Assert.That(colors.Text, Is.Zero);
        }

        [Test]
        public void CaptionUsesWin32ColorRefByteOrderAndDiscardsAlpha()
        {
            var colors = CaptionColors.FromColor(new Color32(0x12, 0x34, 0x56, 0x78));

            Assert.That(colors.Caption, Is.EqualTo(0x00563412u));
        }

        [Test]
        public void EveryProjectHueUsesTheHigherContrastTextColor()
        {
            for (var hue = 0; hue < 360; hue++)
            {
                Color32 color = Color.HSVToRGB(hue / 360f, 0.72f, 0.92f);
                var text = CaptionColors.FromColor(color).Text;
                var luminance = 0.2126 * Linear(color.r) + 0.7152 * Linear(color.g) + 0.0722 * Linear(color.b);
                var blackContrast = (luminance + 0.05) / 0.05;
                var whiteContrast = 1.05 / (luminance + 0.05);

                Assert.That(text, Is.EqualTo(blackContrast >= whiteContrast ? 0u : 0xFFFFFFu), $"Hue {hue}");
                Assert.That(text == 0 ? blackContrast : whiteContrast, Is.GreaterThanOrEqualTo(4.5), $"Hue {hue}");
            }
        }

        private static double Linear(byte channel)
        {
            var value = channel / 255.0;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
    }
}
