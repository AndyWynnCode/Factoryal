namespace Factoryal;

internal class SolutionFinder
{
    private readonly SolverSettings Settings;
    private int FirstSolutionDepth = -1;

    public SolutionFinder(SolverSettings settings)
    {
        Settings = settings;
        if (Settings.EnableRecursiveAdditiveDecomposition)
            BuildAdditiveLookup();
        else
            AdditiveLookup = [];
    }

    private readonly Dictionary<int, List<Node>> Memo = new();
    private Dictionary<int, List<(int a, int b)>> AdditiveLookup = null!;

    private void BuildAdditiveLookup()
    {
        AdditiveLookup = new Dictionary<int, List<(int a, int b)>>();

        for (var x = 1; x <= Settings.MaxFactor; x++)
        for (var y = x; y <= Settings.MaxFactor; y++) // avoid duplicates
        {
            var sum = x + y;

            if (!AdditiveLookup.TryGetValue(sum, out var list))
            {
                list = [];
                AdditiveLookup[sum] = list;
            }

            list.Add((x, y));
        }
    }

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
        {
            if (main.Leaves.All(v => v <= Settings.MaxFactor))
                yield return main;
            yield break;
        }

        var k = Math.Abs(offset);

        foreach (var off in Decompose(k, 0, Settings.MaxDepth))
        {
            if (!off.Leaves.All(v => v <= Settings.MaxFactor))
                continue;

            if (offset > 0)
            {
                var candidate = new Sub(main, off);
                if (candidate.Leaves.All(v => v <= Settings.MaxFactor))
                    yield return candidate;
            }
            else
            {
                var candidate = new Add(main, off);
                if (candidate.Leaves.All(v => v <= Settings.MaxFactor))
                    yield return candidate;
            }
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
        results.Add(new Leaf(n));
    else
    {
        for (var i = 2; i <= n / 2; i++)
        {
            var j = n / i;
            if (i * j != n) 
                continue; // skip non-factors

            if (i > Settings.MaxFactor && j > Settings.MaxFactor)
                continue;
            
            foreach (var a in Decompose(i, depth + 1, maxDepth))
            foreach (var b in Decompose(j, depth + 1, maxDepth))
            {
                if (a.Leaves.All(v => v <= Settings.MaxFactor) &&
                    b.Leaves.All(v => v <= Settings.MaxFactor))
                {
                    results.Add(new Mul(a, b));
                }
            }
        }

        if (AdditiveLookup.TryGetValue(n, out var pairs))
        {
            foreach (var (aVal, bVal) in pairs)
            {
                if (aVal > Settings.MaxFactor || bVal > Settings.MaxFactor)
                    continue;

                foreach (var aNode in Decompose(aVal, depth + 1, maxDepth))
                foreach (var bNode in Decompose(bVal, depth + 1, maxDepth))
                {
                    if (aNode.Leaves.All(v => v <= Settings.MaxFactor) &&
                        bNode.Leaves.All(v => v <= Settings.MaxFactor))
                    {
                        results.Add(new Add(aNode, bNode));
                    }
                }
            }
        }

        if (results.Count == 0)
            results.Add(new Leaf(n));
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