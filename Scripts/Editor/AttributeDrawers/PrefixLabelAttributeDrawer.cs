using UnityEditor;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class PrefixLabelAttributeDrawer : Z3AttributeDrawer<PrefixLabelAttribute>
    {
        protected override bool CanDraw() => SerializedProperty.propertyType != SerializedPropertyType.Generic;

        protected override void Draw()
        {
            VisualElement input = VisualElement.GetBaseField()?.Q(className: BaseField<int>.inputUssClassName);
            if (input == null)
                return;

            input.parent.Insert(input.parent.IndexOf(input), new InputLabelView(Attribute.Text));
        }
    }
}
