using System;
using UnityEngine.UIElements;

namespace Z3.UIBuilder
{
    public class InlineButtonView : Button
    {
        public InlineButtonView(string text, Action onClick) : base(onClick)
        {
            this.text = text;
            style.flexShrink = 0f;
            style.marginRight = 0f;
        }
    }
}
