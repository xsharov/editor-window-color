using System.IO;
using UnityEngine;

namespace XSharov.EditorWindowColor
{
    internal static class EditorProject
    {
        internal static readonly string Root = Path.GetDirectoryName(Application.dataPath);
        internal static readonly string Name = Path.GetFileName(Root);
        internal static readonly CaptionColors Colors = CaptionColors.ForProject(Name);
    }
}
