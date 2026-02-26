namespace Factoryal;

internal abstract class Node
{
    public abstract IEnumerable<int> Leaves { get; }
    public abstract int Ops { get; }
    public abstract int Value { get; }
}

internal class Leaf : Node
{
    private int Val;

    public Leaf(int v)
        => Val = v;

    public override IEnumerable<int> Leaves
        => [Val];

    public override int Ops
        => 0;

    public override int Value
        => Val;
}

internal abstract class BinaryNode : Node
{
    public readonly Node A;
    public readonly Node B;

    protected BinaryNode(Node a, Node b)
        => (A, B) = (a, b);

    public override IEnumerable<int> Leaves
        => A.Leaves.Concat(B.Leaves);

    public override int Ops
        => A.Ops + B.Ops + 1;

    public override int Value
        => A.Value * B.Value;
}

internal sealed class Mul : BinaryNode
{
    public Mul(Node a, Node b) : base(a, b) { }

    public override int Value
        => A.Value * B.Value;
}

internal sealed class Add : BinaryNode
{
    public Add(Node a, Node b) : base(a, b) { }

    public override int Value
        => A.Value + B.Value;
}

internal sealed class Sub : BinaryNode
{
    public Sub(Node a, Node b) : base(a, b) { }

    public override int Value
        => A.Value - B.Value;
}

internal class Solution
{
    public Node Root = null!;
    public double Score;
    public int OperationCount;
    public int[] DistinctLeaves = [];
}

internal static class Program
{
    private const int MaxDepth = 6;
    private const int TopK = 5;

    private static readonly int[] Offsets =
        Enumerable.Range(1, 10)
            .Concat(Enumerable.Range(1, 10).Select(x => x * x))
            .Distinct()
            .OrderBy(x => x)
            .ToArray();

    private static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Enter number (ESC to quit):");

            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Escape)
                return;

            Console.Write(key.KeyChar);
            var input = key.KeyChar + Console.ReadLine()!;

            if (!int.TryParse(input, out var target))
                continue;

            var best = FindBest(target);

            var pageSize = TopK;
            var page = 0;
            var pageCount = (int)Math.Ceiling(best.Count / (double)pageSize);

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Target: {target}\n");
                Console.WriteLine($"{best.Count} solutions found. Page {page + 1} / {pageCount}\n");

                var start = page * pageSize;

                var slice = best
                    .Skip(start)
                    .Take(pageSize)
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
                        Console.WriteLine($"{i++}. {Print(s.Root)}");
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

    private static List<Solution> FindBest(int target)
    {
        var results = new List<Solution>();

        foreach (var k in Offsets)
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

    private static void TryCandidate(int candidate, int offset, int target, List<Solution> results)
    {
        if (candidate <= 1)
            return;

        foreach (var node in Decompose(candidate, 0))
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
                    .ToArray()
            };

            sol.Score = Score(sol);
            results.Add(sol);
        }
    }

    private static IEnumerable<Node> BuildRoot(Node main, int offset)
    {
        if (offset == 0)
            yield return main;

        var k = Math.Abs(offset);

        foreach (var off in Decompose(k, 0))
        {
            yield return offset > 0
                ? new Sub(main, off)
                : new Add(main, off);
        }
    }

    private static readonly Dictionary<int, List<Node>> Memo = new();

    private static IEnumerable<Node> Decompose(int n, int depth)
    {
        if (depth > MaxDepth)
            yield break;

        if (Memo.TryGetValue(n, out var cached))
        {
            foreach (var x in cached)
                yield return x;
            yield break;
        }

        var results = new List<Node>();

        if (n <= 10)
        {
            results.Add(new Leaf(n));
        }
        else
        {
            for (var i = 2; i * i <= n; i++)
            {
                if (n % i != 0)
                    continue;

                foreach (var a in Decompose(i, depth + 1))
                    results.AddRange(Decompose(n / i, depth + 1).Select(b => new Mul(a, b)));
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

    private static string Print(Node n)
    {
        switch (n)
        {
            case Mul:
            {
                var parts = FlattenMul(n)
                    .Select(Print)
                    .ToList();

                return string.Join(" * ", parts);
            }
            case Add a:
                return $"({Print(a.A)} + {Print(a.B)})";
            case Sub s:
                return $"({Print(s.A)} - {Print(s.B)})";
            case Leaf l:
                return l.Value.ToString();
            default:
                return "?";
        }
    }

    private static List<Node> FlattenMul(Node n)
    {
        var list = new List<Node>();

        void Walk(Node x)
        {
            if (x is Mul m)
            {
                Walk(m.A);
                Walk(m.B);
            }
            else
            {
                list.Add(x);
            }
        }

        Walk(n);
        return list;
    }

    private static string CanonicalKey(Node n)
    {
        switch (n)
        {
            case Mul:
            {
                var parts = FlattenMul(n)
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