using Divider.Core;

namespace Divider.Tests;

public sealed class TextDividerTests
{
    [Test]
    public void Divider_SplitsTextIntoEqualBlocks_WhenTextLengthIsMultipleOfBlockLength()
    {
        var result = TextDivider.Divider("abcdef", 2);

        Assert.That(result, Is.EqualTo(new[] { "ab", "cd", "ef" }));
    }

    [Test]
    public void Divider_PadsLastBlockWithNullCharacters_WhenLastBlockIsShorter()
    {
        var result = TextDivider.Divider("abcde", 3);

        Assert.That(result, Is.EqualTo(new[] { "abc", "de\0" }));
    }

    [Test]
    public void Divider_ReturnsEmptyList_WhenStringIsEmpty()
    {
        var result = TextDivider.Divider(string.Empty, 4);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void Divider_ThrowsArgumentNullException_WhenStringIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => TextDivider.Divider(null!, 3));
    }

    [TestCase(0)]
    [TestCase(-2)]
    public void Divider_ThrowsArgumentOutOfRangeException_WhenBlockLengthIsNotPositive(int blockLength)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TextDivider.Divider("abc", blockLength));
    }

    [TestCase("hello", 2, new[] { "he", "ll", "o\0" })]
    [TestCase("1234567", 4, new[] { "1234", "567\0" })]
    [TestCase("test", 10, new[] { "test\0\0\0\0\0\0" })]
    public void Divider_ReturnsExpectedBlocks_ForDifferentInputData(
        string text,
        int blockLength,
        string[] expected)
    {
        var result = TextDivider.Divider(text, blockLength);

        Assert.That(result, Is.EqualTo(expected));
    }
}
