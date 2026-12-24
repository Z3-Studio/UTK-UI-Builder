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
    using Editor = UnityEditor.Editor;

    /// <summary> Builds the whole inspector of an object: default fields, declared elements and attributes </summary>
    internal static class InspectorBuilder
    {
        public static VisualElement BuildEditor(Editor editor)
        {
            // Alternative
            VisualElement root = new();

            InspectorElement.FillDefaultInspector(root, editor.serializedObject, editor);
            GenerateElementsAndAttributes(root, editor.target);

            // EXPERIMENTAL: Create bug of double title in game design window, but TypeSelect works
            AttributeApplier.ProcessAttributes(editor.serializedObject, root);

            return root;
        }

        public static VisualElement BuildInspector(object target)
        {
            if (target is UnityEngine.Object unityObject) // TODO: Review it
            {
                InspectorElement inspector = new();
                inspector.Bind(new SerializedObject(unityObject));
                return inspector;
            }

            return BuildInstance(target);
        }

        public static void GenerateElementsAndAttributes(VisualElement root, object target)
        {
            // TODO: Fix draw order
            //VisualElement aux = new VisualElement();
            //root.Add(aux);

            root.ExecuteWhenAttach(() =>
            {
                // Define execution order.
                // - Remember to create nested implementations

                // Declared Visual Elements
                IEnumerable<FieldInfo> query = ReflectionUtils.GetAllFields(target)
                    .Where(f => typeof(VisualElement).IsAssignableFrom(f.FieldType) && f.GetCustomAttribute<BuildUIElementAttribute>() != null);

                foreach (FieldInfo field in query)
                {
                    VisualElement visualElement = field.GetValue(target) as VisualElement;

                    if (visualElement == null)
                    {
                        visualElement = Activator.CreateInstance(field.FieldType) as VisualElement;
                        visualElement.name = field.Name;
                        field.SetValue(target, visualElement);
                    }

                    if (root is PropertyField prop)
                    {
                        prop.Q<Foldout>().Add(visualElement);
                    }
                    else
                    {
                        root.Add(visualElement);
                    }
                }

                // Only editor classes
                if (root is not PropertyField)
                {
                    UIElementBuilder.BindFields(target, root);
                }

                AttributeApplier.ApplyMemberAttributes(root, target);
            });
        }

        private static VisualElement BuildInstance(object target) // TEMP
        {
            VisualElement root = new();
            PropertyField propertyField = PropertyWrapper.CreateAsPropertyField(target, false);
            root.Add(propertyField);

            root.schedule.Execute(MoveFieldsToRoot).StartingIn(0);
            return root;

            void MoveFieldsToRoot()
            {
                // Note: The PropertyField creates the foldout later, retry until it exists
                Foldout foldout = propertyField.Q<Foldout>();
                if (foldout == null)
                {
                    root.schedule.Execute(MoveFieldsToRoot).StartingIn(25);
                    return;
                }

                VisualElement container = foldout.contentContainer;
                container.style.marginLeft = 0f;
                container.style.display = DisplayStyle.Flex;

                root.Add(container); // TODO: Sometimes it get error. HOW: Open UI Builder preview, and use arrows to navigate many times
                root.Remove(propertyField);

                GenerateElementsAndAttributes(root, target);
            }
        }
    }
}
