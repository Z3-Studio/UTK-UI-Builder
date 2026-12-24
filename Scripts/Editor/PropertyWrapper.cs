using UnityEngine;
using UnityEditor;
using UnityEditor.UIElements;
using System.Reflection;

namespace Z3.UIBuilder.Editor
{
    /// <summary> Used to display any object in editor without inheriting <see cref="Object"/></summary>
    public class PropertyWrapper : ScriptableObject
    {
        [SerializeReference] public object property;

        [InitializeOnLoadMethod]
        private static void Initialize() => AssemblyReloadEvents.beforeAssemblyReload += DestroyAll;

        // Note: a wrapper alive during the reload has its object recreated by the serialization, where constructors can't create VisualElements
        private static void DestroyAll()
        {
            foreach (PropertyWrapper wrapper in Resources.FindObjectsOfTypeAll<PropertyWrapper>())
            {
                DestroyImmediate(wrapper);
            }
        }

        public static PropertyField CreateAsPropertyField(object instance, MemberInfo memberInfo) // Used for arrays like in VariableList of NodeGraph
        {
            if (instance == null)
                return new() { name = $"PropertyWrapper:{null}" };

            SerializedProperty serializedProperty = CreateSerializedProperty(instance);
            PropertyField propertyField = CreatePropertyField(serializedProperty, instance);

            AttributeApplier.ApplyAttributes(serializedProperty, propertyField, memberInfo);

            return propertyField;
        }

        public static PropertyField CreateAsPropertyField(object instance, bool generateElements)
        {
            if (instance == null)
                return new() { name = $"PropertyWrapper:{null}" };

            SerializedProperty serializedProperty = CreateSerializedProperty(instance);
            PropertyField propertyField = CreatePropertyField(serializedProperty, instance);

            if (generateElements) // TODO: remove this, used to create elements by constructor, like LevelDesignTools
            {
                InspectorBuilder.GenerateElementsAndAttributes(propertyField, instance);

            }
            else
            {
                // BEST CASE
                AttributeApplier.ProcessAttributes(serializedProperty, propertyField);
            }

            return propertyField;
        }

        public static InspectorElement CreateAsInspectorElement(object instance)
        {
            SerializedProperty serializedProperty = CreateSerializedProperty(instance);
            return new InspectorElement(serializedProperty.serializedObject);
        }

        private static SerializedProperty CreateSerializedProperty(object instance)
        {
            PropertyWrapper wrapper = CreateInstance<PropertyWrapper>();
            wrapper.property = instance;

            SerializedObject serializedObject = new(wrapper);
            return serializedObject.FindProperty(nameof(property));
        }

        private static PropertyField CreatePropertyField(SerializedProperty serializedProperty, object instance)
        {
            PropertyField propertyField = serializedProperty.ToPropertyField();

            // Note: Bind(serializedObject) is also valid?
            propertyField.BindProperty(serializedProperty.serializedObject);
            propertyField.name = $"PropertyWrapper:{instance.GetType().Name}";

            return propertyField;
        }
    }
}