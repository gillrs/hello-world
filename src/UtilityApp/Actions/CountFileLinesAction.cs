using UtilityApp.Menu;

namespace UtilityApp.Actions;

public sealed class CountFileLinesAction : IMenuAction
{
    public string Title => "Count lines in a file";

    public async Task ExecuteAsync(TextReader input, TextWriter output, CancellationToken cancellationToken)
    {
        output.Write("File path: ");

        // Trim quotes added by Windows "Copy as path".
        var path = input.ReadLine()?.Trim().Trim('"');

        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            output.WriteLine("File not found.");
            return;
        }

        long count = 0;
        await foreach (var _ in File.ReadLinesAsync(path, cancellationToken))
        {
            count++;
        }

        output.WriteLine($"Lines: {count:N0}");
    }
}
