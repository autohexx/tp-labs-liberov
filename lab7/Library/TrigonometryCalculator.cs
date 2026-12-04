namespace Library;

public class TrigonometryCalculator
{
    public double Calculate(
        TrigFunction function,
        double angle,
        AngleUnit unit,
        double epsilon)
    {
        ValidateEpsilon(epsilon);

        double radians = ToRadians(angle, unit);

        return function switch
        {
            TrigFunction.Sin =>
                Sin(radians, epsilon),

            TrigFunction.Cos =>
                Cos(radians, epsilon),

            TrigFunction.Tan =>
                Tan(radians, epsilon),

            TrigFunction.Cot =>
                Cot(radians, epsilon),

            _ => throw new ArgumentException("Неизвестная функция.")
        };
    }

    public double Sin(
        double x,
        double epsilon = 1e-6)
    {
        ValidateEpsilon(epsilon);

        x = NormalizeRadians(x);

        double term = x;
        double sum = x;

        int n = 1;

        while (Math.Abs(term) > epsilon)
        {
            term *=
                -x * x /
                ((2.0 * n) * (2.0 * n + 1.0));

            sum += term;

            n++;
        }

        return sum;
    }

    public double Cos(
        double x,
        double epsilon = 1e-6)
    {
        ValidateEpsilon(epsilon);

        x = NormalizeRadians(x);

        double term = 1.0;
        double sum = 1.0;

        int n = 1;

        while (Math.Abs(term) > epsilon)
        {
            term *=
                -x * x /
                ((2.0 * n - 1.0) * (2.0 * n));

            sum += term;

            n++;
        }

        return sum;
    }

    public double Tan(
        double x,
        double epsilon = 1e-6)
    {
        ValidateEpsilon(epsilon);

        double sin = Sin(x, epsilon);
        double cos = Cos(x, epsilon);

        if (Math.Abs(cos) < epsilon)
        {
            throw new ArgumentException("Тангенс не определён для данного угла.");
        }

        return sin / cos;
    }

    public double Cot(
        double x,
        double epsilon = 1e-6)
    {
        ValidateEpsilon(epsilon);

        double sin = Sin(x, epsilon);
        double cos = Cos(x, epsilon);

        if (Math.Abs(sin) < epsilon)
        {
            throw new ArgumentException("Котангенс не определён для данного угла.");
        }

        return cos / sin;
    }

    public double ToRadians(
        double angle,
        AngleUnit unit)
    {
        if (unit == AngleUnit.Degrees)
        {
            return angle * Math.PI / 180.0;
        }

        return angle;
    }

    private double NormalizeRadians(double x)
    {
        x %= 2.0 * Math.PI;

        if (x > Math.PI)
        {
            x -= 2.0 * Math.PI;
        }

        if (x < -Math.PI)
        {
            x += 2.0 * Math.PI;
        }

        return x;
    }

    private void ValidateEpsilon(double epsilon)
    {
        if (epsilon <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(epsilon), "Точность должна быть больше нуля.");
        }
    }
}