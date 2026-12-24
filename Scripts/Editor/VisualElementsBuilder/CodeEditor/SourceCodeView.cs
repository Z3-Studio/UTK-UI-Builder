using System;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;
using Z3.Utils.ExtensionMethods;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Editor
{
    /// <summary> Source file of a type, highlighted like Visual Studio </summary>
    [NoAutoStaticsCleanup]
    public class SourceCodeView : Foldout
    {
        private const string MonospaceFontPath = "Fonts/RobotoMono/RobotoMono-Regular.ttf";
        private static readonly Color LineNumberColor = new Color32(43, 145, 175, 255);

        private static FontAsset codeFont;

        public SourceCodeView(Type type)
        {
            text = "Source Code";
            style.marginTop = 10f;

            MonoScript script = MonoScriptView.FindScript(type);

            if (script == null)
            {
                Label error = new($"Source file of {type.Name} not found");
                Add(error);
                return;
            }

            string code = script.text;

            // Toolbar
            VisualElement toolbar = new()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginBottom = 2f,
                }
            };
            Add(toolbar);

            string assetPath = AssetDatabase.GetAssetPath(script);
            Label path = new(assetPath)
            {
                tooltip = "Ping in the Project window",
                style =
                {
                    flexGrow = 1f,
                    unityTextAlign = TextAnchor.MiddleLeft,
                    color = Color.gray,
                }
            };
       
            path.RegisterCallback<ClickEvent>(_ => EditorGUIUtility.PingObject(script));
            toolbar.Add(path);

            Button openBtn = new(() => AssetDatabase.OpenAsset(script)) { text = "Open" };
            Button copyBtn = new(() => EditorGUIUtility.systemCopyBuffer = code) { text = "Copy" };
            toolbar.Add(openBtn);
            toolbar.Add(copyBtn);

            // Code
            ScrollView scrollView = new(ScrollViewMode.Horizontal)
            {
                style =
                {
                    backgroundColor = new Color(.118f, .118f, .118f),
                    whiteSpace = WhiteSpace.NoWrap,

                }
            };
            scrollView.style.SetPadding(6f);
            scrollView.style.SetBorderRadius(3f);

            Add(scrollView);

            // Note: Own font asset, the one shared by the editor (FontDefinition.FromFont) can draw scrambled letters
            if (codeFont == null)
            {
                Font font = (Font)EditorGUIUtility.LoadRequired(MonospaceFontPath);
                codeFont = FontAsset.CreateFontAsset(font);
                codeFont.hideFlags = HideFlags.DontSave;

                // DontSave objects survive the reload, but the static reference doesn't
                AssemblyReloadEvents.beforeAssemblyReload += () => Object.DestroyImmediate(codeFont);
            }

            // Inherited by the label of each span
            scrollView.style.unityFontDefinition = FontDefinition.FromSDFFont(codeFont);

            // Note: The content of a horizontal ScrollView is a row, the lines need their own column
            VisualElement lines = new();
            scrollView.Add(lines);

            // Note: One label per span, without rich text. The code as one rich text label made the TextCore parser throw IndexOutOfRangeException
            string normalized = code.Replace("\r\n", "\n").TrimEnd();
            int digits = normalized.Split('\n').Length.ToString().Length;
            int lineNumber = 1;
            VisualElement line = AddLine(lines, lineNumber, digits);

            foreach (CodeSpan span in CSharpHighlighter.Highlight(normalized))
            {
                string[] parts = span.Text.Split('\n');

                for (int i = 0; i < parts.Length; i++)
                {
                    if (i > 0)
                    {
                        lineNumber++;
                        line = AddLine(lines, lineNumber, digits);
                    }

                    if (parts[i].Length > 0)
                    {
                        Label textLabel = CreateText(parts[i], span.Color);
                        line.Add(textLabel);
                    }
                }
            }
        }

        private static VisualElement AddLine(VisualElement parent, int number, int digits)
        {
            VisualElement line = new();
            line.style.flexDirection = FlexDirection.Row;
            string numberString = number.ToString().PadLeft(digits) + "   ";
            Label textLabel = CreateText(numberString, LineNumberColor);
            line.Add(textLabel);
            parent.Add(line);
            return line;
        }

        private static Label CreateText(string text, Color color)
        {
            // Note: Non-breaking spaces, so the label never collapses the indentation
            string displayText = text.Replace("\t", "    ").Replace(' ', ' ');

            Label label = new(displayText)
            {
                enableRichText = false,
                style =
                {
                    color = color,
                }
            };
            label.style.SetPadding(0f);
            label.style.SetMargin(0f);

            return label;
        }
    }
}
