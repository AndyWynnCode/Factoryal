namespace Factoryal;

internal static class Extensions
{
    internal static string Print(this Node n)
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
    internal static List<Node> FlattenMul(this Node n)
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
    internal static int GetDepth(this Node n)
        => n switch
        {
            Leaf => 1,
            BinaryNode b => 1 + Math.Max(GetDepth(b.A), GetDepth(b.B)),
            _ => 1,
        };
}