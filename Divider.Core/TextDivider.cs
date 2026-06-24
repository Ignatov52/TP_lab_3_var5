namespace Divider.Core;

public static class TextDivider
{
    public static List<string> Divider(string str, int blockLength)
    {
        ArgumentNullException.ThrowIfNull(str);

        if (blockLength <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(blockLength),
                "Block length must be greater than zero.");
        }

        var blocks = new List<string>(str.Length / blockLength + 1);

        for (var i = 0; i < str.Length; i += blockLength)
        {
            var remainingLength = str.Length - i;

            if (remainingLength > blockLength)
            {
                blocks.Add(str.Substring(i, blockLength));
            }
            else
            {
                blocks.Add(str.Substring(i, remainingLength)
                    + new string('\0', blockLength - remainingLength));
            }
        }

        return blocks;
    }
}
