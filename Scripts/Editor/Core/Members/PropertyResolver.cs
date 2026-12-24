using System.Collections;
using System.Reflection;
using UnityEditor;
using Z3.Utils;

namespace Z3.UIBuilder.Editor
{
    public class PropertyResolver // UnityReferenceResolver 
    {
        public bool IsArray => serializedProperty.isArray;
        public SerializedProperty serializedProperty { get; }

        public PropertyResolver(SerializedProperty serializedProperty)
        {
            this.serializedProperty = serializedProperty;
        }

        public void GetMemberInfoWithParent(out MemberInfo lastMember, out object parentObject)
        {
            Resolve(serializedProperty, out lastMember, out parentObject, out _);
        }

        public static object ResolveProperty(SerializedProperty serializedProperty)
        {
            Resolve(serializedProperty, out _, out _, out object value);
            return value;
        }

        /// <summary> Object that declares the field. Null for a list item: an attribute belongs to the list, not to each item </summary>
        public static object GetParentObjectOfProperty(SerializedProperty property)
        {
            if (property.propertyPath.EndsWith("]"))
                return null;

            Resolve(property, out _, out object parent, out _);
            return parent;
        }

        private static void Resolve(SerializedProperty property, out MemberInfo member, out object parent, out object value)
        {
            member = null;
            parent = null;
            value = property.serializedObject.targetObject;

            // Ex: "items.Array.data[0].name" -> "items[0]" and "name"
            string path = property.propertyPath.Replace(".Array.data[", "[");

            foreach (string element in path.Split('.'))
            {
                member = null;
                parent = value;
                value = null;

                // Null value in the middle of the path
                if (parent == null)
                    return;

                int indexStart = element.IndexOf('[');
                string name = indexStart < 0 ? element : element.Substring(0, indexStart);

                member = ReflectionUtils.GetField(parent, name);
                member ??= ReflectionUtils.GetProperty(parent, name);

                value = member switch
                {
                    FieldInfo fieldInfo => fieldInfo.GetValue(parent),
                    PropertyInfo propertyInfo => propertyInfo.GetValue(parent),
                    _ => null
                };

                if (indexStart < 0)
                    continue;

                // List item
                int indexLength = element.IndexOf(']') - indexStart - 1;
                string indexText = element.Substring(indexStart + 1, indexLength);
                int index = int.Parse(indexText);

                value = value is IList list && index < list.Count ? list[index] : null;
            }
        }
    }
}