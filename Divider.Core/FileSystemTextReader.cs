namespace Divider.Core;

public sealed class FileSystemTextReader : IFileReader
{
    public string ReadAllText(string path)
    {
        return File.ReadAllText(path);
    }
}
