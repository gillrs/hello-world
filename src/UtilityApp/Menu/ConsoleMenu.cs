namespace UtilityApp.Menu;

/// <summary>Shows a numbered menu and runs the chosen action until the user exits.</summary>
public sealed class ConsoleMenu(
    string title,
    IReadOnlyList<IMenuAction> actions,
    TextReader input,
    TextWriter output)
{
    public async Task RunAsync()
    {
        while (true)
        {
            Render();

            var choice = input.ReadLine();

            // null means the input stream has closed, e.g. the end of piped input.
            if (choice is null || choice.Trim() == "0")
            {
                return;
            }

            if (int.TryParse(choice, out var number) && number >= 1 && number <= actions.Count)
            {
                await ExecuteAsync(actions[number - 1]);
            }
            else
            {
                output.WriteLine($"Invalid choice. Enter a number from 0 to {actions.Count}.");
            }
        }
    }

    private void Render()
    {
        output.WriteLine();
        output.WriteLine($"=== {title} ===");

        for (var i = 0; i < actions.Count; i++)
        {
            output.WriteLine($"{i + 1}. {actions[i].Title}");
        }

        output.WriteLine("0. Exit");
        output.Write("Select an option: ");
    }

    // A failed or cancelled action returns to the menu rather than ending the app.
    private async Task ExecuteAsync(IMenuAction action)
    {
        using var cancellation = new CancellationTokenSource();

        void OnCancelKeyPress(object? sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            cancellation.Cancel();
        }

        Console.CancelKeyPress += OnCancelKeyPress;

        try
        {
            output.WriteLine();
            await action.ExecuteAsync(input, output, cancellation.Token);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            output.WriteLine("Cancelled.");
        }
        catch (Exception ex)
        {
            output.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.CancelKeyPress -= OnCancelKeyPress;
        }
    }
}
