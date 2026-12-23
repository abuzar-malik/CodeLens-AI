namespace CodeLensAI.Analyzers.Common;

public static class SourceSnippetHelper
{
    public static string ExtractLines(string sourceCode, int lineStart, int lineEnd)
    {
        if (string.IsNullOrEmpty(sourceCode))
        {
            return string.Empty;
        }

        var lines = sourceCode.Replace("\r\n", "\n").Split('\n');
        var startIdx = Math.Clamp(lineStart - 1, 0, lines.Length - 1);
        var endIdx = Math.Clamp(lineEnd - 1, startIdx, lines.Length - 1);

        var slice = lines[startIdx..(endIdx + 1)];
        return string.Join(Environment.NewLine, slice).TrimEnd();
    }
}
