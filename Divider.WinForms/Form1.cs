namespace Divider.WinForms;

using Divider.Core;

public partial class Form1 : Form
{
    private readonly DividerScenario _scenario = new(new FileSystemTextReader());

    public Form1()
    {
        InitializeComponent();
    }

    private void RunButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var blocks = _scenario.DivideFile(pathTextBox.Text, (int)blockLengthInput.Value);

            outputTextBox.Text = blocks.Count == 0
                ? "Результат: пустой список"
                : string.Join(
                    Environment.NewLine,
                    blocks.Select((block, index) => $"{index + 1}: {block.Replace("\0", "\\0")}"));
        }
        catch (Exception exception) when (
            exception is ArgumentException
            or IOException
            or UnauthorizedAccessException)
        {
            outputTextBox.Text = $"Ошибка: {exception.Message}";
        }
    }
}
