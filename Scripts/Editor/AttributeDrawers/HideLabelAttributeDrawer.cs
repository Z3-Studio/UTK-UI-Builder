using UnityEditor;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    public class HideLabelAttributeDrawer : Z3AttributeDrawer<HideLabelAttribute>
    {
        protected override void Draw()
        {
            // Classes and lists: always open, without header and indentation
            if (SerializedProperty.propertyType == SerializedPropertyType.Generic)
            {
                Foldout foldout = VisualElement.Q<Foldout>();
                if (foldout == null)
                    return;

                foldout.value = true;
                foldout.Q<Toggle>(className: Foldout.toggleUssClassName).style.display = DisplayStyle.None;
                foldout.contentContainer.style.marginLeft = 0f;
                return;
            }

            Label label = VisualElement.Q<Label>(className: BaseField<int>.labelUssClassName);
            if (label == null)
                return;

            label.style.display = DisplayStyle.None;
        }
    }
}
