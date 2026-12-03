namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    Task Schedule() => Schedule(null, null);

    static readonly Color BookedSlot = Color.FromArgb(255, 244, 220);

    static string SlotState(KhungGio slot) =>
        !slot.CaMo || !slot.DangMo ? "Đã đóng" : slot.DaDat ? "Đã đặt" : "Còn trống";

    async Task Schedule(string? selectedDoctor, DateOnly? selectedDay)
    {
        var actor = session!; bool admin = actor.TaiKhoan.VaiTro == "QTV";
        View("Lịch làm việc", "navLichLamViec");
        var calendar = ScreenCard("Ca theo ngày");
        var changes = admin ? ScreenCard("Phương án thay đổi", accent: true) : null;
        var top = Row(); calendar.Controls.Add(top);
        var doctor = ListBoxOf("cboBacSi");
        doctor.DisplayMember = nameof(BacSi.Ten);
        var date = Day("dtpNgay"); date.Value = (selectedDay ?? GioKham.HomNay.AddDays(1)).ToDateTime(TimeOnly.MinValue);
        Field(top, "Bác sĩ", doctor); Field(top, "Ngày làm việc", date);
        calendar.Controls.Add(DateStrip(date));
        var tools = Row();
        if (admin) calendar.Controls.Add(tools);
        var hoursTitle = LabelOf("Khung giờ", 14, true);
        calendar.Controls.Add(hoursTitle);
        var slots = Stack();
        slots.Name = "pnlKhungGio";
        calendar.Controls.Add(slots);
        var legend = Row();
        foreach (var (caption, color) in new[] { ("Còn trống", Color.White), ("Đã đặt", BookedSlot), ("Đã đóng", Mist) })
        {
            var key = LabelOf(caption, 9);
            key.BackColor = color;
            key.Padding = new Padding(6, 3, 6, 3);
            legend.Controls.Add(key);
        }
        calendar.Controls.Add(legend);
        var selection = LabelOf("Chọn một khung giờ để điều chỉnh.");
        selection.ForeColor = Muted;
        changes?.Controls.Add(selection);
        var scope = ListBoxOf("cboPhamVi", 170);
        scope.Items.AddRange(["Một khung", "Cả ca"]);
        scope.SelectedIndex = 0;
        var reason = Input("txtLyDo", "Nhập lý do"); reason.Width = 183;
        List<KhungGio> current = [];
        KhungGio? chosen = null;
        Button? edit = null, close = null, reopen = null;
        void UpdateSelection(KhungGio? slot)
        {
            chosen = slot;
            var doctorName = (doctor.SelectedItem as BacSi)?.Ten ?? "Chưa chọn bác sĩ";
            string state = slot == null ? "" : $"\nTrạng thái: {SlotState(slot)}";
            selection.Text = $"Bác sĩ: {doctorName}\nNgày: {DateOf(date):dd/MM/yyyy}\nGiờ: {slot?.ToString() ?? "Chưa chọn"}{state}";
            scope.Enabled = reason.Enabled = slot != null;
            if (edit != null) edit.Enabled = slot != null;
            if (close != null) close.Enabled = slot != null;
            if (reopen != null) reopen.Enabled = slot != null;
        }
        async Task LoadSlots()
        {
            foreach (Control old in slots.Controls.Cast<Control>().ToArray()) old.Dispose();
            UpdateSelection(null);
            if (doctor.SelectedItem is not BacSi bs) return;
            var day = DateOf(date);
            var schedule = await Task.Run(() => app.XemLichLamViec(actor, bs.Ma, day, day));
            current = schedule.CaTheoNgay.SelectMany(shift => shift.KhungGio).ToList();
            hoursTitle.Text = $"Khung giờ · {day:dd/MM}";
            var buttons = new List<(Button Button, KhungGio Slot)>();
            foreach (var group in current.GroupBy(k => GioKham.DiaPhuong(k.BatDau).Hour < 12))
            {
                slots.Controls.Add(LabelOf(group.Key ? "Buổi sáng" : "Buổi chiều", 10, true));
                var period = Row();
                foreach (var slot in group)
                {
                    var time = GioKham.DiaPhuong(slot.BatDau).ToString("HH:mm");
                    var button = StyleButton(time, $"workSlot{slot.Ma}", false);
                    button.AccessibleName = $"{time} · {SlotState(slot)}";
                    button.MinimumSize = new Size(79, 36);
                    button.AutoSize = false;
                    button.Size = new Size(82, 38);
                    button.Margin = new Padding(3, 3, 4, 3);
                    button.Padding = Padding.Empty;
                    button.Tag = slot;
                    ApplySlotStyle(button, slot, false);
                    if (admin) button.Click += (_, _) =>
                    {
                        foreach (var item in buttons) ApplySlotStyle(item.Button, item.Slot, item.Button == button);
                        UpdateSelection(slot);
                    };
                    else
                    {
                        button.TabStop = false;
                        button.Cursor = Cursors.Default;
                    }
                    buttons.Add((button, slot));
                    period.Controls.Add(button);
                }
                slots.Controls.Add(period);
            }
            if (current.Count == 0) slots.Controls.Add(LabelOf("Chưa lập ca cho ngày này."));
            legend.Visible = current.Count > 0;
            FitCardChildren(calendar);
        }
        WorkspaceCards(calendar, changes);
        var doctors = await Task.Run(() => app.DanhSachBacSi(actor, null)); doctor.DataSource = doctors;
        if (doctors.Find(x => x.Ma == selectedDoctor) is { } selected) doctor.SelectedItem = selected;
        await LoadSlots();
        doctor.SelectionChangeCommitted += async (_, _) => await Safe(LoadSlots); date.ValueChanged += async (_, _) => await Safe(LoadSlots);
        if (changes == null) return;
        Action(tools, "Tạo ca làm việc", "btnTaoLich", () =>
        {
            if (doctor.SelectedItem is BacSi bs) CreateShift(bs, DateOf(date));
            return Task.CompletedTask;
        }, true);
        Action(tools, "Điều chỉnh lịch tuần", "btnSuaTuan", async () =>
        {
            if (doctor.SelectedItem is BacSi bs) await EditRule(bs, DateOf(date));
        });
        edit = Action(tools, "Sửa giờ một ca", "btnSuaGio", () =>
        {
            if (chosen == null) throw new NghiepVuException("Chọn một giờ thuộc ca cần sửa.");
            var shift = chosen.Ca;
            var items = current.Where(k => k.Ca == shift).ToList();
            EditTimes(items[0].BacSi, shift, items.First().BatDau, items.Last().KetThuc);
            return Task.CompletedTask;
        });
        Field(changes, "Phạm vi", scope);
        Field(changes, "Lý do", reason);
        var row = FormActions(changes);
        close = Action(row, "Đóng giờ khám", "btnDong", () => Change(false), true);
        reopen = Action(row, "Mở lại", "btnMoLai", () => Change(true));
        UpdateSelection(null);
        async Task Change(bool open)
        {
            if (chosen is not { } k) throw new NghiepVuException("Chọn khung giờ thuộc ca cần thay đổi.");
            var p = new PhamViCa(k.Ca, scope.SelectedIndex == 0 ? k.Ma : null, open, reason.Text.Trim());
            var key = Guid.NewGuid(); var preview = await Task.Run(() => app.DoiTrangThaiCa(actor, p, key, false));
            if (!Confirm(preview, open ? "Mở lại giờ khám" : "Đóng giờ khám")) return;
            await Task.Run(() => app.DoiTrangThaiCa(actor, p, key, true)); await LoadSlots(); status.Text = "Đã cập nhật lịch làm việc.";
        }
    }

    static void ApplySlotStyle(Button button, KhungGio slot, bool selected)
    {
        SelectionStyle(button, selected);
        if (!selected && (!slot.CaMo || !slot.DangMo)) button.BackColor = Mist;
        else if (!selected && slot.DaDat) button.BackColor = BookedSlot;
    }
    void CreateShift(BacSi doctor, DateOnly day)
    {
        var actor = session!; View("Tạo ca làm việc", "navLichLamViec");
        var form = ScreenCard("Phạm vi lập lịch");
        var previewCard = ScreenCard("Phương án dự kiến", accent: true);
        var plan = LabelOf("");
        previewCard.Controls.Add(plan);
        var type = ListBoxOf("cboLoaiLich"); type.Items.AddRange(["Bổ sung một ngày", "Định kỳ theo tuần"]); type.SelectedIndex = 0; Field(form, "Loại lịch", type);
        var row = Row(); form.Controls.Add(row); var from = Day("dtpTuNgay"); var to = Day("dtpDenNgay");
        from.Value = to.Value = day.ToDateTime(TimeOnly.MinValue); Field(row, "Từ ngày", from); Field(row, "Đến ngày", to); to.Enabled = false;
        var weekdays = new CheckedListBox { Name = "chkThu", Width = 220, Height = 132, CheckOnClick = true, Enabled = false };
        weekdays.Items.AddRange(["Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy", "Chủ nhật"]);
        Field(form, "Thứ áp dụng cho lịch định kỳ", weekdays);
        type.SelectedIndexChanged += (_, _) => { to.Enabled = weekdays.Enabled = type.SelectedIndex == 1; from.AccessibleName = type.SelectedIndex == 1 ? "Từ ngày" : "Ngày bổ sung"; };
        var periods = Row(); form.Controls.Add(periods);
        var morning = new CheckBox { Name = "chkSang", Text = "Ca sáng · 07:00–11:00", Checked = true, AutoSize = true };
        var afternoon = new CheckBox { Name = "chkChieu", Text = "Ca chiều · 13:00–17:00", AutoSize = true }; periods.Controls.Add(morning); periods.Controls.Add(afternoon);
        void UpdatePlan(object? sender, EventArgs args)
        {
            string scope = type.SelectedIndex == 0 ? $"{DateOf(from):dd/MM/yyyy}" : $"{DateOf(from):dd/MM/yyyy} – {DateOf(to):dd/MM/yyyy}";
            plan.Text = $"Bác sĩ: {doctor.Ten}\nChuyên khoa: {doctor.Khoa}\nLoại lịch: {type.Text}\nNgày: {scope}";
        }
        UpdatePlan(null, EventArgs.Empty);
        from.ValueChanged += UpdatePlan; to.ValueChanged += UpdatePlan; type.SelectedIndexChanged += UpdatePlan;
        var buttons = FormActions(form);
        Guid request = Guid.NewGuid(); string? last = null;
        Action(buttons, "Xem trước và tạo ca", "btnXemTruoc", async () =>
        {
            List<string> codes = []; if (morning.Checked) codes.Add("SANG"); if (afternoon.Checked) codes.Add("CHIEU");
            bool recurring = type.SelectedIndex == 1;
            var rule = new QuyTacLich(doctor.Ma, DateOf(from), recurring ? DateOf(to) : DateOf(from), weekdays.CheckedIndices.Cast<int>().Select(i => i + 1).ToArray(), codes.ToArray(), recurring);
            var signature = System.Text.Json.JsonSerializer.Serialize(rule); if (signature != last) { request = Guid.NewGuid(); last = signature; }
            var shifts = await Task.Run(() => app.XemTruoc(actor, rule));
            string detail = string.Join("\n", shifts.Take(8).Select(c => $"{c.Ngay:dd/MM/yyyy} · {GioKham.DiaPhuong(c.BatDau):HH:mm} – {GioKham.DiaPhuong(c.KetThuc):HH:mm}"));
            if (!Confirm($"{doctor.Ten}\n{shifts.Count} ca · {shifts.Count * 12} khung giờ\n{detail}", "Áp dụng lịch làm việc")) return;
            int count = await Task.Run(() => app.TaoLich(actor, rule, request)); await Schedule(doctor.Ma, shifts[0].Ngay); status.Text = $"Đã tạo {count} ca làm việc cho {doctor.Ten}.";
        }, true);
        Action(buttons, "Quay về lịch làm việc", "btnQuayLai", () => Schedule(doctor.Ma, day));
        WorkspaceCards(form, previewCard);
    }
}
