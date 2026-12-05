using System;
using System.Linq;
using UnityEngine.UIElements;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder
{
    /// <summary> Enum as a row of buttons. [Flags] selects many </summary>
    public class EnumToggleView : ToggleButtonGroup
    {
        private readonly int[] values;

        public int EnumValue
        {
            get
            {
                int enumValue = 0;

                for (int i = 0; i < values.Length; i++)
                {
                    if (value[i])
                    {
                        enumValue = isMultipleSelection ? enumValue | values[i] : values[i];
                    }
                }

                return enumValue;
            }
            set => this.value = ToState(value);
        }

        public EnumToggleView(string label, Type enumType) : base(label)
        {
            bool flags = enumType.IsDefined(typeof(FlagsAttribute), false);
            isMultipleSelection = flags;
            allowEmptySelection = flags;
            AddToClassList(alignedFieldUssClassName);

            // Note: Flags combinations, like None and Everything, are the sum of the single bits
            values = Enum.GetValues(enumType)
                .Cast<object>()
                .Select(value => Convert.ToInt32(value))
                .Where(value => !flags || IsSingleBit(value))
                .Distinct()
                .ToArray();

            foreach (int enumValue in values)
            {
                Add(new Button { text = Enum.ToObject(enumType, enumValue).ToString().ToNiceString() });
            }
        }

        public void SetEnumValueWithoutNotify(int enumValue) => SetValueWithoutNotify(ToState(enumValue));

        private ToggleButtonGroupState ToState(int enumValue)
        {
            ToggleButtonGroupState state = new(0, values.Length);

            for (int i = 0; i < values.Length; i++)
            {
                state[i] = isMultipleSelection ? (enumValue & values[i]) == values[i] : enumValue == values[i];
            }

            return state;
        }

        private static bool IsSingleBit(int value) => value != 0 && (value & (value - 1)) == 0;
    }
}
