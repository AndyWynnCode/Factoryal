namespace Factoryal;

internal static class SolverSettingsMenu
{
    internal static void Show(SolverSettings settings)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Solver settings ===\n");
            Console.WriteLine($"1. Results per page: {settings.ResultsPerPage}");
            Console.WriteLine($"2. Search Depth: {settings.MaxDepth}");
            Console.WriteLine($"3. Search Depth after success: {settings.MaxDepthAfterSuccess}");
            Console.WriteLine($"4. Maximum Factor: {settings.MaxFactor}");
            Console.WriteLine($"5. Enable reuse bias: {(settings.EnableReuseBias ? "Yes" : "No")}");
            Console.WriteLine($"6. Show variance in score: {(settings.ShowVariance ? "Yes" : "No")}");
            Console.WriteLine(
                $"7. Allow settings to be expanded when otherwise they would give no results: {
                    (settings.AllowSettingExpansionWhenZeroResults ? "Yes" : "No")}");
            Console.WriteLine(
                $"8. Allow Recursive Additive Decomposition (e.g. 11 = (6+5)): {
                    (settings.AllowSettingExpansionWhenZeroResults ? "Yes" : "No")}");
            Console.WriteLine("0. Back to main menu");

            Console.Write("\nSelect option to change: ");
            var key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.D0)
                return;

            Console.WriteLine();
            switch (key)
            {
                case ConsoleKey.D1:
                    settings.ResultsPerPage = ReadInt("Results per page", settings.ResultsPerPage);
                    break;
                case ConsoleKey.D2:
                    settings.MaxDepth = ReadInt("Search Depth", settings.MaxDepth);
                    break;
                case ConsoleKey.D3:
                    settings.MaxDepthAfterSuccess = ReadInt(
                        "Search Depth after success", settings.MaxDepthAfterSuccess);
                    break;
                case ConsoleKey.D4:
                    settings.MaxFactor = ReadInt("Maximum Factor", settings.MaxFactor);
                    break;
                case ConsoleKey.D5:
                    settings.EnableReuseBias = !settings.EnableReuseBias;
                    break;
                case ConsoleKey.D6:
                    settings.ShowVariance = !settings.ShowVariance;
                    break;
                case ConsoleKey.D7:
                    settings.AllowSettingExpansionWhenZeroResults = !settings.AllowSettingExpansionWhenZeroResults;
                    break;
                case ConsoleKey.D8:
                    settings.EnableRecursiveAdditiveDecomposition = !settings.EnableRecursiveAdditiveDecomposition;
                    break;
            }
        }
    }

    private static int ReadInt(string prompt, int current)
    {
        Console.Write($"{prompt} (current: {current}): ");
        var line = Console.ReadLine();
        return int.TryParse(line, out var val)
            ? val
            : current;
    }
}