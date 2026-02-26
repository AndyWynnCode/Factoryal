using System.Diagnostics;

namespace Factoryal;

internal static class Program
{
    private static SolverSettings Settings = new();

    private static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Enter number (ESC to quit, S for settings):");

            var key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.Escape:
                    return;
                case ConsoleKey.S:
                    SolverSettingsMenu.Show(Settings);
                    continue;
            }

            Console.Write(key.KeyChar);
            var input = key.KeyChar + Console.ReadLine()!;

            if (!int.TryParse(input, out var target))
                continue;

            var finder = new SolutionFinder(Settings);
            
            var sw = Stopwatch.StartNew();
            var best = finder.FindBest(target);
            sw.Stop();
            
            var page = 0;
            var pageCount = (int)Math.Ceiling(best.Count / (double)Settings.ResultsPerPage);

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Target: {target}\n");
                Console.WriteLine($"{best.Count} solutions found in {sw.Elapsed}. Page {page + 1} / {pageCount}\n");

                var start = page * Settings.ResultsPerPage;

                var slice = best
                    .Skip(start)
                    .Take(Settings.ResultsPerPage)
                    .ToList();

                if (slice.Count == 0)
                {
                    Console.WriteLine("No solutions on this page.");
                }
                else
                {
                    var i = start + 1;
                    foreach (var s in slice)
                    {
                        Console.WriteLine($"{i++}. {s.Root.Print()}");
                        Console.WriteLine(
                            $"   Ops: {s.OperationCount}, Score: {s.Score:F2}, Distinct: {s.DistinctLeaves.Length} [{
                                string.Join(", ", s.DistinctLeaves)}]\n");
                    }
                }

                Console.WriteLine("PageUp / PageDown to browse, Enter for next number, ESC to quit.");

                key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Escape)
                    return;

                if (key.Key == ConsoleKey.Enter)
                    break;

                if (key.Key == ConsoleKey.PageDown && page < pageCount - 1)
                    page++;

                if (key.Key == ConsoleKey.PageUp && page > 0)
                    page--;
            }
        }
    }
}