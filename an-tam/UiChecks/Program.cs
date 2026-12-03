using System.Diagnostics;
using System.Security.Cryptography;
using AnTam;
using AnTam.Desktop;

internal static class Program
{
    [STAThread]
    static int Main()
    {
        ApplicationConfiguration.Initialize();
        Control.CheckForIllegalCrossThreadCalls = true;
        var name = "AnTam_Test_" + Guid.NewGuid().ToString("N");
        var db = new Database(name); db.Initialize(); var app = new PhongKham(db);
        var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)); app.TaoDuLieuDemo(password);
        using var form = new MainWindow(app);
        using var dialogTimer = new System.Windows.Forms.Timer { Interval = 50 };
        bool expectingDialog = false; int confirmed = 0;
        dialogTimer.Tick += (_, _) =>
        {
            if (!expectingDialog) return;
            var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.Name == "dlgXacNhan" && f.Visible);
            if (dialog?.Controls.Find("btnXacNhan", true).FirstOrDefault() is Button accept)
            {
                expectingDialog = false; confirmed++; accept.PerformClick();
            }
        };
        T? Find<T>(string id) where T : Control => form.Controls.Find(id, true).OfType<T>().FirstOrDefault(c => c.Visible);
        async Task<T> Wait<T>(Func<T?> find, string title) where T : Control
        {
            var timer = Stopwatch.StartNew();
            while (timer.Elapsed < TimeSpan.FromSeconds(20))
            {
                if (find() is { Enabled: true } c) return c;
                await Task.Delay(40);
            }
            throw new InvalidOperationException("Chưa đến màn hình " + title + ". " + Find<Label>("lblKetQua")?.Text);
        }
        async Task Click(string id) => (await Wait(() => Find<Button>(id), id)).PerformClick();
        async Task Login(string login)
        {
            (await Wait(() => Find<TextBox>("txtTenDangNhap"), "đăng nhập")).Text = login;
            Find<TextBox>("txtMatKhau")!.Text = password; await Click("btnDangNhap");
        }
        int result = 1;
        form.Shown += async (_, _) =>
        {
            try
            {
                dialogTimer.Start();
                await Login("quantri"); await Click("btnTaoLich"); expectingDialog = true; await Click("btnXemTruoc");
                await Wait(() => Find<ListBox>("lstKhungGio"), "lịch đã tạo");
                if (Find<ListBox>("lstKhungGio")!.Items.Count != 12) throw new Exception("Số khung sau khi tạo khác 12.");
                await Click("btnDangXuat"); await Login("benhnhan");
                var list = app.DanhSachBacSi(app.DangNhap("benhnhan", password), "NOI");
                var patient = app.DangNhap("benhnhan", password);
                var slot = app.LichNgay(patient, list[0].Ma, GioKham.HomNay.AddDays(1)).First();
                await Click("slot" + slot.Ma); expectingDialog = true; await Click("btnXemLai"); await Click("btnXemLich");
                var grid = await Wait(() => Find<DataGridView>("dgvLichHen"), "lịch đã đặt");
                var saved = (LichHen)grid.Rows[0].Tag!;
                await Click("btnDangXuat"); await Login("benhnhan"); await Click("navLichHen");
                grid = await Wait(() => Find<DataGridView>("dgvLichHen"), "đọc lại sau đăng nhập");
                if (grid.Rows.Count != 1 || ((LichHen)grid.Rows[0].Tag!).Ma != saved.Ma || confirmed != 2)
                    throw new Exception($"Kiểm tra lại lịch: {grid.Rows.Count} dòng, lịch ban đầu {saved.Ma}, lịch đọc lại {((grid.CurrentRow?.Tag as LichHen)?.Ma)}, hộp thoại đã xác nhận {confirmed}.");
                Console.WriteLine($"PASS WinForms: tạo ca, xác nhận, 12 khung, đặt lịch, đăng xuất và mở lại LH{saved.Ma}."); result = 0;
            }
            catch (Exception e) { Console.Error.WriteLine(e); }
            finally { form.Close(); }
        };
        Application.Run(form); return result;
    }
}
