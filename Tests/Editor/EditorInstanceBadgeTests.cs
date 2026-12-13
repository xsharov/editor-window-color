using NUnit.Framework;
using UnityEditor.Toolbars;
using UnityEngine;
using UnityEngine.UIElements;

namespace XSharov.EditorWindowColor.Tests
{
    public class EditorInstanceBadgeTests
    {
#if UNITY_6000_7_OR_NEWER
        [Test]
        public void CustomToolbarBadgeIsStyledBeforeAttachment()
        {
            Assert.That(EditorInstanceBadge.CreateToolbarElement(), Is.TypeOf<MainToolbarCustomElement>());

            var badge = EditorInstanceBadge.CreateBadge();
            Assert.That(badge.text, Is.EqualTo(EditorProject.Name));
            Assert.That(badge.tooltip, Is.EqualTo(EditorProject.Root));
            Assert.That(badge.disablePlayModeTint, Is.True);
            Assert.That(ColorRef(badge.style.backgroundColor.value), Is.EqualTo(EditorProject.Colors.Caption));
            Assert.That(ColorRef(badge.style.color.value), Is.EqualTo(EditorProject.Colors.Text));
        }
#else
        [Test]
        public void ToolbarLabelUsesProjectFolderAndPath()
        {
            var element = EditorInstanceBadge.CreateToolbarElement();
            Assert.That(element, Is.TypeOf<MainToolbarLabel>());
            Assert.That(element.content.text, Is.EqualTo(EditorProject.Name));
            Assert.That(element.content.tooltip, Is.EqualTo(EditorProject.Root));
        }
#endif

        [Test]
        public void LongUnicodeNameStaysLiteralOnOneLineAndTooltipIncludesFullPath()
        {
            const string name = "Северное сияние — 星の庭 — экспериментальная сборка №42";
            const string root = "/Work/Examples/" + name;
            var badge = new TextElement { text = name };
            EditorInstanceBadge.StyleBadge(badge, root, CaptionColors.ForProject(name));

            Assert.That(badge.text, Is.EqualTo(name));
            Assert.That(badge.enableRichText, Is.False);
            Assert.That(badge.tooltip, Does.Contain(root));
            Assert.That(badge.style.textOverflow.value, Is.EqualTo(TextOverflow.Ellipsis));
            Assert.That(badge.style.whiteSpace.value, Is.EqualTo(WhiteSpace.NoWrap));
        }

        [TestCase(18, 52, 86)]
        [TestCase(235, 190, 117)]
        public void BadgeUsesExactCaptionAndTextColors(int red, int green, int blue)
        {
            var colors = CaptionColors.FromColor(new Color32((byte)red, (byte)green, (byte)blue, 255));
            var badge = new TextElement { text = "Example" };
            EditorInstanceBadge.StyleBadge(badge, "/Work/Example", colors);

            Assert.That(ColorRef(badge.style.backgroundColor.value), Is.EqualTo(colors.Caption));
            Assert.That(ColorRef(badge.style.color.value), Is.EqualTo(colors.Text));
        }

        [Test]
        public void PlayModeTintIsDisabledOnlyForTheBadge()
        {
            var toolbar = new VisualElement();
            var badge = new TextElement { text = "Example" };
            toolbar.Add(badge);

            EditorInstanceBadge.StyleBadge(badge, "/Work/Example", CaptionColors.ForProject("Example"));

            Assert.That(badge.disablePlayModeTint, Is.True);
            Assert.That(toolbar.disablePlayModeTint, Is.False);
        }

        private static uint ColorRef(Color32 color)
        {
            return (uint)(color.r | color.g << 8 | color.b << 16);
        }
    }
}
