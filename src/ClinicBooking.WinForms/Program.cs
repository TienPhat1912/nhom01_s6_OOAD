namespace ClinicBooking.WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        System.Windows.Forms.Application.Run(new StartupForm());
    }
}

internal sealed class StartupForm : Form
{
    public StartupForm()
    {
        Text = "Quản lý đặt lịch khám";
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(new Label { Text = "Hệ thống quản lý đặt lịch khám", AutoSize = true, Location = new Point(24, 24) });
    }
}
