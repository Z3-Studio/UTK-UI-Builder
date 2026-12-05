using UnityEditor;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class EnableIfAttributeDrawer : Z3AttributeDrawer<EnableIfAttribute>
    {
        protected override bool CanDraw() => DeclaringMember.Exists(SerializedProperty, Attribute.MemberName);

        protected override void Draw()
        {
            SerializedProperty property = SerializedProperty;
            EnableIfAttribute attribute = Attribute;
            VisualElement field = VisualElement;

            field.RegisterUpdate(() => field.SetEnabled(DeclaringMember.IsTrue(property, attribute.MemberName, attribute.Value)));
        }
    }
}
