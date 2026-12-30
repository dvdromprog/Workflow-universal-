using System.Windows;

namespace WindowsApp;

public class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new Application();
        var window = new Window
        {
            Title = "Windows Starter App",
            Width = 400,
            Height = 250,
            Content = new System.Windows.Controls.TextBlock
            {
                Text = "Сборка из GitHub Actions работает!",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 16
            }
        };
        app.Run(window);
    }
}
