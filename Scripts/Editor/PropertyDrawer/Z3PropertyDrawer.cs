using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Used to draw custom properties
    /// </summary>
    public abstract class Z3PropertyDrawer<TProperty> : Z3Drawer
    {
        private TProperty resolvedValue;

        // Properties
        protected SerializedProperty SerializedProperty { get; private set; }
        protected TProperty ResolvedValue => resolvedValue ??= ResolveValue();

        // Core
        public sealed override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            // Note: Unity shares the drawer between the items of a list, and the callbacks would read the last one
            Z3PropertyDrawer<TProperty> drawer = (Z3PropertyDrawer<TProperty>)MemberwiseClone();
            drawer.SerializedProperty = property;

            VisualElement visualElement = drawer.CreateVisualElement();

            AttributeApplier.ApplyAttributes(property, visualElement, fieldInfo);

            return visualElement;
        }

        // Utility methods
        protected TProperty ResolveValue() => SerializedProperty.GetValue<TProperty>();

        protected TTarget GetTarget<TTarget>() where TTarget : Object
        {
            return SerializedProperty.serializedObject.targetObject as TTarget;
        }
        protected virtual VisualElement CreateVisualElement() => SerializedProperty.ToPropertyField();
    }
}