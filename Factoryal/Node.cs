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