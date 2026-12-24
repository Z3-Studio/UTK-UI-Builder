using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.ExtensionMethods;
using Z3.Utils;

namespace Z3.UIBuilder.Editor
{
    /// <summary> Finds the attributes of each member and runs their drawers and processors </summary>
    internal static class AttributeApplier
    {
        public static PropertyField CreatePropertyField(SerializedProperty property, MemberInfo memberInfo)
        {
            PropertyField propertyField = property.ToPropertyField();
            ApplyAttributes(property, propertyField, memberInfo);
            return propertyField;
        }

        public static void ProcessAttributes(SerializedObject serializedObject, VisualElement root)
        {
            ProcessAttributes(serializedObject.GetIterator(), root);
        }

        public static void ProcessAttributes(SerializedProperty iterator, VisualElement root)
        {
            PropertyField p = root as PropertyField;
            SerializedObject serializedObject = iterator.serializedObject;
            HashSet<VisualElement> processedFields = new();
            EventCallback<SerializedPropertyChangeEvent> callback = null;
            bool listeningLayout = false;

            callback = (SerializedPropertyChangeEvent evt) =>
            {
                Iterate();
            };

            if (p != null)
            {
                // TODO: Improve it, This method is more effective than Geometry, but is not perfect. Check TypeSelector annotations
                p.RegisterCallback(callback);
            }
            else
            {
                root.WaitForGeometryInitialization(Iterate);
            }

            void Iterate()
            {
                p?.UnregisterCallback(callback);

                // After the first pass, reprocess nested fields created later (Ex: list item added or expanded)
                if (!listeningLayout)
                {
                    listeningLayout = true;
                    root.RegisterCallback<GeometryChangedEvent>(_ => Iterate());
                }

                // UI fields, the SerializedObject iteration skips collapsed children
                foreach (VisualElement element in root.Query<VisualElement>().ToList())
                {
                    if (element is not IBindable bindable)
                        continue;

                    string propertyPath = bindable.bindingPath;
                    if (string.IsNullOrEmpty(propertyPath))
                        continue;

                    if (propertyPath.EndsWith("]")) // Ignore List element
                        continue;

                    VisualElement finalElement = GetBindable<PropertyField>(element, propertyPath)
                        ?? element;

                    // Ignore elements already processed
                    bool added = processedFields.Add(finalElement);
                    if (!added)
                        continue;

                    SerializedProperty property = serializedObject.FindProperty(propertyPath);
                    if (property == null)
                        continue;

                    PropertyResolver resolver = new(property);
                    resolver.GetMemberInfoWithParent(out MemberInfo memberInfo, out _);

                    if (memberInfo == null)
                        continue;

                    ApplyAttributes(property, finalElement, memberInfo);
                }
            }
        }

        public static void ApplyAttributes(SerializedProperty serializedProperty, VisualElement propertyField, MemberInfo memberInfo)
        {
            // No member, no attributes. Ex: PropertyWindow opened without memberInfo
            if (memberInfo == null)
                return;

            List<Z3VisualElementAttribute> attributes = GetVisualElementAttributes(memberInfo);
            if (attributes.Count == 0)
                return;

            propertyField.ExecuteWhenAttach(() =>
            {
                List<(Z3VisualElementAttribute attribute, IZ3AttributeDrawer drawer)> drawers = new();
                foreach (Z3VisualElementAttribute attribute in attributes)
                {
                    Type attributeType = attribute.GetType();
                    if (UIBuilderCache.AttributeDrawers.TryGetValue(attributeType, out IZ3AttributeDrawer drawer))
                    {
                        drawers.Add((attribute, drawer));
                    }
                }

                // Note: OrderBy is stable, the same phase keeps the declaration order
                foreach ((Z3VisualElementAttribute attribute, IZ3AttributeDrawer drawer) in drawers.OrderBy(d => d.drawer.Phase))
                {
                    drawer.Init(serializedProperty, propertyField, memberInfo, attribute);
                    drawer.Draw();
                }
            });
        }

        /// <summary> Elements created from the members of the target. Ex: [Button], [ShowInInspector] </summary>
        public static void ApplyMemberAttributes(VisualElement root, object target)
        {
            IEnumerable<MemberInfo> members = ReflectionUtils.GetAllMembers(target, ReflectionUtils.AllDeclared);
            foreach (Z3InspectorMemberAttributeProcessor processor in UIBuilderCache.AttributeProcessor)
            {
                processor.ProcessMembers(target, members, root);
            }
        }

        // Priority: member, auto property and type. An attribute type found in more than one of them is applied once
        private static List<Z3VisualElementAttribute> GetVisualElementAttributes(MemberInfo memberInfo)
        {
            List<Z3VisualElementAttribute> attributes = new();

            AddFrom(memberInfo);
            AddFrom(GetAutoProperty(memberInfo));
            AddFrom(GetMemberType(memberInfo));

            return attributes;

            void AddFrom(MemberInfo source)
            {
                if (source == null)
                    return;

                // Types added by the previous sources. AllowMultiple attributes of the same source are kept
                List<Type> addedTypes = attributes.Select(a => a.GetType()).ToList();
                attributes.AddRange(source.GetCustomAttributes<Z3VisualElementAttribute>().Where(a => !addedTypes.Contains(a.GetType())));
            }
        }

        private static PropertyInfo GetAutoProperty(MemberInfo memberInfo) // Temp
        {
            const string BackingFieldSuffix = ">k__BackingField";

            if (memberInfo is not FieldInfo fieldInfo || !fieldInfo.Name.StartsWith("<") || !fieldInfo.Name.EndsWith(BackingFieldSuffix))
                return null;

            string propertyName = fieldInfo.Name.Substring(1, fieldInfo.Name.Length - 1 - BackingFieldSuffix.Length);

            // The backing field is declared in the same class of the property
            return fieldInfo.DeclaringType.GetProperty(propertyName, ReflectionUtils.AllDeclared);
        }

        private static Type GetMemberType(MemberInfo memberInfo) => memberInfo switch // Temp
        {
            FieldInfo fieldInfo => fieldInfo.FieldType,
            PropertyInfo propertyInfo => propertyInfo.PropertyType,
            _ => null
        };

        private static T GetBindable<T>(VisualElement element, string name) where T : class, IBindable
        {
            VisualElement current = element;
            T bestMatch = null;

            while (current != null)
            {
                if (current is T bindable)
                {
                    if (bindable.bindingPath == name)
                    {
                        bestMatch = bindable;
                    }
                    else if (bestMatch != null)
                    {
                        return bestMatch;
                    }
                }

                current = current.parent;
            }

            return bestMatch;
        }
    }
}
