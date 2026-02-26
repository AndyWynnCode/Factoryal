namespace Factoryal;

internal class SolutionFinder
{
    private SolverSettings Settings;
    private int FirstSolutionDepth = -1;

    public SolutionFinder(SolverSettings settings)
        => Settings = settings;

    private readonly Dictionary<int, List<Node>> Memo = new();

    public List<Solution> FindBest(int target)
    {
        var results = new List<Solution>();

        foreach (var k in Settings.Offsets)
        {
            TryCandidate(target + k, +k, target, results);
            TryCandidate(target - k, -k, target, results);
        }

        return results
            .GroupBy(s => CanonicalKey(s.Root))
            .Select(g => g.First())
            .OrderBy(s => s.Score)
            .ThenBy(s => s.OperationCount)
            .ToList();
    }

    private void TryCandidate(int candidate, int offset, int target, List<Solution> results)
    {
        if (candidate <= 1)
            return;
        var currentMaxDepth = FirstSolutionDepth < 0
            ? Settings.MaxDepth
            : FirstSolutionDepth + Settings.MaxDepthAfterSuccess;

        foreach (var node in Decompose(candidate, 0, currentMaxDepth))
        foreach (var root in BuildRoot(node, offset))
        {
            if (root.Value != target)
                continue;

            var sol = new Solution
            {
                Root = root,
                OperationCount = root.Ops,
                DistinctLeaves = root.Leaves
                    .GroupBy(x => x)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .ToArray(),
            };

            if (FirstSolutionDepth < 0)
                FirstSolutionDepth = sol.Root.GetDepth();

            sol.Score = Score(sol);
            results.Add(sol);
        }
    }

    private IEnumerable<Node> BuildRoot(Node main, int offset)
    {
        if (offset == 0)
            yield return main;

        var k = Math.Abs(offset);

        foreach (var off in Decompose(k, 0,Settings.MaxDepth))
        {
            yield return offset > 0
                ? new Sub(main, off)
                : new Add(main, off);
        }
    }

    private IEnumerable<Node> Decompose(int n, int depth, int maxDepth)
    {
        if (depth > maxDepth)
            yield break;

        if (Memo.TryGetValue(n, out var cached))
        {
            foreach (var x in cached)
                yield return x;
            yield break;
        }

        var results = new List<Node>();

        if (n <= Settings.MaxFactor)
        {
            results.Add(new Leaf(n));
        }
        else
        {
            for (var i = 2; i * i <= n; i++)
            {
                if (n % i != 0)
                    continue;

                foreach (var a in Decompose(i, depth + 1, maxDepth))
                    results.AddRange(Decompose(n / i, depth + 1, maxDepth).Select(b => new Mul(a, b)));
            }
        }

        Memo[n] = results;

        foreach (var r in results)
            yield return r;
    }

    private static double Score(Solution s)
    {
        var leaves = s.Root.Leaves.ToList();

        var ops = s.OperationCount;
        var distinct = leaves.Distinct().Count();

        var mean = leaves.Average();
        var variance = leaves.Select(x => Math.Pow(x - mean, 2)).Average();

        var maxCount = leaves
            .GroupBy(x => x)
            .Max(g => g.Count());

        return ops * 1000
               + distinct * 50
               - maxCount * 20
               + variance;
    }

    private static string CanonicalKey(Node n)
    {
        switch (n)
        {
            case Mul:
            {
                var parts = n.FlattenMul()
                    .Select(CanonicalKey)
                    .OrderBy(x => x)
                    .ToList();
                return string.Join("*", parts);
            }
            case Add a:
            {
                var x = CanonicalKey(a.A);
                var y = CanonicalKey(a.B);
                return string.CompareOrdinal(x, y) < 0 ? $"{x}+{y}" : $"{y}+{x}";
            }
            case Sub s:
                return $"{CanonicalKey(s.A)}-{CanonicalKey(s.B)}";
            case Leaf l:
                return l.Value.ToString();
            default:
                return "?";
        }
    }
}