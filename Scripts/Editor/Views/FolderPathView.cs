using UnityEditor;

namespace Z3.UIBuilder.Editor
{
    /// <summary> Button that picks a folder for a string field. Inside the project the path is relative. Ex: Assets/Prefabs </summary>
    public class FolderPathView : InlineButtonView
    {
        public FolderPathView(SerializedProperty property) : base("...", () => SelectFolder(property)) { }

        private static void SelectFolder(SerializedProperty property)
        {
            string folder = EditorUtility.OpenFolderPanel(property.displayName, property.stringValue, string.Empty);
            if (string.IsNullOrEmpty(folder)) // Canceled
                return;

            string relativePath = FileUtil.GetProjectRelativePath(folder);
            property.stringValue = string.IsNullOrEmpty(relativePath) ? folder : relativePath;
            property.serializedObject.ApplyModifiedProperties();
        }
    }
}
