namespace Divider.Core;

public sealed class DividerScenario
{
    private readonly IFileReader _fileReader;

    public DividerScenario(IFileReader fileReader)
    {
        _fileReader = fileReader ?? throw new ArgumentNullException(nameof(fileReader));
    }

    public List<string> DivideFile(string path, int blockLength)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path must not be empty.", nameof(path));
        }

        var text = _fileReader.ReadAllText(path);

        return TextDivider.Divider(text, blockLength);
    }
}
