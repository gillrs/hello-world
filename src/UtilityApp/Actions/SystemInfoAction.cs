using System.Runtime.InteropServices;
using UtilityApp.Menu;

namespace UtilityApp.Actions;

public sealed class SystemInfoAction : IMenuAction
{
    public string Title => "Show system information";

    public Task ExecuteAsync(TextReader input, TextWriter output, CancellationToken cancellationToken)
    {
        output.WriteLine($"Machine : {Environment.MachineName}");
        output.WriteLine($"OS      : {RuntimeInformation.OSDescription}");
        output.WriteLine($"Runtime : {RuntimeInformation.FrameworkDescription}");
        return Task.CompletedTask;
    }
}
