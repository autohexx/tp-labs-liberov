using Library;

namespace Tests;

public class CalculationServiceTests
{
    [Fact]
    public void CalculateAndSave_ValidCalculation_SavesResult()
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        MemoryResultStorage storage = new();

        CalculationService service = new(calculator, storage);

        // Act
        CalculationResult result =
            service.CalculateAndSave(
                TrigFunction.Sin,
                30,
                AngleUnit.Degrees,
                1e-8);

        // Assert
        Assert.Single(storage.Results);
        Assert.Equal(
            result,
            storage.Results[0]);
    }

    [Fact]
    public void CalculateAndSave_Sin30Degrees_ResultIsHalf()
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        MemoryResultStorage storage = new();

        CalculationService service = new(calculator, storage);

        // Act
        CalculationResult result =
            service.CalculateAndSave(
                TrigFunction.Sin,
                30,
                AngleUnit.Degrees,
                1e-8);

        // Assert
        Assert.Equal(
            0.5,
            result.Value,
            6);
    }

    [Fact]
    public void MemoryStorage_TwoResults_ContainsTwoItems()
    {
        // Arrange
        MemoryResultStorage storage = new();

        CalculationResult first = new(TrigFunction.Sin, 0, AngleUnit.Radians, 1e-6, 0);

        CalculationResult second = new(TrigFunction.Cos, 0, AngleUnit.Radians, 1e-6, 1);

        // Act
        storage.Save(first);
        storage.Save(second);

        // Assert
        Assert.Equal(
            2,
            storage.Results.Count);
    }
}