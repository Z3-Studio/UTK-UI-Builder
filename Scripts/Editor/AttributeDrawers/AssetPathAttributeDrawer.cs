using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class AssetPathAttributeDrawer : Z3AttributeDrawer<AssetPathAttribute>
    {
        protected override bool CanDraw() => MemberInfo.IsAssignableFrom(typeof(string));

        protected override void Draw() => VisualElement.ReplaceBaseField(new AssetPathView(SerializedProperty, Attribute.AssetType));
    }
}
