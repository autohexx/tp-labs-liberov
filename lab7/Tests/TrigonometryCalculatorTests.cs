using Library;

namespace Tests;

public class TrigonometryCalculatorTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(0.5)]
    [InlineData(1)]
    [InlineData(-1)]
    [InlineData(1.5707963267948966)]
    public void Sin_Radians_MatchesMathSin(
        double x)
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        double expected = Math.Sin(x);

        // Act
        double result = calculator.Sin(x, 1e-8);

        // Assert
        Assert.Equal(expected, result, 6);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.5)]
    [InlineData(1)]
    [InlineData(-1)]
    [InlineData(3.141592653589793)]
    public void Cos_Radians_MatchesMathCos(
        double x)
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        double expected = Math.Cos(x);

        // Act
        double result = calculator.Cos(x, 1e-8);

        // Assert
        Assert.Equal(expected, result, 6);
    }

    [Theory]
    [InlineData(30, 0.5)]
    [InlineData(90, 1)]
    [InlineData(180, 0)]
    [InlineData(270, -1)]
    public void Calculate_SinDegrees_ReturnsExpected(
        double degrees,
        double expected)
    {
        // Arrange
        TrigonometryCalculator calculator =
            new TrigonometryCalculator();

        // Act
        double result =
            calculator.Calculate(
                TrigFunction.Sin,
                degrees,
                AngleUnit.Degrees,
                1e-8);

        // Assert
        Assert.Equal(expected, result, 6);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(60, 0.5)]
    [InlineData(180, -1)]
    [InlineData(360, 1)]
    public void Calculate_CosDegrees_ReturnsExpected(
        double degrees,
        double expected)
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        // Act
        double result =
            calculator.Calculate(
                TrigFunction.Cos,
                degrees,
                AngleUnit.Degrees,
                1e-8);

        // Assert
        Assert.Equal(expected, result, 6);
    }

    [Fact]
    public void Calculate_Tan45Degrees_ReturnsOne()
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        // Act
        double result =
            calculator.Calculate(
                TrigFunction.Tan,
                45,
                AngleUnit.Degrees,
                1e-8);

        // Assert
        Assert.Equal(1, result, 6);
    }

    [Fact]
    public void Calculate_Cot45Degrees_ReturnsOne()
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        // Act
        double result =
            calculator.Calculate(
                TrigFunction.Cot,
                45,
                AngleUnit.Degrees,
                1e-8);

        // Assert
        Assert.Equal(1, result, 6);
    }

    [Fact]
    public void Calculate_Tan90Degrees_ThrowsException()
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        // Act
        Action action = () =>
            calculator.Calculate(
                TrigFunction.Tan,
                90,
                AngleUnit.Degrees,
                1e-8);

        // Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Calculate_CotZero_ThrowsException()
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        // Act
        Action action = () =>
            calculator.Calculate(
                TrigFunction.Cot,
                0,
                AngleUnit.Radians,
                1e-8);

        // Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Sin_InvalidEpsilon_ThrowsException()
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        // Act
        Action action = () =>
            calculator.Sin(1, 0);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            action);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(90, 1.5707963267948966)]
    [InlineData(180, 3.141592653589793)]
    [InlineData(360, 6.283185307179586)]
    public void ToRadians_Degrees_ReturnsExpected(
        double degrees,
        double expected)
    {
        // Arrange
        TrigonometryCalculator calculator = new();

        // Act
        double result =
            calculator.ToRadians(
                degrees,
                AngleUnit.Degrees);

        // Assert
        Assert.Equal(expected, result, 10);
    }
}