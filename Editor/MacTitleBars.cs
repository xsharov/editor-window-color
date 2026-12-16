#if UNITY_EDITOR_OSX
using System;
using System.Runtime.InteropServices;

namespace XSharov.EditorWindowColor
{
    internal sealed class MacTitleBars : IDisposable
    {
        private const string ObjC = "/usr/lib/libobjc.A.dylib";
        private const long Titled = 1 << 0;
        private const long FullScreen = 1 << 14;
        private static readonly IntPtr TitleBarView = Class("NSTitlebarView");
        private static readonly IntPtr SavePanel = Class("NSSavePanel");
        private static readonly IntPtr Null = Get(Class("NSNull"), Selector("null"));
        private static readonly IntPtr NextObject = Selector("nextObject");
        private static readonly IntPtr IsKindOfClass = Selector("isKindOfClass:");
        private static readonly IntPtr Layer = Selector("layer");
        private static readonly IntPtr Superview = Selector("superview");
        private static readonly IntPtr CloseButton = Selector("standardWindowButton:");
        private static readonly IntPtr StyleMask = Selector("styleMask");
        private static readonly IntPtr IsVisible = Selector("isVisible");
        private static readonly IntPtr IsSheet = Selector("isSheet");
        private readonly PropertyOverride _appearance;
        private readonly PropertyOverride _background;

        internal MacTitleBars(CaptionColors colors)
        {
            var rgb = colors.Background;
            var color = CreateColor(Class("NSColor"), Selector("colorWithSRGBRed:green:blue:alpha:"),
                rgb.r / 255.0, rgb.g / 255.0, rgb.b / 255.0, 1);
            var name = CreateString(Class("NSString"), Selector("stringWithUTF8String:"),
                colors.Foreground.r == 0 ? "NSAppearanceNameAqua" : "NSAppearanceNameDarkAqua");
            var appearance = Get(Class("NSAppearance"), Selector("appearanceNamed:"), name);
            var background = Get(color, Selector("CGColor"));
            if (appearance == IntPtr.Zero || background == IntPtr.Zero)
                throw new InvalidOperationException("AppKit could not create the project colors.");

            _appearance = new PropertyOverride("appearance", "setAppearance:", appearance);
            _background = new PropertyOverride("backgroundColor", "setBackgroundColor:", background);
        }

        internal void ApplyToVisibleWindows()
        {
            var app = Get(Class("NSApplication"), Selector("sharedApplication"));
            var windows = Get(Get(app, Selector("windows")), Selector("objectEnumerator"));
            IntPtr window;
            while ((window = Get(windows, NextObject)) != IntPtr.Zero)
            {
                var titleBar = FindTitleBar(window);
                if (titleBar == IntPtr.Zero || Get(titleBar, Layer) == IntPtr.Zero)
                    continue;

                _appearance.Apply(titleBar);
                _background.Apply(Get(titleBar, Layer));
            }
        }

        internal static IntPtr FindTitleBar(IntPtr window)
        {
            if (TitleBarView == IntPtr.Zero || Flag(window, IsVisible) == 0 ||
                (Get(window, StyleMask).ToInt64() & (Titled | FullScreen)) != Titled ||
                Flag(window, IsSheet) != 0 || Flag(window, IsKindOfClass, SavePanel) != 0)
                return IntPtr.Zero;

            var button = Get(window, CloseButton, IntPtr.Zero);
            for (var view = Get(button, Superview); view != IntPtr.Zero; view = Get(view, Superview))
            {
                if (Flag(view, IsKindOfClass, TitleBarView) != 0)
                    return view;
            }

            return IntPtr.Zero;
        }

        public void Dispose()
        {
            _appearance.Restore();
            _background.Restore();
        }

        private sealed class PropertyOverride
        {
            private static readonly IntPtr ObjectForKey = Selector("objectForKey:");
            private static readonly IntPtr SetForKey = Selector("setObject:forKey:");
            private readonly IntPtr _getter;
            private readonly IntPtr _setter;
            private readonly IntPtr _value;
            private IntPtr _originals;

            internal PropertyOverride(string getter, string setter, IntPtr value)
            {
                _getter = Selector(getter);
                _setter = Selector(setter);
                _value = Get(value, Selector("retain"));
                var map = Get(Class("NSMapTable"), Selector("weakToStrongObjectsMapTable"));
                _originals = Get(map, Selector("retain"));
            }

            internal void Apply(IntPtr target)
            {
                if (target == IntPtr.Zero)
                    return;

                var current = Get(target, _getter);
                if (current == _value)
                    return;

                if (Get(_originals, ObjectForKey, target) == IntPtr.Zero)
                    Set(_originals, SetForKey, current == IntPtr.Zero ? Null : current, target);

                Set(target, _setter, _value);
            }

            internal void Restore()
            {
                if (_originals == IntPtr.Zero)
                    return;

                var keys = Get(_originals, Selector("keyEnumerator"));
                IntPtr target;
                while ((target = Get(keys, NextObject)) != IntPtr.Zero)
                {
                    var original = Get(_originals, ObjectForKey, target);
                    Set(target, _setter, original == Null ? IntPtr.Zero : original);
                }

                Release(_originals, Selector("release"));
                Release(_value, Selector("release"));
                _originals = IntPtr.Zero;
            }
        }

        [DllImport(ObjC, EntryPoint = "objc_getClass")]
        internal static extern IntPtr Class(string name);

        [DllImport(ObjC, EntryPoint = "sel_registerName")]
        internal static extern IntPtr Selector(string name);

        [DllImport(ObjC, EntryPoint = "objc_msgSend")]
        internal static extern IntPtr Get(IntPtr target, IntPtr selector);

        [DllImport(ObjC, EntryPoint = "objc_msgSend")]
        private static extern IntPtr Get(IntPtr target, IntPtr selector, IntPtr argument);

        [DllImport(ObjC, EntryPoint = "objc_msgSend")]
        private static extern byte Flag(IntPtr target, IntPtr selector);

        [DllImport(ObjC, EntryPoint = "objc_msgSend")]
        private static extern byte Flag(IntPtr target, IntPtr selector, IntPtr argument);

        [DllImport(ObjC, EntryPoint = "objc_msgSend")]
        private static extern void Set(IntPtr target, IntPtr selector, IntPtr value);

        [DllImport(ObjC, EntryPoint = "objc_msgSend")]
        private static extern void Set(IntPtr target, IntPtr selector, IntPtr value, IntPtr key);

        [DllImport(ObjC, EntryPoint = "objc_msgSend")]
        private static extern void Release(IntPtr target, IntPtr selector);

        [DllImport(ObjC, EntryPoint = "objc_msgSend")]
        private static extern IntPtr CreateString(IntPtr target, IntPtr selector, string value);

        [DllImport(ObjC, EntryPoint = "objc_msgSend")]
        private static extern IntPtr CreateColor(IntPtr target, IntPtr selector,
            double red, double green, double blue, double alpha);
    }
}
#endif
