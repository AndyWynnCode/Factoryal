namespace Factoryal;

internal class SolverSettings
{
    public SolverSettings()
    {
        SetOffsets();
    }

    public int ResultsPerPage { get; set; } = 5;
    public int MaxDepth { get; set; } = 8;
    public int MaxDepthAfterSuccess { get; set; } = 2; // can override MaxDepth.
                                                       // Is added to the success depth, so if that success happens at the max depth,
                                                       // it will be at the max depth + MaxDepthAfterSuccess.

    public int MaxFactor
    {
        get;
        set
        {
            value = Math.Max(4, Math.Min(value, 100));
            field = value;
            SetOffsets();
        }
    } = 10;

    public bool EnableReuseBias { get; set; } = true; // whether to weight repeated leaves
    public bool ShowVariance { get; set; } = true; // include variance in score display
    public bool AllowSettingExpansionWhenZeroResults { get; set; } = true;
    public bool EnableRecursiveAdditiveDecomposition { get; set; } = true; // whether to try and decompose factors into simple additions (e.g. 11 = (6+5))

    public int[] Offsets { get; private set; } = [];

    private void SetOffsets()
        => Offsets =
            Enumerable.Range(1, MaxFactor)
                .Concat(Enumerable.Range(1, MaxFactor).Select(x => x * x))
                .Distinct()
                .OrderBy(x => x)
                .ToArray();
}