using UnityEditor;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    public class InlinePropertyAttributeDrawer : Z3AttributeDrawer<InlinePropertyAttribute>
    {
        protected override bool CanDraw() => SerializedProperty.propertyType == SerializedPropertyType.Generic;

        protected override void Draw()
        {
            Foldout foldout = VisualElement.Q<Foldout>();
            if (foldout == null)
                return;

            foldout.value = true;
            foldout.Q(className: Toggle.checkmarkUssClassName).style.visibility = Visibility.Hidden;

            // Nested toggles also send ChangeEvent<bool>
            foldout.RegisterValueChangedCallback(evt =>
            {
                if (evt.target == foldout && !evt.newValue)
                {
                    foldout.value = true;
                }
            });
        }
    }
}
