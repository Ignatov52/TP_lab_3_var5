namespace Divider.WinForms;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;
    private TableLayoutPanel mainLayout = null!;
    private FlowLayoutPanel controlsPanel = null!;
    private Label pathLabel = null!;
    private TextBox pathTextBox = null!;
    private Label blockLengthLabel = null!;
    private NumericUpDown blockLengthInput = null!;
    private Button runButton = null!;
    private Label outputLabel = null!;
    private TextBox outputTextBox = null!;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        mainLayout = new TableLayoutPanel();
        controlsPanel = new FlowLayoutPanel();
        pathLabel = new Label();
        pathTextBox = new TextBox();
        blockLengthLabel = new Label();
        blockLengthInput = new NumericUpDown();
        runButton = new Button();
        outputLabel = new Label();
        outputTextBox = new TextBox();
        mainLayout.SuspendLayout();
        controlsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)blockLengthInput).BeginInit();
        SuspendLayout();
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(controlsPanel, 0, 0);
        mainLayout.Controls.Add(outputLabel, 0, 1);
        mainLayout.Controls.Add(outputTextBox, 0, 2);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(0, 0);
        mainLayout.Name = "mainLayout";
        mainLayout.Padding = new Padding(12);
        mainLayout.RowCount = 3;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Size = new Size(820, 460);
        mainLayout.TabIndex = 0;
        // 
        // controlsPanel
        // 
        controlsPanel.Controls.Add(pathLabel);
        controlsPanel.Controls.Add(pathTextBox);
        controlsPanel.Controls.Add(blockLengthLabel);
        controlsPanel.Controls.Add(blockLengthInput);
        controlsPanel.Controls.Add(runButton);
        controlsPanel.Dock = DockStyle.Fill;
        controlsPanel.Location = new Point(15, 15);
        controlsPanel.Name = "controlsPanel";
        controlsPanel.Size = new Size(790, 72);
        controlsPanel.TabIndex = 0;
        // 
        // pathLabel
        // 
        pathLabel.AutoSize = true;
        pathLabel.Location = new Point(3, 8);
        pathLabel.Margin = new Padding(3, 8, 6, 0);
        pathLabel.Name = "pathLabel";
        pathLabel.Size = new Size(82, 20);
        pathLabel.TabIndex = 0;
        pathLabel.Text = "Путь к файлу";
        // 
        // pathTextBox
        // 
        pathTextBox.Location = new Point(94, 4);
        pathTextBox.Margin = new Padding(3, 4, 16, 4);
        pathTextBox.Name = "pathTextBox";
        pathTextBox.Size = new Size(390, 27);
        pathTextBox.TabIndex = 1;
        // 
        // blockLengthLabel
        // 
        blockLengthLabel.AutoSize = true;
        blockLengthLabel.Location = new Point(503, 8);
        blockLengthLabel.Margin = new Padding(3, 8, 6, 0);
        blockLengthLabel.Name = "blockLengthLabel";
        blockLengthLabel.Size = new Size(91, 20);
        blockLengthLabel.TabIndex = 2;
        blockLengthLabel.Text = "Длина блока";
        // 
        // blockLengthInput
        // 
        blockLengthInput.Location = new Point(603, 4);
        blockLengthInput.Margin = new Padding(3, 4, 16, 4);
        blockLengthInput.Maximum = 1000;
        blockLengthInput.Minimum = 1;
        blockLengthInput.Name = "blockLengthInput";
        blockLengthInput.Size = new Size(80, 27);
        blockLengthInput.TabIndex = 3;
        blockLengthInput.Value = 3;
        // 
        // runButton
        // 
        runButton.Location = new Point(702, 3);
        runButton.Name = "runButton";
        runButton.Size = new Size(84, 32);
        runButton.TabIndex = 4;
        runButton.Text = "Запуск";
        runButton.UseVisualStyleBackColor = true;
        runButton.Click += RunButton_Click;
        // 
        // outputLabel
        // 
        outputLabel.AutoSize = true;
        outputLabel.Dock = DockStyle.Fill;
        outputLabel.Location = new Point(15, 90);
        outputLabel.Name = "outputLabel";
        outputLabel.Size = new Size(790, 28);
        outputLabel.TabIndex = 1;
        outputLabel.Text = "Результат";
        outputLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // outputTextBox
        // 
        outputTextBox.Dock = DockStyle.Fill;
        outputTextBox.Location = new Point(15, 121);
        outputTextBox.Multiline = true;
        outputTextBox.Name = "outputTextBox";
        outputTextBox.ReadOnly = true;
        outputTextBox.ScrollBars = ScrollBars.Vertical;
        outputTextBox.Size = new Size(790, 324);
        outputTextBox.TabIndex = 2;
        // 
        // Form1
        // 
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 460);
        Controls.Add(mainLayout);
        MinimumSize = new Size(760, 260);
        Name = "Form1";
        Text = "Divider: считывание файла и деление строки";
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        controlsPanel.ResumeLayout(false);
        controlsPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)blockLengthInput).EndInit();
        ResumeLayout(false);
    }

    #endregion
}
