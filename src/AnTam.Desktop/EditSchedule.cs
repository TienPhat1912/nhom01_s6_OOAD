namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    void EditTimes(string doctor, int shift, DateTime start, DateTime end)
    {
        var actor = session!;
        View("Điều chỉnh giờ một ca", "navLichLamViec");
        var form = ScreenCard("Khung giờ mới");
        var plan = ScreenCard("Ca đang điều chỉnh", accent: true);
        var localStart = GioKham.DiaPhuong(start);
        plan.Controls.Add(LabelOf($"Ca {shift} · {localStart:dd/MM/yyyy}\nHiện tại: {localStart:HH:mm}–{GioKham.DiaPhuong(end):HH:mm}"));
        DateTimePicker TimePicker(DateTime value) => new()
        {
            Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true,
            Width = 140, Value = GioKham.DiaPhuong(value)
        };
        var row = Row();
        form.Controls.Add(row);
        var a = TimePicker(start);
        var b = TimePicker(end);
        a.Name = "dtpGioBatDau";
        b.Name = "dtpGioKetThuc";
        Field(row, "Bắt đầu", a);
        Field(row, "Kết thúc", b);
        var buttons = FormActions(form);
        Action(buttons, "Xem trước và áp dụng", "btnApDung", async () =>
        {
            var timeA = new TimeOnly(a.Value.Hour, a.Value.Minute);
            var timeB = new TimeOnly(b.Value.Hour, b.Value.Minute);
            var key = Guid.NewGuid();
            var preview = await Task.Run(() => app.SuaGioCa(actor, shift, timeA, timeB, key));
            if (!Confirm(preview.NoiDung, "Xác nhận đổi giờ ca")) return;
            await Task.Run(() => app.SuaGioCa(actor, shift, timeA, timeB, key, preview));
            await Schedule(doctor, DateOnly.FromDateTime(localStart));
            status.Text = "Đã cập nhật giờ ca.";
        }, true);
        Action(buttons, "Quay lại", "btnQuayLai", () => Schedule(doctor, DateOnly.FromDateTime(localStart)));
        WorkspaceCards(form, plan);
    }

    async Task EditRule(BacSi doctor, DateOnly day)
    {
        var actor = session!;
        View("Điều chỉnh lịch định kỳ", "navLichLamViec");
        var form = ScreenCard("Phạm vi điều chỉnh");
        var plan = ScreenCard("Phương án dự kiến", accent: true);
        var summary = LabelOf(doctor.Ten);
        plan.Controls.Add(summary);

        var rule = ListBoxOf("cboQuyTac", 410);
        rule.DataSource = await Task.Run(() => app.QuyTac(actor, doctor.Ma));
        Field(form, "Quy tắc đang áp dụng", rule);
        var mode = ListBoxOf("cboDieuChinh");
        mode.Items.AddRange(["Sửa mẫu định kỳ", "Gia hạn"]);
        mode.SelectedIndex = 0;
        Field(form, "Thao tác", mode);
        var dates = Row();
        var from = Day("dtpTuNgay");
        var to = Day("dtpDenNgay");
        Field(dates, "Ngày hiệu lực", from);
        Field(dates, "Kết thúc mới", to);
        form.Controls.Add(dates);
        var dow = new CheckedListBox { Name = "chkThu", Width = 245, Height = 130, CheckOnClick = true };
        dow.Items.AddRange(["Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy", "Chủ nhật"]);
        Field(form, "Thứ trong tuần", dow);
        var periods = Row();
        var morning = new CheckBox { Name = "chkSang", Text = "Ca sáng", AutoSize = true };
        var afternoon = new CheckBox { Name = "chkChieu", Text = "Ca chiều", AutoSize = true };
        periods.Controls.Add(morning);
        periods.Controls.Add(afternoon);
        form.Controls.Add(periods);

        bool Extend() => mode.SelectedIndex == 1;
        void UpdateSummary(object? sender, EventArgs args)
        {
            string effective = Extend() ? "" : $"\nHiệu lực từ: {DateOf(from):dd/MM/yyyy}";
            summary.Text = rule.SelectedItem is QuyTacDaLuu selected
                ? $"Bác sĩ: {doctor.Ten}\nQuy tắc: QT{selected.Ma}\nThao tác: {mode.Text}{effective}\nKết thúc: {DateOf(to):dd/MM/yyyy}"
                : $"Bác sĩ: {doctor.Ten}\nChưa có quy tắc định kỳ để điều chỉnh.";
        }

        void UpdateFields(object? sender, EventArgs args)
        {
            from.Enabled = dow.Enabled = morning.Enabled = afternoon.Enabled = !Extend();
            if (rule.SelectedItem is QuyTacDaLuu current)
            {
                from.Value = (day < current.Tu ? current.Tu : day).ToDateTime(TimeOnly.MinValue);
                to.Value = (Extend() ? current.Den.AddDays(7) : current.Den).ToDateTime(TimeOnly.MinValue);
                var pairs = current.Mau.Split(',');
                for (int i = 0; i < 7; i++) dow.SetItemChecked(i, pairs.Any(x => x.StartsWith((i + 1) + "/")));
                morning.Checked = pairs.Any(x => x.EndsWith("/SANG"));
                afternoon.Checked = pairs.Any(x => x.EndsWith("/CHIEU"));
            }
            UpdateSummary(null, EventArgs.Empty);
        }

        mode.SelectedIndexChanged += UpdateFields;
        rule.SelectedIndexChanged += UpdateFields;
        from.ValueChanged += UpdateSummary;
        to.ValueChanged += UpdateSummary;
        UpdateFields(null, EventArgs.Empty);
        var buttons = FormActions(form);
        var apply = Action(buttons, "Xem trước và áp dụng", "btnApDung", async () =>
        {
            if (rule.SelectedItem is not QuyTacDaLuu selected)
                throw new NghiepVuException("Chưa có quy tắc định kỳ để điều chỉnh.");
            List<string> codes = [];
            if (morning.Checked) codes.Add("SANG");
            if (afternoon.Checked) codes.Add("CHIEU");
            var edit = new SuaQuyTac(selected, DateOf(from), DateOf(to),
                dow.CheckedIndices.Cast<int>().Select(i => i + 1).ToArray(), codes.ToArray(), Extend());
            var key = Guid.NewGuid();
            var preview = await Task.Run(() => app.SuaLichTuan(actor, edit, key));
            if (!Confirm(preview.NoiDung, "Áp dụng lịch định kỳ")) return;
            await Task.Run(() => app.SuaLichTuan(actor, edit, key, preview));
            await Schedule(doctor.Ma, day);
            status.Text = "Đã cập nhật quy tắc.";
        }, true);
        apply.Enabled = rule.SelectedItem != null;
        Action(buttons, "Quay lại", "btnQuayLai", () => Schedule(doctor.Ma, day));
        WorkspaceCards(form, plan);
    }
}
