using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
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
    // Part of the problem is inside of EditorBuilder.ProcessAttributes -> WaitForGeometryInitialization
    public class TypeSelectorDrawer : Z3AttributeDrawer<TypeSelectorAttribute>
    {
        protected override void Draw()
        {
            PropertyField p = null;
            object value = SerializedProperty.GetValue();

            TypeSelector typeSelector;
            if (value is IList list)
            {
                typeSelector = new(SerializedProperty.serializedObject.targetObject, list, SerializedProperty.displayName, false, SerializedProperty);

                int index = VisualElement.parent.IndexOf(VisualElement);
                VisualElement.parent.Insert(index, typeSelector);
                VisualElement.style.display = DisplayStyle.None; // The TypeSelector draws the items
            }
            else
            { 
                // TODO: First time when you open inspector is opening a array, but the Member Info is correct. Review EditorBuilder
                if (SerializedProperty.propertyPath.EndsWith("]"))
                    return;

                // NOTE: object value is null, is this correct?
                object declaringInstance = PropertyResolver.GetParentObjectOfProperty(SerializedProperty);
                typeSelector = new(SerializedProperty.serializedObject.targetObject, MemberInfo, declaringInstance, SerializedProperty.displayName, SerializedProperty);

                int index = VisualElement.parent.IndexOf(VisualElement);
                VisualElement.parent.Insert(index, typeSelector);
                VisualElement.style.display = DisplayStyle.None; // The TypeSelector draws the label and the fields
            }

        }
    }

    public class TypeSelector : VisualElement
    {
        public event Action OnChange;

        private struct Null { } // Useful class

        private Action<object> set;
        private Func<object> get;
        private bool saveChangesBtn; /// TEMP

        private object Value
        {
            get => get();
            set => set(value);
        }

        /// <param name="property"> When set, the foldout shows the fields of the value </param>
        public TypeSelector(Object target, MemberInfo memberInfo, object targetClass, string label = null, SerializedProperty property = null)
        {
            name = label;
            DrawAsProperty(memberInfo, targetClass, label, property);
            OnChange += () =>
            {
                EditorUtility.SetDirty(target);
            };
        }

        /// <param name="listProperty"> When set, each item is a foldout with its fields </param>
        public TypeSelector(Object target, IList list, string fieldName = null, bool saveChangesBtn = false, SerializedProperty listProperty = null)
        {
            name = fieldName;
            this.saveChangesBtn = saveChangesBtn;
            DrawAsArray(list, fieldName, listProperty);
            OnChange += () =>
            {
                EditorUtility.SetDirty(target);
            };
        }

        //public TypeSelector(MemberInfo memberInfo, object targetClass, string label = null)
        //{
        //    DrawAsProperty(memberInfo, targetClass, label);
        //}

        //public TypeSelector(IList list, string fieldName = null, bool saveChangesBtn = false)
        //{
        //    this.saveChangesBtn = saveChangesBtn;
        //    DrawAsArray(list, fieldName);
        //}

        private void DrawAsArray(IList list, string fieldName, SerializedProperty listProperty)
        {
            Type elementType = list.GetType().GenericTypeArguments[0];
            ListViewBuilder<object, VisualElement> listView = null;

            Z3ListViewConfig config = Z3ListViewConfig.DefaultTemplate<LabelView>();
            config.listName = fieldName;
            config.addEvent = () =>
            {
                List<Type> derivedTypes = ReflectionUtils.GetDeriveredConcreteTypes(elementType).ToList();
                SelectionPopup<Type>.Open(elementType.Name, derivedTypes, AddItem, t => t.Name.ToNiceString());
            };

            if (listProperty != null)
            {
                config.onMakeItem = () => new VisualElement();
                config.dynamicHeight = true;
                config.selectable = false;
            }

            //VisualElement inspectElement = new() { name = "TypeSelector Inspector" }; // Foldout
            //inspectElement.style.backgroundColor = new Color(0.2f, 0.2f, 0.2f);
            //inspectElement.style.SetPadding(4);

            listView = new(list, config);
            //listView.OnSelectChange += DrawSelection;
            listView.OnDelete += e => OnChange?.Invoke();

            if (listProperty != null)
            {
                listView.onBind = BindFoldoutItem;
            }

            //if (list.Count > 0)
            //{
            //    DrawSelection(list[0]);
            //}

            VisualElement root = new();
            root.Add(listView);
            //root.Add(inspectElement); // TODO: Add to Foldout. ListView.Foldout.Add

            if (saveChangesBtn) // TEMP
            {
                Button saveChangesBtn = new(() =>
                {
                    OnChange?.Invoke();
                });
                saveChangesBtn.text = "Save Changes";
                root.Add(saveChangesBtn);
            }

            Add(root);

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

                // Item fields
                SerializedProperty child = itemProperty.Copy();
                SerializedProperty end = itemProperty.GetEndProperty();

                for (bool hasNext = child.NextVisible(true); hasNext && !SerializedProperty.EqualContents(child, end); hasNext = child.NextVisible(false))
                {
                    SerializedProperty childProperty = child.Copy();
                    PropertyField childField = new(childProperty);
                    childField.BindProperty(childProperty);
                    foldout.Add(childField);
                }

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

            //void DrawSelection(object item)
            //{
            //    inspectElement.Clear();

            //    // TODO: Handle when is null
            //    if (item == null)
            //        return;

            //    MonoScriptView objectField = new(item);

            //    // NOTE: If use PropertyAttribute, is possible to track changes by using UIBuilderEditorExtensions.RegisterChanges / propertyField.RegisterCallback<SerializedPropertyChangeEvent>
            //    //IBaseFieldReader itemView = EditorBuilder.GetElement(declaringObject);
            //    //itemView.OnValueChangedAfterBlur += OnChange;
            //    //inspectElement.Add(itemView.VisualElement);

            //    VisualElement itemView = PropertyBuilder.BuildVisualElement(item);
            //    itemView.schedule.Execute(() =>
            //    {
            //        itemView.RegisterCallback((SerializedPropertyChangeEvent evt) =>
            //        {
            //            OnChange?.Invoke();
            //        });

            //    }).StartingIn(1000);

            //    // TODO: Send events of dirty when is 
            //    inspectElement.Add(objectField);
            //    inspectElement.Add(itemView);
            //}
        }

        /// <summary>
        /// [foldout][label]          [type dropdown]
        ///     fields of the value
        /// </summary>
        private void DrawAsProperty(MemberInfo memberInfo, object target, string label, SerializedProperty property)
        {
            Type propertyType = memberInfo.DeclaringType; // null?
            if (memberInfo is PropertyInfo propertyInfo)
            {
                if (propertyInfo.TryGetBackingField(out FieldInfo backingField))
                {
                    set = newValue => backingField.SetValue(target, newValue);
                    get = () => backingField.GetValue(target);
                }
                else
                {
                    set = newValue => propertyInfo.SetValue(target, newValue);
                    get = () => propertyInfo.GetValue(target);
                }
            }
            else if (memberInfo is FieldInfo fieldInfo)
            {
                propertyType = fieldInfo.FieldType;
                set = newValue => fieldInfo.SetValue(target, newValue);
                get = () => fieldInfo.GetValue(target);
            }

            label = !string.IsNullOrEmpty(label) ? label : memberInfo.Name.ToNiceString();

            Foldout foldout = new()
            {
                text = label,
                value = property != null && property.isExpanded,
            };

            // Keep open after redrawing. Ignore nested foldouts
            foldout.RegisterValueChangedCallback(evt =>
            {
                if (property != null && evt.target == foldout)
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

                bool hasFields = false;
                if (property != null)
                {
                    AddChildFields(foldout, property);
                    hasFields = property.hasVisibleChildren;
                }

                // Null or no fields: nothing to open
                foldoutArrow.style.visibility = hasFields ? Visibility.Visible : Visibility.Hidden;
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
                property?.serializedObject.Update();
                Refresh();

                // Show the fields of the new type
                if (selectedType != null)
                {
                    foldout.value = true;
                }
            }
        }

        /// <summary>
        /// Visible children of the property, without its own foldout
        /// </summary>
        private static void AddChildFields(VisualElement container, SerializedProperty property)
        {
            SerializedProperty child = property.Copy();
            SerializedProperty end = property.GetEndProperty();

            for (bool hasNext = child.NextVisible(true); hasNext && !SerializedProperty.EqualContents(child, end); hasNext = child.NextVisible(false))
            {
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