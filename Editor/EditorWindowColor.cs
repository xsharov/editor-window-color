using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace XSharov.EditorWindowColor
{
    [InitializeOnLoad]
    internal static class EditorWindowColor
    {
        private static readonly HashSet<IntPtr> ColoredWindows = new();
        private static readonly NativeWindows.WindowEventCallback WindowEvent = OnWindowEvent;
        private static readonly CaptionColors Colors;
        private static IntPtr _hook;

        static EditorWindowColor()
        {
            if (Application.isBatchMode || Environment.OSVersion.Version.Build < 22000)
                return;

            var projectName = Path.GetFileName(Path.GetDirectoryName(Application.dataPath));
            Colors = CaptionColors.ForProject(projectName);
            _hook = NativeWindows.WatchWindows(WindowEvent);
            if (_hook == IntPtr.Zero)
            {
                Debug.LogWarning("Editor Window Color could not subscribe to window events.");
                return;
            }

            EditorApplication.quitting += Stop;
            AssemblyReloadEvents.beforeAssemblyReload += Stop;
            if (!NativeWindows.EnumWindows(ApplyToExistingWindow, IntPtr.Zero))
                Debug.LogWarning("Editor Window Color could not enumerate existing windows.");
        }

        private static bool ApplyToExistingWindow(IntPtr window, IntPtr parameter)
        {
            Apply(window);
            return true;
        }

        private static void OnWindowEvent(IntPtr hook, uint eventType, IntPtr window, int objectId,
            int childId, uint threadId, uint time)
        {
            if (hook != _hook || window == IntPtr.Zero || objectId != 0 || childId != 0)
                return;

            if (eventType == NativeWindows.WindowDestroyed)
                ColoredWindows.Remove(window);
            else
                Apply(window);
        }

        private static void Apply(IntPtr window)
        {
            if (NativeWindows.IsEditorCaption(window) && NativeWindows.TryApply(window, Colors))
                ColoredWindows.Add(window);
        }

        private static void Stop()
        {
            EditorApplication.quitting -= Stop;
            AssemblyReloadEvents.beforeAssemblyReload -= Stop;
            if (!NativeWindows.UnhookWinEvent(_hook))
                Debug.LogWarning("Editor Window Color could not unsubscribe from window events.");

            _hook = IntPtr.Zero;

            foreach (var window in ColoredWindows)
            {
                if (NativeWindows.BelongsToEditor(window))
                    NativeWindows.RestoreDefaults(window);
            }

            ColoredWindows.Clear();
        }
    }
}
