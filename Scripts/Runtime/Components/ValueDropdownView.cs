using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Z3.UIBuilder
{
    /// <summary> Dropdown of any objects, shown by ToString </summary>
    public class ValueDropdownView : DropdownField
    {
        private readonly List<object> values = new();
        private readonly Func<IEnumerable> getValues;
        private readonly Func<object> get;

        public ValueDropdownView(string label, Func<IEnumerable> getValues, Func<object> get, Action<object> set) : base(label)
        {
            this.getValues = getValues;
            this.get = get;
            AddToClassList(alignedFieldUssClassName);

            this.RegisterValueChangedCallback(_ =>
            {
                if (index >= 0)
                {
                    set(values[index]);
                }
            });

            Refresh();
        }

        /// <summary> Reads the values and the selected one again. Ex: after an undo </summary>
        public void Refresh()
        {
            values.Clear();
            values.AddRange(getValues()?.Cast<object>() ?? Enumerable.Empty<object>());

            choices = values.Select(ToText).ToList();
            SetValueWithoutNotify(ToText(get()));
        }

        private static string ToText(object value) => value?.ToString() ?? "Null";
    }
}
