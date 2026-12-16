#if UNITY_EDITOR_OSX
using System;
using UnityEditor;
using UnityEngine;

namespace XSharov.EditorWindowColor
{
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    [InitializeOnLoad]
    internal static class MacEditorWindowColor
    {
        private static MacTitleBars _titleBars;
        private static double _nextUpdate;

        static MacEditorWindowColor()
        {
            if (Application.isBatchMode)
                return;

            EditorApplication.update += Update;
            EditorApplication.quitting += Stop;
            AssemblyReloadEvents.beforeAssemblyReload += Stop;
        }

        private static void Update()
        {
            var now = EditorApplication.timeSinceStartup;
            if (now < _nextUpdate)
                return;

            _nextUpdate = now + 0.5;
            try
            {
                _titleBars ??= new MacTitleBars(EditorProject.Colors);
                _titleBars.ApplyToVisibleWindows();
            }
            catch (Exception exception)
            {
                Stop();
                Debug.LogWarning($"Editor Window Color could not style macOS title bars. {exception.Message}");
            }
        }

        private static void Stop()
        {
            EditorApplication.update -= Update;
            EditorApplication.quitting -= Stop;
            AssemblyReloadEvents.beforeAssemblyReload -= Stop;
            _titleBars?.Dispose();
            _titleBars = null;
        }
    }
}
#endif
