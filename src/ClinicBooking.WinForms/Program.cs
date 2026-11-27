using ClinicBooking.Application;
using ClinicBooking.Infrastructure;

namespace ClinicBooking.WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            var clock = TimeProvider.System;
            var store = new ClinicStore(Database.FromEnvironment(),clock);
            var hours = Environment.GetEnvironmentVariable("CLINICBOOKING_SESSION_HOURS");
            var sessions = new SessionRegistry(clock,TimeSpan.FromHours(int.TryParse(hours,out var n) && n is >=1 and <=24 ? n : 8));
            var login = new DieuKhienDangNhap(store,sessions);
            using var stopping=new CancellationTokenSource();
            var worker=Task.Run(()=>new NotificationWorker(store).Run(stopping.Token));
            try
            {
            while (true)
            {
                using var entry = new ManHinhDangNhap(login,new DieuKhienDangKy(store));
                if (entry.ShowDialog() != DialogResult.OK || entry.Ticket == null) return;
                var ticket = entry.Ticket;
                using var workspace = new MainForm(ticket,new ClinicContext(store,sessions,ticket));
                try { if (workspace.ShowDialog() != DialogResult.Retry) return; }
                finally { sessions.SignOut(ticket); }
            }
            }
            finally {stopping.Cancel();worker.GetAwaiter().GetResult();}
        }
        catch (InvalidOperationException ex) { MessageBox.Show(ex.Message,"Cấu hình ứng dụng"); }
    }
}
