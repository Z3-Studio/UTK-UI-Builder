using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Z3.UIBuilder.Editor
{
    public readonly struct CodeSpan
    {
        public string Text { get; }
        public Color Color { get; }

        public CodeSpan(string text, Color color)
        {
            Text = text;
            Color = color;
        }
    }

    /// <summary> Splits C# into spans with the Visual Studio dark colors. Types are guessed by their position, not resolved </summary>
    [NoAutoStaticsCleanup]
    public static class CSharpHighlighter
    {
        private static readonly Color TextColor = new Color32(220, 220, 220, 255);
        private static readonly Color KeywordColor = new Color32(86, 156, 214, 255);
        private static readonly Color ControlColor = new Color32(216, 160, 223, 255);
        private static readonly Color TypeColor = new Color32(78, 201, 176, 255);
        private static readonly Color MethodColor = new Color32(220, 220, 170, 255);
        private static readonly Color StringColor = new Color32(214, 157, 133, 255);
        private static readonly Color NumberColor = new Color32(181, 206, 168, 255);
        private static readonly Color CommentColor = new Color32(87, 166, 74, 255);

        private static readonly HashSet<string> Keywords = new()
        {
            "abstract", "as", "async", "await", "base", "bool", "byte", "char", "class", "const", "decimal", "delegate", "double", "enum", "event",
            "explicit", "extern", "false", "fixed", "float", "get", "implicit", "init", "int", "interface", "internal", "is", "lock", "long", "nameof",
            "namespace", "new", "null", "object", "operator", "out", "override", "params", "partial", "private", "protected", "public", "readonly",
            "record", "ref", "sbyte", "sealed", "set", "short", "sizeof", "static", "string", "struct", "this", "true", "typeof", "uint", "ulong",
            "unchecked", "unsafe", "ushort", "using", "var", "virtual", "void", "volatile", "where"
        };

        private static readonly HashSet<string> ControlKeywords = new()
        {
            "break", "case", "catch", "continue", "default", "do", "else", "finally", "for", "foreach", "goto", "if", "in", "return", "switch",
            "throw", "try", "while", "yield"
        };

        // Words followed by a type. Ex: new Foo(), class Foo
        private static readonly HashSet<string> TypePrefixes = new() { "new", "class", "struct", "enum", "interface", "record", "is", "as", "where" };

        private static readonly string[] TypeDeclarations = { "class ", "struct ", "interface ", "record " };

        // Note: The first group that matches wins, so the words inside comments and strings are never words
        private static readonly Regex Tokens = new(
            @"(?<comment>//.*|/\*[\s\S]*?\*/)" +
            @"|(?<string>\$?@""(?:[^""]|"""")*""|\$?""(?:\\.|[^""\\\n])*""|'(?:\\.|[^'\\\n])+')" +
            @"|(?<number>\b\d+(?:\.\d+)?[fFdDmMlLuU]?\b)" +
            @"|(?<word>\b[A-Za-z_]\w*\b)",
            RegexOptions.Compiled);

        /// <summary> A span can hold many lines. Ex: block comments </summary>
        public static List<CodeSpan> Highlight(string code)
        {
            List<CodeSpan> spans = new();
            string previousWord = null;
            int index = 0;

            foreach (Match match in Tokens.Matches(code))
            {
                string gap = code.Substring(index, match.Index - index);
                Add(spans, gap, TextColor);

                Color color = match.Groups["comment"].Success ? CommentColor
                    : match.Groups["string"].Success ? StringColor
                    : match.Groups["number"].Success ? NumberColor
                    : GetWordColor(code, match, previousWord, gap.Trim());

                Add(spans, match.Value, color);

                if (match.Groups["word"].Success)
                {
                    previousWord = match.Value;
                }

                index = match.Index + match.Length;
            }

            Add(spans, code.Substring(index), TextColor);
            return spans;
        }

        private static Color GetWordColor(string code, Match match, string previousWord, string before)
        {
            string word = match.Value;

            if (ControlKeywords.Contains(word))
                return ControlColor;

            if (Keywords.Contains(word))
                return KeywordColor;

            if (!char.IsUpper(word[0]))
                return TextColor;

            int end = match.Index + match.Length;
            int next = SkipSpaces(code, end);
            char nextChar = next < code.Length ? code[next] : '\0';

            // Ex: new Foo(), typeof(Foo), List<Foo>
            if ((before.Length == 0 && TypePrefixes.Contains(previousWord)) || (before == "(" && previousWord == "typeof") || before.EndsWith("<"))
                return TypeColor;

            // Ex: [Foo, Bar(1)], [field: Foo], class A : Foo, IBar
            if ((before.EndsWith("[") || before.EndsWith(",") || before.EndsWith(":")) && (IsAttributeLine(code, match.Index) || IsTypeDeclarationLine(code, match.Index)))
                return TypeColor;

            // Ex: List<int> field, but obj.Create<Foo>()
            if (nextChar == '<')
                return before.EndsWith(".") ? MethodColor : TypeColor;

            // Ex: Foo field, Foo[] field, Foo? field
            if (IsFollowedByName(code, end))
                return TypeColor;

            if (nextChar == '(')
                return MethodColor;

            // Ex: Debug.Log()
            if (nextChar == '.' && IsMethodCall(code, next + 1))
                return TypeColor;

            return TextColor;
        }

        private static bool IsFollowedByName(string code, int index)
        {
            if (index < code.Length && code[index] == '?')
            {
                index++;
            }

            while (index + 1 < code.Length && code[index] == '[' && code[index + 1] == ']')
            {
                index += 2;
            }

            int start = SkipSpaces(code, index);
            string name = ReadWord(code, start);

            // Note: Ex: "Foo is Bar" isn't a declaration
            return start > index && name.Length > 0 && !char.IsDigit(name[0]) && !Keywords.Contains(name) && !ControlKeywords.Contains(name);
        }

        private static bool IsMethodCall(string code, int index)
        {
            string name = ReadWord(code, index);
            int next = index + name.Length;
            return name.Length > 0 && char.IsUpper(name[0]) && next < code.Length && (code[next] == '(' || code[next] == '<');
        }

        private static bool IsAttributeLine(string code, int index)
        {
            int first = SkipSpaces(code, LineStart(code, index));
            return first < code.Length && code[first] == '[';
        }

        private static bool IsTypeDeclarationLine(string code, int index)
        {
            int lineStart = LineStart(code, index);

            foreach (string declaration in TypeDeclarations)
            {
                if (code.IndexOf(declaration, lineStart, index - lineStart, StringComparison.Ordinal) >= 0)
                    return true;
            }

            return false;
        }

        private static int LineStart(string code, int index) => index == 0 ? 0 : code.LastIndexOf('\n', index - 1) + 1;

        private static int SkipSpaces(string code, int index)
        {
            while (index < code.Length && (code[index] == ' ' || code[index] == '\t'))
            {
                index++;
            }

            return index;
        }

        private static string ReadWord(string code, int index)
        {
            int end = index;

            while (end < code.Length && (char.IsLetterOrDigit(code[end]) || code[end] == '_'))
            {
                end++;
            }

            return code.Substring(index, end - index);
        }

        // Note: Neighbors with the same color are merged, so fewer labels are drawn
        private static void Add(List<CodeSpan> spans, string text, Color color)
        {
            if (text.Length == 0)
                return;

            int last = spans.Count - 1;

            if (last >= 0 && spans[last].Color == color)
            {
                spans[last] = new(spans[last].Text + text, color);
                return;
            }

            spans.Add(new(text, color));
        }
    }
}
