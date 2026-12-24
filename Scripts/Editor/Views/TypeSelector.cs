using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.Utils;
using Z3.Utils.ExtensionMethods;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Editor
{
    // BUGS: 
    // 1. Open UI Builder overview, after select Type Selector, maybe the first draw is not working
    // 2. Create SubObject type D, sometimes the dropdown of the SubObject will not show, you can change to C and D again. Maybe is necessary to retry a few times to show D
    // Note that when this happens, the child object is drawn as a PropertyField instead of a TypeSelector.
    // Part of the problem is inside of AttributeApplier.ProcessAttributes -> WaitForGeometryInitialization
    public class TypeSelectorDrawer : Z3AttributeDrawer<TypeSelectorAttribute>
    {
        protected override void Draw()
        {
            // TODO: First time when you open inspector is opening a array, but the Member Info is correct. Review AttributeApplier
            if (SerializedProperty.propertyPath.EndsWith("]"))
                return;

            TypeSelector typeSelector = new(SerializedProperty);

            int index = VisualElement.parent.IndexOf(VisualElement);
            VisualElement.parent.Insert(index, typeSelector);
            VisualElement.style.display = DisplayStyle.None; // The TypeSelector draws the label and the fields
        }
    }

    public class TypeSelector : VisualElement
    {
        public event Action OnChange;

        private struct Null { } // Useful class

        private Action<object> set;
        private Func<object> get;

        private object Value
        {
            get => get();
            set => set(value);
        }

        public TypeSelector(SerializedProperty property)
        {
            name = property.displayName;

            if (property.GetValue() is IList list)
            {
                DrawAsArray(list, property);
            }
            else
            {
                DrawAsProperty(property);
            }

            Object target = property.serializedObject.targetObject;
            OnChange += () => EditorUtility.SetDirty(target);
        }

        private void DrawAsArray(IList list, SerializedProperty listProperty)
        {
            Type elementType = list.GetType().GenericTypeArguments[0];
            ListViewBuilder<object, VisualElement> listView = null;

            Z3ListViewConfig config = Z3ListViewConfig.DefaultTemplate<LabelView>();
            config.listName = listProperty.displayName;
            config.onMakeItem = () => new VisualElement();
            config.dynamicHeight = true;
            config.selectable = false;
            config.addEvent = () =>
            {
                List<Type> derivedTypes = ReflectionUtils.GetDeriveredConcreteTypes(elementType).ToList();
                SelectionPopup<Type>.Open(elementType.Name, derivedTypes, AddItem, t => t.Name.ToNiceString());
            };

            listView = new(list, config);
            listView.OnDelete += e => OnChange?.Invoke();
            listView.onBind = BindFoldoutItem;

            Add(listView);

            void AddItem(Type type)
            {
                object newInstance = Activator.CreateInstance(type);
                list.Add(newInstance);
                listView.Rebuild(true);
                OnChange?.Invoke();
            }

            void BindFoldoutItem(VisualElement view, object item, int index)
            {
                view.Clear();

                // The list is changed directly (add, remove, reorder), the SerializedObject doesn't know it yet
                listProperty.serializedObject.Update();
                SerializedProperty itemProperty = listProperty.GetArrayElementAtIndex(index);

                Foldout foldout = new()
                {
                    text = item?.GetType().Name.ToNiceString() ?? "Null",
                    value = itemProperty.isExpanded,
                };
                foldout.style.flexGrow = 1;

                // Keep open after rebuilding the list. Ignore nested foldouts
                foldout.RegisterValueChangedCallback(evt =>
                {
                    if (evt.target == foldout)
                    {
                        itemProperty.isExpanded = evt.newValue;
                    }
                });

                AddValueFields(foldout, item, itemProperty);

                VisualElement removeContainer = new();
                VisualElement row = new();
                row.style.flexDirection = FlexDirection.Row;
                row.Add(foldout);
                row.Add(removeContainer);
                view.Add(row);

                UIBuilderResources.PropertyListElementVT.CloneTree(removeContainer);
                removeContainer.Q<Button>("remove-button").clicked += () => listView.DeleteElement(item, index);
                removeContainer.Q("element-name").RemoveFromHierarchy();
            }
        }

        /// <summary>
        /// [foldout][label]          [type dropdown]
        ///     fields of the value
        /// </summary>
        private void DrawAsProperty(SerializedProperty property)
        {
            PropertyResolver resolver = new(property);
            resolver.GetMemberInfoWithParent(out MemberInfo memberInfo, out object target);

            FieldInfo fieldInfo = (FieldInfo)memberInfo; // A serialized member is always a field, even in auto properties
            Type propertyType = fieldInfo.FieldType;
            set = newValue => fieldInfo.SetValue(target, newValue);
            get = () => fieldInfo.GetValue(target);

            Foldout foldout = new()
            {
                text = property.displayName,
                value = property.isExpanded,
            };

            // Keep open after redrawing. Ignore nested foldouts
            foldout.RegisterValueChangedCallback(evt =>
            {
                if (evt.target == foldout)
                {
                    property.isExpanded = evt.newValue;
                }
            });

            VisualElement foldoutArrow = foldout.Q(className: Toggle.checkmarkUssClassName);

            // Same look of the inspector dropdowns (enum, PopupField), but opens the type search popup
            VisualElement dropdown = new();
            dropdown.AddToClassList(BasePopupField<string, string>.inputUssClassName);
            dropdown.AddToClassList(PopupField<string>.inputUssClassName);

            TextElement typeText = new();
            typeText.AddToClassList(BasePopupField<string, string>.textUssClassName);
            dropdown.Add(typeText);

            VisualElement dropdownArrow = new();
            dropdownArrow.AddToClassList(BasePopupField<string, string>.arrowUssClassName);
            dropdown.Add(dropdownArrow);

            // Over the foldout header, not inside it, so clicking the dropdown doesn't toggle the foldout
            AlignedHeader header = new(dropdown);
            header.AddToClassList(BasePopupField<string, string>.ussClassName);
            header.AddToClassList(PopupField<string>.ussClassName);
            header.style.position = Position.Absolute;
            header.style.top = 0f;
            header.style.left = 0f;
            header.style.right = 0f;

            Add(foldout);
            Add(header);

            Refresh();

            // After the variables used by the local functions are assigned (CS0165)
            dropdown.AddManipulator(new Clickable(OpenPopup));

            void Refresh()
            {
                Type currentType = Value?.GetType();
                typeText.text = currentType?.Name.ToNiceString() ?? "Null";
                dropdown.tooltip = currentType?.FullName;

                foldout.Clear();
                AddValueFields(foldout, Value, property);

                // Null: nothing to open
                foldoutArrow.style.visibility = currentType != null ? Visibility.Visible : Visibility.Hidden;
            }

            void OpenPopup()
            {
                // Get all derived concrete types
                List<Type> derivedTypes = ReflectionUtils.GetDeriveredConcreteTypes(propertyType).ToList();
                derivedTypes.Insert(0, typeof(Null));

                SelectionPopup<Type>.Open(propertyType.Name, derivedTypes, SetType, t => t == typeof(Null) ? "Null" : t.Name.ToNiceString(), dropdown.worldBound);
            }

            void SetType(Type selectedType)
            {
                if (selectedType == typeof(Null))
                {
                    selectedType = null;
                }

                if (Value?.GetType() == selectedType)
                    return;

                Value = selectedType != null ? Activator.CreateInstance(selectedType) : null;
                OnChange?.Invoke();

                // Changed by reflection, the SerializedObject doesn't know it yet
                property.serializedObject.Update();
                Refresh();

                // Show the fields of the new type
                if (selectedType != null)
                {
                    foldout.value = true;
                }
            }
        }

        /// <summary>
        /// Script of the value and visible children of the property, without its own foldout
        /// </summary>
        private static void AddValueFields(VisualElement container, object value, SerializedProperty property)
        {
            if (value == null)
                return;

            container.Add(new MonoScriptView(value));

            SerializedProperty child = property.Copy();
            SerializedProperty end = property.GetEndProperty();
            bool enterChildren = true;

            while (child.NextVisible(enterChildren) && !SerializedProperty.EqualContents(child, end))
            {
                enterChildren = false; // Only the first step goes down a level, the next ones are siblings

                SerializedProperty childProperty = child.Copy();
                PropertyField childField = new(childProperty);
                childField.BindProperty(childProperty);
                container.Add(childField);
            }
        }

        /// <summary>
        /// Empty label with the width of the inspector labels, so the input is aligned with the inputs of the other fields
        /// </summary>
        private class AlignedHeader : BaseField<string>
        {
            public AlignedHeader(VisualElement input) : base(" ", input)
            {
                AddToClassList(alignedFieldUssClassName);
                focusable = false;

                // Clicks on the label go to the foldout below
                pickingMode = PickingMode.Ignore;
                labelElement.pickingMode = PickingMode.Ignore;
            }
        }
    }
}