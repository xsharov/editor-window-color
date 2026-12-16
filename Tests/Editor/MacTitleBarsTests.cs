#if UNITY_EDITOR_OSX
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;
using static XSharov.EditorWindowColor.MacTitleBars;

namespace XSharov.EditorWindowColor.Tests
{
    public class MacTitleBarsTests
    {
        private const string CoreGraphics = "/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics";

        [TestCase(18, 52, 86, "NSAppearanceNameDarkAqua")]
        [TestCase(235, 190, 117, "NSAppearanceNameAqua")]
        public void MainWindowUsesProjectColorsAndRestoresOriginalStyle(int red, int green, int blue, string name)
        {
            if (Application.isBatchMode)
                Assert.Ignore("Requires a visible Unity Editor window.");

            var app = Get(Class("NSApplication"), Selector("sharedApplication"));
            var titleBar = FindTitleBar(Get(app, Selector("mainWindow")));
            Assert.That(titleBar, Is.Not.EqualTo(IntPtr.Zero), "Run with a standard, windowed Editor title bar.");
            var layer = Get(titleBar, Selector("layer"));
            Assert.That(layer, Is.Not.EqualTo(IntPtr.Zero));
            var originalColor = Get(layer, Selector("backgroundColor"));
            var originalAppearance = Get(titleBar, Selector("appearance"));
            var colors = CaptionColors.FromColor(new Color32((byte)red, (byte)green, (byte)blue, 255));

            using (var bars = new MacTitleBars(colors))
            {
                bars.ApplyToVisibleWindows();
                bars.ApplyToVisibleWindows();

                var appearance = Get(titleBar, Selector("appearance"));
                var utf8Name = Get(Get(appearance, Selector("name")), Selector("UTF8String"));
                Assert.That(Marshal.PtrToStringAnsi(utf8Name), Is.EqualTo(name));
                var color = Get(Get(titleBar, Selector("layer")), Selector("backgroundColor"));
                Assert.That(color, Is.Not.EqualTo(IntPtr.Zero));
                Assert.That(CGColorGetNumberOfComponents(color).ToUInt64(), Is.EqualTo(4));
                var components = new double[4];
                Marshal.Copy(CGColorGetComponents(color), components, 0, components.Length);
                var expected = new[] { red / 255.0, green / 255.0, blue / 255.0, 1 };
                Assert.That(components, Is.EqualTo(expected).Within(0.00001));
            }

            Assert.That(Get(titleBar, Selector("appearance")), Is.EqualTo(originalAppearance));
            Assert.That(Get(Get(titleBar, Selector("layer")), Selector("backgroundColor")), Is.EqualTo(originalColor));
        }

        [DllImport(CoreGraphics)]
        private static extern UIntPtr CGColorGetNumberOfComponents(IntPtr color);

        [DllImport(CoreGraphics)]
        private static extern IntPtr CGColorGetComponents(IntPtr color);
    }
}
#endif
