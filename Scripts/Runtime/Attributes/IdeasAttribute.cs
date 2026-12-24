using System;

namespace Z3.UIBuilder.Core
{
    // It will avoid the creation of Z3PropertyDrawer, you can use VisualElement Directly. Maybe will be necessary to auto generate code
    public sealed class VisualElementAttribute : Attribute { } // OR BASE CLASS

    public sealed class UIElementClass : Attribute { }// RequireComponent
    public sealed class VisualTreeAttribute : Attribute { } // Path to find easily. Inspector parameters (DrawBefore, after, bind). Serialize field avalaible
    public sealed class DictionaryDrawerAttribute : Attribute { }// High priorirt
    public sealed class AbstractObjectAttribute : Attribute { } // Params -> valid rypes + dorpdown

    public sealed class InlineEditorAttribute : Attribute { } // Scriptable Object vs other objects. Note: AttributeApplier.ProcessAttributes must skip nested InspectorElements first

    public sealed class TableMatrixAttribute : Attribute { }

    // DisplayAllFields = Show properties and private fields

    public sealed class TabAttribute : Attribute { } // low priority

    public sealed class TableTreeAttribute : Attribute { }
    public sealed class TableListAttribute : Attribute { } // By default all fields are Column. Note: Check how search workds
    public sealed class ColumnAttribute : Attribute { } // Used to combine to items in same Column and change width
    public sealed class RowAttribute : Attribute { }
}