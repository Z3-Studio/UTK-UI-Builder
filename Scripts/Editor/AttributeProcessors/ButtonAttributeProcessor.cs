using System.Reflection;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using Z3.UIBuilder.Core;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class ButtonAttributeProcessor : Z3InspectorMemberAttributeProcessor<ButtonAttribute>
    {
        public override void Process(object target, MemberInfo member, ButtonAttribute attribute, VisualElement root)
        {
            MethodInfo method = (MethodInfo)member;
            Button button = new(() => method.Invoke(target, null))
            {
                name = method.Name,
                text = attribute.Name ?? method.Name.GetNiceString(),
            };

            // Nested objects
            if (root is PropertyField prop)
            {
                prop.Q<Foldout>().Add(button);
            }
            else
            {
                root.Add(button);
            }
        }
    }
}