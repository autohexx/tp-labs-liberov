namespace Library;

public class FileResultStorage : IResultStorage
{
    private readonly string _filePath;

    public FileResultStorage(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(
                "Путь не может быть пустым.",
                nameof(filePath));
        }

        _filePath = filePath;
    }

    public void Save(CalculationResult result)
    {
        if (result == null)
        {
            throw new ArgumentNullException(
                nameof(result));
        }

        string? directory =
            Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.AppendAllText(
            _filePath,
            result + Environment.NewLine);
    }
}