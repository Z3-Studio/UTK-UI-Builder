using System.Collections.Generic;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="OnValueChangedAttributeDrawer"/>
    /// </summary>
    public class OnValueChangedPreview
    {
        [OnValueChanged(nameof(UpdateDouble))]
        public int number;
        [ReadOnly]
        public int doubleNumber;

        [OnValueChanged(nameof(UpdateCount))]
        public List<string> list = new();
        [ReadOnly]
        public int count;

        private void UpdateDouble() => doubleNumber = number * 2;
        private void UpdateCount() => count = list.Count;
    }
}
