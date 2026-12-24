using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Window to display and edit any object, including lists and types that don't inherit <see cref="UnityEngine.Object"/>
    /// </summary>
    public class PropertyWindow : Z3EditorWindow
    {
        // Not serialized: after a domain reload there is nothing to show and the window closes itself
        private object property;
        private MemberInfo member;

        /// <param name="type">Not used</param>
        /// <param name="memberInfo">Member that holds the property. Optional, used to apply its attributes</param>
        public static PropertyWindow OpenWindow(string title, object property, Type type, MemberInfo memberInfo = null)
        {
            return Open(title, property, memberInfo);
        }

        public static PropertyWindow OpenWindow(string title, object property)
        {
            return Open(title, property, null);
        }

        // Different name on purpose: an OpenWindow(string, object, MemberInfo) overload would be ambiguous with the Type parameter above
        private static PropertyWindow Open(string title, object property, MemberInfo memberInfo)
        {
            PropertyWindow window = CreateInstance<PropertyWindow>();
            window.titleContent = new GUIContent(title);
            window.property = property;
            window.member = memberInfo;
            window.Show();

            return window;
        }

        protected override void CreateGUI()
        {
            if (property == null)
            {
                Close();
                return;
            }

            // Note: lists and classes are edited in place, the setter only replaces the value of this window
            VisualElement content = member != null && property is not IList
                ? PropertyWrapper.CreateAsPropertyField(property, member)
                : ValueViewFactory.Create(titleContent.text, property.GetType(), () => property, value => property = value);

            rootVisualElement.Add(content);
        }
    }
}
