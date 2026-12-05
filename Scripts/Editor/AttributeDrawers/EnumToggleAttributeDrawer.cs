using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class EnumToggleAttributeDrawer : Z3AttributeDrawer<EnumToggleAttribute>
    {
        protected override bool CanDraw() => MemberInfo is FieldInfo field && field.FieldType.IsEnum;

        protected override void Draw()
        {
            SerializedProperty property = SerializedProperty;
            EnumToggleView view = new(property.displayName, ((FieldInfo)MemberInfo).FieldType);
            view.SetEnumValueWithoutNotify(property.intValue);

            view.RegisterValueChangedCallback(_ =>
            {
                property.intValue = view.EnumValue;
                property.serializedObject.ApplyModifiedProperties();
            });

            view.TrackPropertyValue(property, changed => view.SetEnumValueWithoutNotify(changed.intValue));
            VisualElement.ReplaceBaseField(view);
        }
    }
}
