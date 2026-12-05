using System.Collections;
using System.Reflection;
using UnityEditor;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Editor
{
    public class ValueDropdownAttributeDrawer : Z3AttributeDrawer<ValueDropdownAttribute>
    {
        protected override bool CanDraw()
        {
            return MemberInfo is FieldInfo
                && SerializedProperty.propertyType != SerializedPropertyType.Generic
                && DeclaringMember.Exists(SerializedProperty, Attribute.MemberName);
        }

        protected override void Draw()
        {
            SerializedProperty property = SerializedProperty;
            FieldInfo field = (FieldInfo)MemberInfo;
            string memberName = Attribute.MemberName;

            ValueDropdownView dropdown = new(property.displayName, () => DeclaringMember.GetValue(property, memberName) as IEnumerable, () => property.GetValue(), SetValue);
            VisualElement.ReplaceBaseField(dropdown);

            // The values and the field can change outside the view. Ex: undo
            dropdown.RegisterUpdate(dropdown.Refresh);

            void SetValue(object value)
            {
                Object target = property.serializedObject.targetObject;
                Undo.RecordObject(target, $"Set {property.displayName}");

                // Note: By reflection any type works, the SerializedObject reads it after
                field.SetValue(PropertyResolver.GetParentObjectOfProperty(property), value);
                EditorUtility.SetDirty(target);
                property.serializedObject.Update();
            }
        }
    }
}
