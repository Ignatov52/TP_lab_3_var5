using Divider.Core;

namespace Divider.Tests;

public sealed class DividerScenarioTests
{
    [Test]
    public void DivideFile_ReadsTextWithTestDouble_AndReturnsDividedBlocks()
    {
        var reader = new StubFileReader("abcdefg");
        var scenario = new DividerScenario(reader);

        var result = scenario.DivideFile("C:\\temp\\input.txt", 3);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.EqualTo(new[] { "abc", "def", "g\0\0" }));
            Assert.That(reader.LastPath, Is.EqualTo("C:\\temp\\input.txt"));
        });
    }

    [Test]
    public void DivideFile_ThrowsArgumentException_WhenPathIsEmpty()
    {
        var scenario = new DividerScenario(new StubFileReader("abc"));

        Assert.Throws<ArgumentException>(() => scenario.DivideFile(" ", 3));
    }

    private sealed class StubFileReader : IFileReader
    {
        private readonly string _text;

        public StubFileReader(string text)
        {
            _text = text;
        }

        public string? LastPath { get; private set; }

        public string ReadAllText(string path)
        {
            LastPath = path;

            return _text;
        }
    }
}
