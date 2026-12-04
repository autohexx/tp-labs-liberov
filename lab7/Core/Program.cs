using ConsoleTables;
using Library;


string resultFile = Path.Combine(AppContext.BaseDirectory, "results.txt");

TrigonometryCalculator calculator = new();

IResultStorage storage = new FileResultStorage(resultFile);

CalculationService service = new(calculator, storage);

while (true)
{
    Console.WriteLine("1 - sin");
    Console.WriteLine("2 - cos");
    Console.WriteLine("3 - tg");
    Console.WriteLine("4 - ctg");
    Console.WriteLine("0 - выход");

    Console.WriteLine();
    Console.Write("Выберите функцию: ");

    string? functionInput = Console.ReadLine();

    if (functionInput == "0")
    {
        break;
    }

    if (!TryGetFunction(functionInput, out TrigFunction function))
    {
        Console.WriteLine("Ошибка: неизвестная функция.");

        continue;
    }

    Console.Write("Введите значение угла: ");

    if (!double.TryParse(Console.ReadLine(), out double angle))
    {
        Console.WriteLine("Ошибка: нужно ввести число.");

        continue;
    }

    Console.WriteLine();
    Console.WriteLine("1 - радианы");
    Console.WriteLine("2 - градусы");
    Console.Write("Единица измерения: ");

    string? unitInput = Console.ReadLine();

    AngleUnit unit;

    if (unitInput == "1")
    {
        unit = AngleUnit.Radians;
    }
    else if (unitInput == "2")
    {
        unit = AngleUnit.Degrees;
    }
    else
    {
        Console.WriteLine("Ошибка: выберите 1 или 2.");

        continue;
    }

    Console.Write("Введите точность (например 0,000001): ");

    if (!double.TryParse(Console.ReadLine(), out double epsilon) || epsilon <= 0)
    {
        Console.WriteLine("Ошибка: точность должна быть положительным числом.");

        continue;
    }

    try
    {
        CalculationResult result = service.CalculateAndSave(function, angle, unit, epsilon);

        double radians = calculator.ToRadians(angle, unit);

        double reference = GetMathResult(function, radians);

        double difference = Math.Abs(result.Value - reference);

        Console.WriteLine();

        ConsoleTable table = new ConsoleTable("Параметр", "Значение");

        table.AddRow(
            "Функция",
            function);

        table.AddRow(
            "Угол",
            angle);

        table.AddRow(
            "Единица",
            unit == AngleUnit.Degrees
                ? "градусы"
                : "радианы");

        table.AddRow(
            "Точность",
            epsilon);

        table.AddRow(
            "Ряд Тейлора",
            result.Value);

        table.AddRow(
            "System.Math",
            reference);

        table.AddRow(
            "Погрешность",
            difference);

        table.Write();

        Console.WriteLine(
            $"Результат записан в: {resultFile}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(
            $"Ошибка: {ex.Message}");
    }
    catch (IOException ex)
    {
        Console.WriteLine(
            $"Ошибка записи файла: {ex.Message}");
    }
}

static bool TryGetFunction(
    string? input,
    out TrigFunction function)
{
    switch (input)
    {
        case "1":
            function = TrigFunction.Sin;
            return true;

        case "2":
            function = TrigFunction.Cos;
            return true;

        case "3":
            function = TrigFunction.Tan;
            return true;

        case "4":
            function = TrigFunction.Cot;
            return true;

        default:
            function = default;
            return false;
    }
}

static double GetMathResult(
    TrigFunction function,
    double x)
{
    return function switch
    {
        TrigFunction.Sin =>
            Math.Sin(x),

        TrigFunction.Cos =>
            Math.Cos(x),

        TrigFunction.Tan =>
            Math.Tan(x),

        TrigFunction.Cot =>
            Math.Cos(x) / Math.Sin(x),

        _ => throw new ArgumentException()
    };
}