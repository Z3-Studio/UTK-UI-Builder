using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Z3.UIBuilder.Editor.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    /// <summary> Shows any value as a field, list, class or text. Read only without a setter </summary>
    internal static class ValueViewFactory
    {
        internal static VisualElement Create(string label, Type type, Func<object> get, Action<object> set)
        {
            try
            {
                get();
            }
            catch (Exception e)
            {
                Exception error = e.InnerException ?? e;
                return CreateText(label, () => $"{error.GetType().Name}: {error.Message}");
            }

            get = SafeGet(get, type);

            if (TryCreateField(label, type, get, set, out VisualElement field))
                return field;

            if (typeof(IEnumerable).IsAssignableFrom(type))
                return CreateList(label, type, get, set == null);

            return CreateByValue(label, get, set);
        }

        private static bool TryCreateField(string label, Type type, Func<object> get, Action<object> set, out VisualElement element)
        {
            element = null;

            IBaseFieldReader reader = BaseFieldBuilder.CreateBaseField(type);
            if (!reader.TwoWay)
                return false;

            reader.CreateGetSet(get, newValue =>
            {
                // Note: Reading the getter also sends a change event
                if (set != null && !Equals(get(), newValue))
                {
                    set(newValue);
                }
            });

            reader.SetLabel(label);

            element = reader.VisualElement;
            element.AddToClassList(BaseField<object>.alignedFieldUssClassName);
            element.SetEnabled(set != null);
            return true;
        }

        private static VisualElement CreateList(string label, Type type, Func<object> get, bool readOnly)
        {
            Type genericEnumerable = type.GetInterfaces()
                .Prepend(type) // GetInterfaces doesn't include the type itself
                .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));

            Type elementType = type.IsArray
                ? type.GetElementType()
                : genericEnumerable?.GetGenericArguments()[0] ?? typeof(object);

            ListView listView = new()
            {
                headerTitle = label,
                showFoldoutHeader = true,
                showBorder = true,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                makeItem = () => new VisualElement(),
            };

            IList shown = null;
            int shownCount = 0;
            bool shownIsCopy = false;
            bool built = false;

            listView.bindItem = (item, index) =>
            {
                item.Clear();

                IList list = shown;
                Action<object> setItem = readOnly || shownIsCopy ? null : value => list[index] = value;
                item.Add(Create($"Element {index}", elementType, () => list[index], setItem));
            };

            Refresh();
            listView.RegisterUpdate(Refresh);
            return listView;

            void Refresh()
            {
                object value = get();
                bool isCopy = value is not IList;
                IList list = value as IList ?? (value as IEnumerable)?.Cast<object>().ToList();

                bool changed = isCopy
                    ? !SameItems(list, shown)
                    : !ReferenceEquals(list, shown) || list.Count != shownCount;

                if (built && !changed)
                    return;

                built = true;
                shown = list;
                shownCount = list?.Count ?? 0;
                shownIsCopy = isCopy;

                bool editable = !readOnly && !isCopy;
                bool resizable = editable && !list.IsFixedSize;
                listView.allowAdd = resizable;
                listView.allowRemove = resizable;
                listView.showAddRemoveFooter = resizable;
                listView.showBoundCollectionSize = resizable;
                listView.reorderable = editable;
                listView.selectionType = editable ? SelectionType.Single : SelectionType.None;

                listView.itemsSource = list ?? Array.Empty<object>();
                listView.Rebuild();
            }
        }

        private static VisualElement CreateByValue(string label, Func<object> get, Action<object> set)
        {
            VisualElement container = new();
            object shown = null;
            Type shownType = null;
            bool byReference = false;
            bool built = false;

            Refresh();
            container.RegisterUpdate(Refresh);
            return container;

            void Refresh()
            {
                object value = get();
                Type valueType = value?.GetType();

                if (built && valueType == shownType && (!byReference || ReferenceEquals(value, shown)))
                    return;

                built = true;
                shown = value;
                shownType = valueType;

                container.Clear();
                container.Add(CreateForValue(label, value, get, set, out byReference));
            }
        }

        private static VisualElement CreateForValue(string label, object value, Func<object> get, Action<object> set, out bool byReference)
        {
            byReference = false;

            if (value == null)
                return CreateText(label, () => "Null");

            Type valueType = value.GetType();

            // Note: The value can change type before this view is recreated
            object last = value;
            Func<object> getSameType = () =>
            {
                object current = get();
                if (current?.GetType() == valueType)
                {
                    last = current;
                }

                return last;
            };

            if (TryCreateField(label, valueType, getSameType, set, out VisualElement field))
                return field;

            if (value is IEnumerable)
                return CreateList(label, valueType, getSameType, set == null);

            if (valueType.IsValueType) // SerializeReference doesn't support structs
                return CreateText(label, () => get()?.ToString());

            byReference = true;

            PropertyField propertyField = PropertyWrapper.CreateAsPropertyField(value, false);
            propertyField.label = label;

            if (set == null)
            {
                // Note: A disabled foldout can't be opened, disable only its fields
                propertyField.RegisterCallback<GeometryChangedEvent>(DisableFields);

                void DisableFields(GeometryChangedEvent _)
                {
                    Foldout foldout = propertyField.Q<Foldout>();
                    if (foldout == null)
                        return;

                    foldout.contentContainer.SetEnabled(false);
                    propertyField.UnregisterCallback<GeometryChangedEvent>(DisableFields);
                }
            }

            return propertyField;
        }

        private static VisualElement CreateText(string label, Func<string> getText)
        {
            TextField textField = new(label)
            {
                value = getText()
            };

            textField.AddToClassList(BaseField<object>.alignedFieldUssClassName);
            textField.SetEnabled(false);
            textField.RegisterUpdate(() => textField.value = getText());
            return textField;
        }

        private static Func<object> SafeGet(Func<object> get, Type type)
        {
            object last = type.IsValueType ? Activator.CreateInstance(type) : null;

            return () =>
            {
                try
                {
                    last = get();
                }
                catch (Exception)
                {
                    // Keep the last value
                }

                return last;
            };
        }

        private static bool SameItems(IList a, IList b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (a == null || b == null || a.Count != b.Count)
                return false;

            for (int i = 0; i < a.Count; i++)
            {
                if (!Equals(a[i], b[i]))
                    return false;
            }

            return true;
        }
    }
}
