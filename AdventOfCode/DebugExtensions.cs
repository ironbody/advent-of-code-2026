using System.Collections;
using System.Runtime.CompilerServices;

static class DebugExtensions
{
    public static T Dump<T>(this T source, string label = "") where T : IEnumerable
    {
        Console.WriteLine($"{label}{Format(source)}");
        return source;
    }

    private static string Format(object? value) => value switch
    {
        null => "null",
        string s => s,
        IDictionary d => $"{{{string.Join(", ", d.Keys.Cast<object>().Select(k => $"{Format(k)}: {Format(d[k])}"))}}}",
        ITuple t => $"({string.Join(", ", Enumerable.Range(0, t.Length).Select(i => Format(t[i])))})",
        IEnumerable e => $"[{string.Join(", ", e.Cast<object?>().Select(Format))}]",
        _ => value.ToString() ?? "",
    };
}
