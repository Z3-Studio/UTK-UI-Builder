using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class FolderPathAttributeDrawer : Z3AttributeDrawer<FolderPathAttribute>
    {
        protected override bool CanDraw() => MemberInfo.IsAssignableFrom(typeof(string));

        protected override void Draw() => VisualElement.GetBaseField()?.Add(new FolderPathView(SerializedProperty));
    }
}
