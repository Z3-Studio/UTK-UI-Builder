using System;
using System.Reflection;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Editor
{
    /// <summary> Member of the object that declares a serialized field, found by name. Ex: [ShowIf(nameof(enabled))] </summary>
    public static class DeclaringMember
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static bool Exists(SerializedProperty property, string memberName)
        {
            return Find(PropertyResolver.GetParentObjectOfProperty(property)?.GetType(), memberName) != null;
        }

        /// <summary> Value of a field, a property or a method without parameters </summary>
        public static object GetValue(SerializedProperty property, string memberName)
        {
            object target = PropertyResolver.GetParentObjectOfProperty(property);

            return Find(target?.GetType(), memberName) switch
            {
                FieldInfo field => field.GetValue(target),
                PropertyInfo propertyInfo => propertyInfo.GetValue(target),
                MethodInfo method => method.Invoke(target, null),
                _ => null
            };
        }

        public static void Invoke(SerializedProperty property, string methodName)
        {
            GetValue(property, methodName);

            // Note: The method can change serialized fields, and the inspector only refreshes a dirty object
            EditorUtility.SetDirty(property.serializedObject.targetObject);
        }

        /// <summary> The member is equal to the value. A value of true also accepts any member that isn't null </summary>
        public static bool IsTrue(SerializedProperty property, string memberName, object value)
        {
            object memberValue = GetValue(property, memberName);

            if (value is true && memberValue is not bool)
                return memberValue is Object unityObject ? unityObject != null : memberValue != null;

            return Equals(memberValue, value);
        }

        private static MemberInfo Find(Type type, string memberName)
        {
            // Note: GetMember doesn't return the private members of base classes
            for (Type current = type; current != null; current = current.BaseType)
            {
                foreach (MemberInfo member in current.GetMember(memberName, Flags))
                {
                    bool readable = member switch
                    {
                        FieldInfo => true,
                        PropertyInfo propertyInfo => propertyInfo.GetMethod != null && propertyInfo.GetIndexParameters().Length == 0,
                        MethodInfo method => method.GetParameters().Length == 0,
                        _ => false
                    };

                    if (readable)
                        return member;
                }
            }

            return null;
        }
    }
}
