namespace Library;

public class CalculationResult(
    TrigFunction function,
    double angle,
    AngleUnit unit,
    double epsilon,
    double value)
{
    public TrigFunction Function { get; } = function;

    public double Angle { get; } = angle;

    public AngleUnit Unit { get; } = unit;

    public double Epsilon { get; } = epsilon;

    public double Value { get; } = value;

    public DateTime Date { get; } = DateTime.Now;

    public override string ToString()
    {
        return $"{Date:yyyy-MM-dd HH:mm:ss}; {Function}; angle={Angle}; unit={Unit}; eps={Epsilon}; result={Value}";
    }
}