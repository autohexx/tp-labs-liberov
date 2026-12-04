namespace Library;

public class CalculationService
{
    private readonly TrigonometryCalculator _calculator;
    private readonly IResultStorage _storage;

    public CalculationService(
        TrigonometryCalculator calculator,
        IResultStorage storage)
    {
        _calculator = calculator ??
            throw new ArgumentNullException(
                nameof(calculator));

        _storage = storage ??
            throw new ArgumentNullException(
                nameof(storage));
    }

    public CalculationResult CalculateAndSave(
        TrigFunction function,
        double angle,
        AngleUnit unit,
        double epsilon)
    {
        double value =
            _calculator.Calculate(
                function,
                angle,
                unit,
                epsilon);

        CalculationResult result =
            new CalculationResult(
                function,
                angle,
                unit,
                epsilon,
                value);

        _storage.Save(result);

        return result;
    }
}