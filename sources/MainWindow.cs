namespace MyApp;

internal sealed class MainWindow : Form
{
    public MainWindow()
    {
        Text = Strings.MainWindowTitle;

        var button1 = new Button
        {
            Text = Strings.MainWindowButtonText,
            Anchor = AnchorStyles.None,
        };
        button1.Location = new Point(
            (ClientSize.Width - button1.Width) / 2,
            (ClientSize.Height - button1.Height) / 2
        );
        button1.Click += OnButton1Click;

        Controls.Add(button1);
    }

    private void OnButton1Click(object? sender, EventArgs e)
    {
        _ = MessageBox.Show(this, Strings.MainWindowButtonClickedMessage, Text);
    }
}
