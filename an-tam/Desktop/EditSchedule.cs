namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    void EditTimes(int shift, DateTime start, DateTime end)
    {
        var actor = session!; View("Điều chỉnh giờ một ca");
        content.Controls.Add(LabelOf($"Ca {shift} · {GioKham.DiaPhuong(start):dd/MM/yyyy}"));
        DateTimePicker TimePicker(DateTime value) => new() { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true, Width = 140, Value = GioKham.DiaPhuong(value) };
        var a = TimePicker(start); var b = TimePicker(end); Field(content, "Bắt đầu", a); Field(content, "Kết thúc", b);
        Action(content, "Xem trước và áp dụng", "btnApDung", async () =>
        {
            var timeA = new TimeOnly(a.Value.Hour, a.Value.Minute); var timeB = new TimeOnly(b.Value.Hour, b.Value.Minute); var key = Guid.NewGuid();
            var preview = await Task.Run(() => app.SuaGioCa(actor, shift, timeA, timeB, key)); if (!Confirm(preview.NoiDung)) return;
            await Task.Run(() => app.SuaGioCa(actor, shift, timeA, timeB, key, preview)); await Schedule(); status.Text = "Đã cập nhật giờ ca.";
        }, true);
        Action(content, "Quay lại", "btnQuayLai", Schedule);
    }
    async Task EditRule(BacSi doctor, DateOnly day)
    {
        var actor = session!; View("Điều chỉnh lịch định kỳ"); content.Controls.Add(LabelOf(doctor.Ten));
        var rule = ListBoxOf("cboQuyTac", 450); rule.DataSource = await Task.Run(() => app.QuyTac(actor, doctor.Ma)); Field(content, "Quy tắc đang áp dụng", rule);
        var mode = ListBoxOf("cboDieuChinh"); mode.Items.AddRange(["Sửa mẫu định kỳ", "Gia hạn"]); mode.SelectedIndex = 0; Field(content, "Thao tác", mode);
        var from = Day("dtpTuNgay"); from.Value = day.ToDateTime(TimeOnly.MinValue); var to = Day("dtpDenNgay"); var dates = Row(); content.Controls.Add(dates); Field(dates, "Ngày hiệu lực", from); Field(dates, "Kết thúc mới", to);
        var dow = new CheckedListBox { Width = 245, Height = 130, CheckOnClick = true }; dow.Items.AddRange(["Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy", "Chủ nhật"]); Field(content, "Thứ trong tuần", dow);
        var morning = new CheckBox { Text = "Sáng", AutoSize = true }; var afternoon = new CheckBox { Text = "Chiều", AutoSize = true }; content.Controls.Add(morning); content.Controls.Add(afternoon);
        void Update()
        {
            var current = rule.SelectedItem as QuyTacDaLuu; bool extend = mode.SelectedIndex == 1;
            from.Enabled = dow.Enabled = morning.Enabled = afternoon.Enabled = !extend;
            if (current == null) return;
            from.Value = (day < current.Tu ? current.Tu : day).ToDateTime(TimeOnly.MinValue);
            to.Value = (extend ? current.Den.AddDays(7) : current.Den).ToDateTime(TimeOnly.MinValue);
            var pairs = current.Mau.Split(',');
            for (int i = 0; i < 7; i++) dow.SetItemChecked(i, pairs.Any(x => x.StartsWith((i + 1) + "/")));
            morning.Checked = pairs.Any(x => x.EndsWith("/SANG")); afternoon.Checked = pairs.Any(x => x.EndsWith("/CHIEU"));
        }
        mode.SelectionChangeCommitted += (_, _) => Update(); rule.SelectionChangeCommitted += (_, _) => Update(); Update();
        Action(content, "Xem trước và áp dụng", "btnApDung", async () =>
        {
            if (rule.SelectedItem is not QuyTacDaLuu selected) throw new NghiepVuException("Chưa có quy tắc định kỳ để điều chỉnh.");
            List<string> periods = []; if (morning.Checked) periods.Add("SANG"); if (afternoon.Checked) periods.Add("CHIEU");
            var edit = new SuaQuyTac(selected, DateOf(from), DateOf(to), dow.CheckedIndices.Cast<int>().Select(i => i + 1).ToArray(), periods.ToArray(), mode.SelectedIndex == 1);
            var key = Guid.NewGuid(); var preview = await Task.Run(() => app.SuaLichTuan(actor, edit, key)); if (!Confirm(preview.NoiDung)) return;
            await Task.Run(() => app.SuaLichTuan(actor, edit, key, preview)); await Schedule(); status.Text = "Đã cập nhật quy tắc.";
        }, true);
        Action(content, "Quay lại", "btnQuayLai", Schedule);
    }
}
