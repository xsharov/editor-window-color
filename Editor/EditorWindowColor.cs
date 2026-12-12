#if UNITY_EDITOR_WIN
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEditor;
using UnityEngine;

namespace XSharov.EditorWindowColor
{
    [InitializeOnLoad]
    internal static class EditorWindowColor
    {
        private const int RefreshIntervalMilliseconds = 500;
        private const uint DefaultDwmColor = 0xFFFFFFFFu;

        private static readonly Color32 DarkTextColor = new Color32(31, 41, 55, 255);
        private static readonly Color32 LightTextColor = new Color32(255, 255, 255, 255);
        private static readonly uint ProcessId = (uint)Process.GetCurrentProcess().Id;
        private static readonly string ProjectRoot = Path.GetDirectoryName(Application.dataPath);
        private static readonly string ProjectName = Path.GetFileName(ProjectRoot);
        private static readonly Color ProjectColor = GenerateColor(ProjectName);
        private static readonly uint CaptionColor = ToColorRef((Color32)ProjectColor);
        private static readonly uint CaptionTextColor = ToColorRef(ProjectColor.grayscale > 0.6f ? DarkTextColor : LightTextColor);
        private static readonly EnumWindowsCallback ApplyColorCallback = ApplyColor;
        private static readonly EnumWindowsCallback ResetColorCallback = ResetColor;
        private static readonly object Sync = new object();

        private static Timer _refreshTimer;
        private static bool _stopped;

        static EditorWindowColor()
        {
            EditorApplication.quitting -= Stop;
            EditorApplication.quitting += Stop;
            AssemblyReloadEvents.beforeAssemblyReload -= Stop;
            AssemblyReloadEvents.beforeAssemblyReload += Stop;
            ApplyToAllWindows();
            _refreshTimer = new Timer(Refresh, null, RefreshIntervalMilliseconds, RefreshIntervalMilliseconds);
        }

        private static void Refresh(object state)
        {
            lock (Sync)
            {
                if (_stopped)
                {
                    return;
                }

                ApplyToAllWindows();
            }
        }

        private static void Stop()
        {
            _refreshTimer?.Dispose();

            lock (Sync)
            {
                if (_stopped)
                {
                    return;
                }

                _stopped = true;
                EnumWindows(ResetColorCallback, IntPtr.Zero);
            }
        }

        private static void ApplyToAllWindows()
        {
            EnumWindows(ApplyColorCallback, IntPtr.Zero);
        }

        private static bool ApplyColor(IntPtr window, IntPtr parameter)
        {
            if (!BelongsToCurrentProcess(window))
            {
                return true;
            }

            var captionColor = CaptionColor;
            var textColor = CaptionTextColor;
            DwmSetWindowAttribute(window, DwmWindowAttribute.BorderColor, ref captionColor, sizeof(uint));
            DwmSetWindowAttribute(window, DwmWindowAttribute.CaptionColor, ref captionColor, sizeof(uint));
            DwmSetWindowAttribute(window, DwmWindowAttribute.TextColor, ref textColor, sizeof(uint));
            return true;
        }

        private static bool ResetColor(IntPtr window, IntPtr parameter)
        {
            if (!BelongsToCurrentProcess(window))
            {
                return true;
            }

            var defaultColor = DefaultDwmColor;
            DwmSetWindowAttribute(window, DwmWindowAttribute.BorderColor, ref defaultColor, sizeof(uint));
            DwmSetWindowAttribute(window, DwmWindowAttribute.CaptionColor, ref defaultColor, sizeof(uint));
            DwmSetWindowAttribute(window, DwmWindowAttribute.TextColor, ref defaultColor, sizeof(uint));
            return true;
        }

        private static bool BelongsToCurrentProcess(IntPtr window)
        {
            GetWindowThreadProcessId(window, out var processId);
            return processId == ProcessId;
        }

        private static Color GenerateColor(string seed)
        {
            const uint fnvOffsetBasis = 2166136261u;
            const uint fnvPrime = 16777619u;
            var hash = fnvOffsetBasis;

            foreach (var character in seed.ToLowerInvariant())
            {
                hash = unchecked((hash ^ character) * fnvPrime);
            }

            return Color.HSVToRGB(hash % 360u / 360f, 0.72f, 0.92f);
        }

        private static uint ToColorRef(Color32 color)
        {
            return (uint)(color.r | color.g << 8 | color.b << 16);
        }

        private delegate bool EnumWindowsCallback(IntPtr window, IntPtr parameter);

        private enum DwmWindowAttribute
        {
            BorderColor = 34,
            CaptionColor = 35,
            TextColor = 36
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumWindows(EnumWindowsCallback callback, IntPtr parameter);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, DwmWindowAttribute attribute, ref uint attributeValue, int attributeSize);
    }
}
#endif
