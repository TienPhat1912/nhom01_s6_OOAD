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
        static IEnumerable<Button> ScheduleButtons(Control host) => host.Controls.Cast<Control>()
            .SelectMany(child => child is Button button ? [button] : ScheduleButtons(child));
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
                var schedule = await Wait(() => Find<FlowLayoutPanel>("pnlKhungGio"), "lịch đã tạo");
                var workSlot = ScheduleButtons(schedule).ToList();
                if (workSlot.Count != 12) throw new Exception("Số khung sau khi tạo khác 12.");
                string workSlotId = workSlot[0].Name;
                await Click(workSlotId);
                (await Wait(() => Find<TextBox>("txtLyDo"), "lý do đóng khung")).Text = "Kiểm tra đóng và mở lại.";
                expectingDialog = true;
                await Click("btnDong");
                var closed = await Wait(() => Find<Button>(workSlotId), "khung đã đóng");
                if (closed.AccessibleName?.Contains("Đã đóng") != true) throw new Exception("Lưới chưa cập nhật trạng thái đóng.");
                closed.PerformClick();
                expectingDialog = true;
                await Click("btnMoLai");
                var reopened = await Wait(() => Find<Button>(workSlotId), "khung đã mở lại");
                if (reopened.AccessibleName?.Contains("Còn trống") != true) throw new Exception("Lưới chưa cập nhật trạng thái mở lại.");
                await Click("btnDangXuat"); await Login("benhnhan");
                await Click("navDatLich");
                var list = app.DanhSachBacSi(app.DangNhap("benhnhan", password), "NOI");
                var patient = app.DangNhap("benhnhan", password);
                var slot = app.LichNgay(patient, list[0].Ma, GioKham.HomNay.AddDays(1)).First();
                await Click("slot" + slot.Ma); expectingDialog = true; await Click("btnXemLai"); await Click("btnXemLich");
                var grid = await Wait(() => Find<DataGridView>("dgvLichHen"), "lịch đã đặt");
                var saved = (LichHen)grid.Rows[0].Tag!;
                await Click("btnDangXuat"); await Login("benhnhan"); await Click("navLichHen");
                grid = await Wait(() => Find<DataGridView>("dgvLichHen"), "đọc lại sau đăng nhập");
                if (grid.Rows.Count != 1 || ((LichHen)grid.Rows[0].Tag!).Ma != saved.Ma || confirmed != 4)
                    throw new Exception($"Kiểm tra lại lịch: {grid.Rows.Count} dòng, lịch ban đầu {saved.Ma}, lịch đọc lại {((grid.CurrentRow?.Tag as LichHen)?.Ma)}, hộp thoại đã xác nhận {confirmed}.");
                await Click("navThongBao");
                var inbox = await Wait(() => Find<DataGridView>("dgvThongBao"), "hộp thư");
                if (inbox.Rows.Count != 1 || !Equals(inbox.Rows[0].Tag, saved.Ma))
                    throw new Exception("Hộp thư chưa hiển thị thông báo của lịch vừa tạo.");
                await Click("btnLichLienQuan");
                grid = await Wait(() => Find<DataGridView>("dgvLichHen"), "lịch từ hộp thư");
                if ((grid.CurrentRow?.Tag as LichHen)?.Ma != saved.Ma)
                    throw new Exception("Thông báo dẫn đến sai lịch hẹn.");
                Console.WriteLine($"PASS WinForms: tạo ca 12 khung, đóng/mở khung, đặt lịch LH{saved.Ma}, đăng nhập lại và mở lịch từ thông báo.");
                result = 0;
            }
            catch (Exception e) { Console.Error.WriteLine(e); }
            finally { form.Close(); }
        };
        Application.Run(form); return result;
    }
}
