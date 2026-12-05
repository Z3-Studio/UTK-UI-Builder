using UnityEditor;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class SuffixLabelAttributeDrawer : Z3AttributeDrawer<SuffixLabelAttribute>
    {
        protected override bool CanDraw() => SerializedProperty.propertyType != SerializedPropertyType.Generic;

        protected override void Draw() => VisualElement.GetBaseField()?.Add(new InputLabelView(Attribute.Text));
    }
}
