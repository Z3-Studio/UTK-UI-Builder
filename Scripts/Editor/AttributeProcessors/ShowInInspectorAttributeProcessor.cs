using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.Utils.ExtensionMethods;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Editor
{
    public class ShowInInspectorAttributeProcessor : Z3InspectorMemberAttributeProcessor<ShowInInspectorAttribute>
    {
        public override void Process(object target, MemberInfo member, ShowInInspectorAttribute attribute, VisualElement root)
        {
            if (!TryGetAccessors(target, member, out Type type, out Func<object> get, out Action<object> set))
                return;

            if (member.IsDefined(typeof(ReadOnlyAttribute)))
            {
                set = null;
            }

            VisualElement view = ValueViewBuilder.Create(member.Name.ToNiceString(), type, get, set);
            view.name = $"ShowInInspector:{member.Name}";

            // Nested objects
            if (root is PropertyField propertyField)
            {
                (propertyField.Q<Foldout>() ?? root).Add(view);
            }
            else
            {
                root.Add(view);
            }
        }

        private static bool TryGetAccessors(object target, MemberInfo member, out Type type, out Func<object> get, out Action<object> set)
        {
            set = null;

            switch (member)
            {
                case FieldInfo field:
                    type = field.FieldType;
                    get = () => field.GetValue(target);

                    if (!field.IsInitOnly && !field.IsLiteral) // readonly and const
                    {
                        set = value => SetValue(target, () => field.SetValue(target, value));
                    }

                    return true;

                // Indexers need arguments
                case PropertyInfo property when property.GetMethod != null && property.GetIndexParameters().Length == 0:
                    type = property.PropertyType;
                    get = () => property.GetValue(target);

                    if (property.SetMethod != null) // Private setter included
                    {
                        set = value => SetValue(target, () => property.SetValue(target, value));
                    }

                    return true;

                default:
                    type = null;
                    get = null;
                    return false;
            }
        }

        private static void SetValue(object target, Action set)
        {
            set();

            // The setter may write a serialized field
            if (target is Object unityObject)
            {
                EditorUtility.SetDirty(unityObject);
            }
        }
    }
}
