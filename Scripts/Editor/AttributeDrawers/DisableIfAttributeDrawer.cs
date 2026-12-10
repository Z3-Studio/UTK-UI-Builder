using UnityEditor;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class DisableIfAttributeDrawer : Z3AttributeDrawer<DisableIfAttribute>
    {
        protected override bool CanDraw() => DeclaringMember.Exists(SerializedProperty, Attribute.MemberName);

        protected override void Draw()
        {
            SerializedProperty property = SerializedProperty;
            DisableIfAttribute attribute = Attribute;
            VisualElement field = VisualElement;

            field.RegisterUpdate(() => field.SetEnabled(!DeclaringMember.IsTrue(property, attribute.MemberName, attribute.Value)));
        }
    }
}
