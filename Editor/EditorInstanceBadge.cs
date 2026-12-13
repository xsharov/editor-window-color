using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Toolbars;
using UnityEngine;
using UnityEngine.UIElements;

namespace XSharov.EditorWindowColor
{
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class EditorInstanceBadge
    {
        private const string ElementId = "Editor Window Color/Project Badge";
        private const int MaxUpdateAttempts = 10;
        private static readonly string ShownKey =
            $"com.xsharov.editor-window-color.shown.{Hash128.Compute(EditorProject.Root)}";
        private static int _attemptsLeft;

        [InitializeOnLoadMethod]
        private static void ScheduleBadgeUpdate()
        {
            if (Application.isBatchMode)
                return;

#if UNITY_6000_7_OR_NEWER
            if (EditorPrefs.GetBool(ShownKey))
                return;
#endif

            _attemptsLeft = MaxUpdateAttempts;
            EditorApplication.update -= UpdateBadge;
            EditorApplication.update += UpdateBadge;
        }

        [MainToolbarElement(ElementId, defaultDockPosition = MainToolbarDockPosition.Right, defaultDockIndex = 100)]
        internal static MainToolbarElement CreateToolbarElement()
        {
#if UNITY_6000_7_OR_NEWER
            return new MainToolbarCustomElement(CreateBadge);
#else
            ScheduleBadgeUpdate();
            return new MainToolbarLabel(new MainToolbarContent(EditorProject.Name, EditorProject.Root));
#endif
        }

#if UNITY_6000_7_OR_NEWER
        internal static Label CreateBadge()
        {
            var label = new Label(EditorProject.Name);
            StyleBadge(label, EditorProject.Root, EditorProject.Colors);
            return label;
        }
#endif

        private static bool TryFindOverlay(out Overlay overlay)
        {
            foreach (var window in Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                if (window.TryGetOverlay(ElementId, out overlay))
                    return true;
            }

            overlay = null;
            return false;
        }

        private static void UpdateBadge()
        {
            if (--_attemptsLeft <= 0)
                EditorApplication.update -= UpdateBadge;

            if (!TryFindOverlay(out var overlay))
                return;

            if (!EditorPrefs.GetBool(ShownKey))
            {
                overlay.displayed = true;
                EditorPrefs.SetBool(ShownKey, true);
            }

#if !UNITY_6000_7_OR_NEWER
            if (overlay.displayed)
            {
                var label = overlay.rootVisualElement.Query<TextElement>()
                    .Where(item => item.text == EditorProject.Name).First();
                if (label == null)
                    return;

                StyleBadge(label, EditorProject.Root, EditorProject.Colors);
            }
#endif

            EditorApplication.update -= UpdateBadge;
        }

        internal static void StyleBadge(TextElement label, string projectRoot, CaptionColors colors)
        {
            label.disablePlayModeTint = true;
            label.enableRichText = false;
            label.tooltip = projectRoot;
            var style = label.style;
            style.minWidth = 108;
            style.maxWidth = 220;
            style.height = 20;
            style.paddingLeft = 14;
            style.paddingRight = 14;
            style.alignSelf = Align.Center;
            style.backgroundColor = new StyleColor(colors.Background);
            style.color = new StyleColor(colors.Foreground);
            style.unityTextAlign = TextAnchor.MiddleCenter;
            style.unityFontStyleAndWeight = FontStyle.Bold;
            style.fontSize = 13;
            style.overflow = Overflow.Hidden;
            style.textOverflow = TextOverflow.Ellipsis;
            style.whiteSpace = WhiteSpace.NoWrap;
            style.borderTopLeftRadius = style.borderTopRightRadius = 5;
            style.borderBottomLeftRadius = style.borderBottomRightRadius = 5;
        }
    }
}
