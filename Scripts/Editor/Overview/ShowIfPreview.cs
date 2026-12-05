using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="ShowIfAttributeDrawer"/>
    /// </summary>
    public class ShowIfPreview
    {
        public enum Mode { A, B }

        public bool show = true;
        [ShowIf(nameof(show))]
        public string shownByBool;

        public Mode mode;
        [ShowIf(nameof(mode), Mode.B)]
        public string shownByEnum;

        public GameObject reference;
        [ShowIf(nameof(reference))]
        public string shownByReference;

        public int number;
        [ShowIf(nameof(IsEven))]
        public string shownByMethod;

        private bool IsEven() => number % 2 == 0;
    }
}
