static class DebugExtensions
{
    public static T Dump<T>(this T source, string label = "") where T : System.Collections.IEnumerable
    {
        Console.WriteLine($"{label}[{string.Join(", ", source.Cast<object>())}]");
        return source;
    }
}