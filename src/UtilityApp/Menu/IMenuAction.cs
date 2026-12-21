namespace UtilityApp.Menu;

/// <summary>A single entry on the menu.</summary>
public interface IMenuAction
{
    /// <summary>Text shown on the menu.</summary>
    string Title { get; }

    /// <summary>
    /// Runs the utility. Read and write through <paramref name="input"/> and
    /// <paramref name="output"/>, and honour <paramref name="cancellationToken"/> (Ctrl+C).
    /// </summary>
    Task ExecuteAsync(TextReader input, TextWriter output, CancellationToken cancellationToken);
}
