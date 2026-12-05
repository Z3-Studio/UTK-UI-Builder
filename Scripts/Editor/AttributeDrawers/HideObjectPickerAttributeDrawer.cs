using System.Reflection;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Editor
{
    public class HideObjectPickerAttributeDrawer : Z3AttributeDrawer<HideObjectPickerAttribute>
    {
        protected override bool CanDraw() => MemberInfo is FieldInfo field && typeof(Object).IsAssignableFrom(field.FieldType);

        protected override void Draw()
        {
            VisualElement selector = VisualElement.Q(className: ObjectField.selectorUssClassName);
            if (selector == null)
                return;

            selector.style.display = DisplayStyle.None;
        }
    }
}
