using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TextTools;

// Завдання 2. Створіть DLL зі статичними методами для перевірки паліндрома,
// підрахунку речень і перевороту рядка. Підключіть її й перевірте методи.
public static class TextOperations
{
    public static bool IsPalindrome(string text)
    {
        var normalized = string.Concat(text.Normalize().EnumerateRunes()
            .Where(Rune.IsLetterOrDigit).Select(rune => Rune.ToUpperInvariant(rune).ToString()));
        return normalized.Length > 0 && normalized == Reverse(normalized);
    }

    public static int CountSentences(string text)
    {
        var parts = Regex.Split(text, @"[!?…]+|(?<!\d)\.+|\.+(?!\d)");
        return parts.Count(part => part.EnumerateRunes().Any(Rune.IsLetterOrDigit));
    }

    public static string Reverse(string text)
    {
        var elements = StringInfo.GetTextElementEnumerator(text);
        var reversed = new Stack<string>();
        while (elements.MoveNext())
            reversed.Push(elements.GetTextElement());
        return string.Concat(reversed);
    }
}
