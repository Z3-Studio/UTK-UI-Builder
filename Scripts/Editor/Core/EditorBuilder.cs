using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Z3.UIBuilder.Editor
{
    using Editor = UnityEditor.Editor;

    /// <summary> Central point of the package. It only delegates: the logic stays in the class of each responsibility </summary>
    public static class EditorBuilder
    {
        // Inspector

        /// <summary> Bind Visual Elements + Attributes </summary>
        public static void BuildEditorWindow(EditorWindow editorWindow)
        {
            //GenerateElementsAndAttributes(editorWindow.rootVisualElement, editorWindow);
        }

        public static VisualElement BuildEditor(Editor editor) => InspectorBuilder.BuildEditor(editor); // used from Z3Editor and mini inspectors

        /// <summary> Inspector of any object, including types that don't inherit <see cref="UnityEngine.Object"/> </summary>
        public static VisualElement BuildInspector(object target) => InspectorBuilder.BuildInspector(target);

        public static void GenerateElementsAndAttributes(VisualElement root, object target) => InspectorBuilder.GenerateElementsAndAttributes(root, target);

        // Attributes

        /// <summary> PropertyField with the attributes of the member </summary>
        public static PropertyField CreatePropertyField(SerializedProperty property, MemberInfo memberInfo) => AttributeApplier.CreatePropertyField(property, memberInfo);

        /// <summary> Applies the attributes of every field already created inside the root </summary>
        public static void ProcessAttributes(SerializedObject serializedObject, VisualElement root) => AttributeApplier.ProcessAttributes(serializedObject, root);

        public static void ProcessAttributes(SerializedProperty iterator, VisualElement root) => AttributeApplier.ProcessAttributes(iterator, root);

        /// <summary> Applies the attributes of a single field </summary>
        public static void ApplyAttributes(SerializedProperty serializedProperty, VisualElement propertyField, MemberInfo memberInfo) => AttributeApplier.ApplyAttributes(serializedProperty, propertyField, memberInfo);

        // Fields

        public static IBaseFieldReader GetElement(object target, string fieldName) => BaseFieldFactory.CreateBaseField(target, fieldName);

        public static IBaseFieldReader GetElement(object target, FieldInfo field) => BaseFieldFactory.CreateBaseField(target, field, field.FieldType);

        public static IBaseFieldReader GetElement(object target, PropertyInfo property) => BaseFieldFactory.CreateBaseField(target, property, property.PropertyType);

        public static IBaseFieldReader GetElement(object target, FieldInfo field, Type fieldType) => BaseFieldFactory.CreateBaseField(target, field, fieldType);

        public static IBaseFieldReader GetElement(object target, PropertyInfo property, Type fieldType) => BaseFieldFactory.CreateBaseField(target, property, fieldType);

        public static IBaseFieldReader GetElement(Type fieldType) => BaseFieldFactory.CreateBaseField(fieldType);
    }
}
