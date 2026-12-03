using AnTam;
using AnTam.Desktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            var app = new PhongKham(new Database());
            Application.Run(new MainWindow(app));
        }
        catch (NghiepVuException ex)
        {
            MessageBox.Show(ex.Message, "An Tâm", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
