using UnityEngine;
using UnityEngine.UIElements;

namespace Z3.UIBuilder
{
    /// <summary> Text beside the input of a field. Ex: unit, currency </summary>
    public class InputLabelView : Label
    {
        public InputLabelView(string text) : base(text)
        {
            style.unityTextAlign = TextAnchor.MiddleLeft;
            style.color = new Color(.5f, .5f, .5f);
            style.flexShrink = 0f;
            style.marginLeft = 2f;
            style.marginRight = 2f;
        }
    }
}
