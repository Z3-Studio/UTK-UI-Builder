using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.UIElements;
using Z3.UIBuilder.Editor.ExtensionMethods;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public interface IBaseFieldReader : IDisposable
    {
        event Action OnValueChangedAfterBlur;
        event Action OnValueChange;

        public bool TwoWay { get; }
        object Value { get; }
        BindableElement VisualElement { get; }

        void SetValue(object value);
        void CreateGetSet(Func<object> get, Action<object> set);
        void Bind(object target, PropertyInfo memberInfo);
        void Bind(object target, FieldInfo memberInfo);

        void SetLabel(string label);
    }

    public class BaseFieldReader<T> : IBaseFieldReader
    {
        public Func<object> getValue;
        public object Value => getValue();
        public BindableElement VisualElement { get; }
        public bool TwoWay => field != null;
        public event Action OnValueChangedAfterBlur;
        public event Action OnValueChange;

        private readonly BaseField<T> field;
        private readonly Func<object, object> toField;
        private readonly Func<T, object> fromField;
        private readonly EventCallback<ChangeEvent<T>> eventCallback;
        private readonly EventCallback<BlurEvent> blur;

        private bool dirty;

        public BaseFieldReader(BindableElement visualElement)
        {
            VisualElement = visualElement;
        }

        public BaseFieldReader(SerializedProperty property)
        {
            field.BindProperty(property);
        }

        public BaseFieldReader(BaseField<T> baseField) : this(baseField, value => value, value => value) { }

        /// <summary> Field that edits a type different from the value. Ex: LayerMaskField edits an int </summary>
        public BaseFieldReader(BaseField<T> baseField, Func<object, object> toField, Func<T, object> fromField)
        {
            VisualElement = baseField;
            field = baseField;
            this.toField = toField;
            this.fromField = fromField;
            getValue = () => fromField(field.value);

            eventCallback = _ =>
            {
                OnValueChange?.Invoke();
                dirty = true;
            };

            blur = _ =>
            {
                // Maybe check if the original value is different before call
                if (!dirty)
                    return;

                dirty = false;
                OnValueChangedAfterBlur?.Invoke();
            };
            
            field.RegisterValueChangedCallback(eventCallback);
            field.RegisterCallback(blur);
        }

        public void SetValue(object value)
        {
            field.value = (T)toField(value);
        }

        public void SetLabel(string label)
        {
            if (!TwoWay)
                return;

            field.label = label;
        }

        public void Bind(object target, PropertyInfo propertyInfo)
        {
            Bind(propertyInfo.Name, () => propertyInfo.GetValue(target), value => propertyInfo.SetValue(target, value));
        }

        public void Bind(object target, FieldInfo fieldInfo)
        {
            Bind(fieldInfo.Name, () => fieldInfo.GetValue(target), value => fieldInfo.SetValue(target, value));
        }

        private void Bind(string name, Func<object> get, Action<object> set)
        {
            if (!TwoWay)
                return;

            field.name = name;
            field.label = name.GetNiceString();

            // Value type not created yet. Ex: new variable
            if (get() == null && typeof(T).IsValueType)
            {
                Write(set, default);
            }

            object value = get();
            object fieldValue = toField(value);

            // Wrong type: keep the data
            if (fieldValue != null && fieldValue is not T)
            {
                field.SetEnabled(false);
                field.tooltip = $"Expected {typeof(T).Name}, found {value.GetType().Name}";
                return;
            }

            field.value = (T)fieldValue;
            field.RegisterChanges<BaseField<T>, T>(() => Read(get), newValue => Write(set, newValue));
        }

        public void CreateGetSet(Func<object> get, Action<object> set)
        {
            if (!TwoWay)
                return;

            field.value = Read(get);

            field.RegisterValueChangedCallback(e =>
            {
                Write(set, field.value);
            });

            field.RegisterUpdate(() =>
            {
                T value = Read(get);
                if (!EqualityComparer<T>.Default.Equals(value, field.value))
                {
                    field.value = value;
                }
            });
        }

        private T Read(Func<object> get)
        {
            object value = get();
            return (T)toField(value);
        }

        private void Write(Action<object> set, T fieldValue)
        {
            object value = fromField(fieldValue);
            set(value);
        }

        public void Dispose()
        {
            if (eventCallback == null)
                return;

            field.UnregisterCallback(eventCallback);
            field.UnregisterCallback(blur);
        }
    }
}