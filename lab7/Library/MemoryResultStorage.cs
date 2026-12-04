namespace Library;

public class MemoryResultStorage : IResultStorage
{
    private readonly List<CalculationResult> _results =
        new List<CalculationResult>();

    public IReadOnlyList<CalculationResult> Results
    {
        get { return _results; }
    }

    public void Save(CalculationResult result)
    {
        if (result == null)
        {
            throw new ArgumentNullException(
                nameof(result));
        }

        _results.Add(result);
    }
}