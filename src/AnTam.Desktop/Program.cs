using AnTam;
using AnTam.Desktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var app = new PhongKham(new Database());
        Application.Run(new MainWindow(app));
    }
}
