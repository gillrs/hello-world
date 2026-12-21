using UtilityApp.Actions;
using UtilityApp.Menu;

// Register new utilities here; menu numbers follow this order.
IMenuAction[] actions =
[
    new SystemInfoAction(),
    new CountFileLinesAction(),
];

var menu = new ConsoleMenu("Utility App", actions, Console.In, Console.Out);
await menu.RunAsync();
