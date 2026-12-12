#if UNITY_EDITOR_WIN
using System;
using System.Runtime.InteropServices;

namespace XSharov.EditorWindowColor
{
    internal static class NativeWindows
    {
        internal const uint WindowDestroyed = 0x8001;
        private const uint WindowShown = 0x8002;
        private const uint OutOfContext = 0;
        private const int WindowStyle = -16;
        private const uint Child = 0x40000000;
        private const uint Caption = 0x00C00000;
        private const uint DefaultColor = 0xFFFFFFFF;
        private static readonly uint ProcessId = GetCurrentProcessId();

        private enum Attribute
        {
            BorderColor = 34,
            CaptionColor = 35,
            TextColor = 36
        }

        internal static IntPtr WatchWindows(WindowEventCallback callback)
        {
            return SetWinEventHook(WindowDestroyed, WindowShown, IntPtr.Zero, callback, ProcessId, 0, OutOfContext);
        }

        internal static bool BelongsToEditor(IntPtr window)
        {
            return GetWindowThreadProcessId(window, out var processId) != 0 && processId == ProcessId;
        }

        internal static bool IsEditorCaption(IntPtr window)
        {
            if (!BelongsToEditor(window) || !IsWindowVisible(window))
                return false;

            var style = GetWindowLongW(window, WindowStyle);
            return (style & (Caption | Child)) == Caption;
        }

        internal static bool TryApply(IntPtr window, CaptionColors colors)
        {
            if (!SetColor(window, Attribute.CaptionColor, colors.Caption))
                return false;

            if (SetColor(window, Attribute.TextColor, colors.Text) &&
                SetColor(window, Attribute.BorderColor, colors.Caption))
                return true;

            RestoreDefaults(window);
            return false;
        }

        internal static void RestoreDefaults(IntPtr window)
        {
            SetColor(window, Attribute.CaptionColor, DefaultColor);
            SetColor(window, Attribute.TextColor, DefaultColor);
            SetColor(window, Attribute.BorderColor, DefaultColor);
        }

        private static bool SetColor(IntPtr window, Attribute attribute, uint value)
        {
            return DwmSetWindowAttribute(window, attribute, ref value, sizeof(uint)) >= 0;
        }

        internal delegate bool EnumWindowsCallback(IntPtr window, IntPtr parameter);

        internal delegate void WindowEventCallback(IntPtr hook, uint eventType, IntPtr window,
            int objectId, int childId, uint threadId, uint time);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentProcessId();

        [DllImport("user32.dll")]
        private static extern IntPtr SetWinEventHook(uint firstEvent, uint lastEvent, IntPtr module,
            WindowEventCallback callback, uint processId, uint threadId, uint flags);

        [DllImport("user32.dll")]
        internal static extern bool UnhookWinEvent(IntPtr hook);

        [DllImport("user32.dll")]
        internal static extern bool EnumWindows(EnumWindowsCallback callback, IntPtr parameter);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr window);

        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern uint GetWindowLongW(IntPtr window, int index);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, Attribute attribute, ref uint value, int size);
    }
}
#endif
