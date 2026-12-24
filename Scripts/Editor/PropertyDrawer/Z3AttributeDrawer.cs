using System.Reflection;
using UnityEditor;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary> Attribute drawers of the same field run in this order </summary>
    public enum DrawerPhase
    {
        Visibility, // Hide: the next phases know the field is hidden
        Decorator, // Title: inserted above the field, outside the wrappers
        Wrapper, // BoxProperty: the next phases draw inside it
        Field
    }

    public interface IZ3AttributeDrawer
    {
        DrawerPhase Phase { get; }
        void Init(SerializedProperty serializedProperty, VisualElement visualElement, MemberInfo memberInfo, Z3VisualElementAttribute attribute);
        bool CanDraw();
        void Draw();
    }

    public abstract class Z3AttributeDrawer<TAttribute> : IZ3AttributeDrawer where TAttribute : Z3VisualElementAttribute
    {
        protected SerializedProperty SerializedProperty { get; private set; }
        protected VisualElement VisualElement { get; private set; }
        protected MemberInfo MemberInfo { get; private set; }
        protected TAttribute Attribute { get; private set; }

        public TValue GetResolvedValue<TValue>() => SerializedProperty.GetValue<TValue>();

        bool IZ3AttributeDrawer.CanDraw() => CanDraw();

        DrawerPhase IZ3AttributeDrawer.Phase => Phase;

        protected virtual DrawerPhase Phase => DrawerPhase.Field;

        void IZ3AttributeDrawer.Init(SerializedProperty serializedProperty, VisualElement visualElement, MemberInfo memberInfo, Z3VisualElementAttribute attribute)
        {
            VisualElement = visualElement;
            MemberInfo = memberInfo;
            Attribute = (TAttribute)attribute;

            // Copying to avoid being ephemeral in iteration
            SerializedProperty = serializedProperty.serializedObject.FindProperty(serializedProperty.propertyPath);
        }

        protected void ClearVisualElement()
        {
            VisualElement root = VisualElement;
            VisualElement = new()
            {
                name = $"PropertyField:{MemberInfo.Name}"
            };

            int index = root.parent.IndexOf(root);
            root.parent.Insert(index, VisualElement);
            root.RemoveFromHierarchy();
        }

        void IZ3AttributeDrawer.Draw()
        {
            if (!CanDraw())
                return;

            // Note: The instance in UIBuilderCache is shared by all fields, and the callbacks would read the last one
            Z3AttributeDrawer<TAttribute> drawer = (Z3AttributeDrawer<TAttribute>)MemberwiseClone();
            drawer.Draw();
        }

        protected virtual bool CanDraw() => true;

        // Note: Maybe create AttachDraw
        protected virtual void Draw() { }
    }
}
