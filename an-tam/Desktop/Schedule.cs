namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    Task Schedule() => Schedule(null, null);
    async Task Schedule(string? selectedDoctor, DateOnly? selectedDay)
    {
        var actor = session!; bool admin = actor.TaiKhoan.VaiTro == "QTV";
        View("Lịch làm việc");
        var top = Row(); content.Controls.Add(top); var doctor = ListBoxOf("cboBacSi"); var date = Day("dtpNgay"); date.Value = (selectedDay ?? GioKham.HomNay.AddDays(1)).ToDateTime(TimeOnly.MinValue);
        Field(top, "Bác sĩ", doctor); Field(top, "Ngày làm việc", date);
        var slots = new ListBox { Name = "lstKhungGio", Width = 580, Height = 200, AccessibleName = "Các khung giờ" };
        content.Controls.Add(slots); List<KhungGio> current = [];
        async Task LoadSlots()
        {
            slots.Items.Clear();
            if (doctor.SelectedItem is not BacSi bs) return;
            var day = DateOf(date); current = await Task.Run(() => app.LichNgay(actor, bs.Ma, day));
            foreach (var k in current) slots.Items.Add($"{k}     {(!k.CaMo ? "Ca đã đóng" : !k.DangMo ? "Khung đã đóng" : k.DaDat ? "Đã đặt" : "Còn trống")}");
            if (current.Count == 0) slots.Items.Add("Chưa lập ca cho ngày này.");
        }
        var doctors = await Task.Run(() => app.DanhSachBacSi(actor, null)); doctor.DataSource = doctors;
        if (doctors.Find(x => x.Ma == selectedDoctor) is { } selected) doctor.SelectedItem = selected;
        await LoadSlots();
        doctor.SelectionChangeCommitted += async (_, _) => await Safe(LoadSlots); date.ValueChanged += async (_, _) => await Safe(LoadSlots);
        if (!admin) return;
        var tools = Row(); content.Controls.Add(tools);
        Action(tools, "Tạo ca làm việc", "btnTaoLich", () =>
        {
            if (doctor.SelectedItem is BacSi bs) CreateShift(bs, DateOf(date));
            return Task.CompletedTask;
        }, true);
        Action(tools, "Điều chỉnh lịch tuần", "btnSuaTuan", async () =>
        {
            if (doctor.SelectedItem is BacSi bs) await EditRule(bs, DateOf(date));
        });
        Action(tools, "Sửa giờ một ca", "btnSuaGio", () =>
        {
            if (slots.SelectedIndex < 0 || slots.SelectedIndex >= current.Count) throw new NghiepVuException("Chọn một giờ thuộc ca cần sửa.");
            var shift = current[slots.SelectedIndex].Ca;
            var items = current.Where(k => k.Ca == shift).ToList();
            EditTimes(shift, items.First().BatDau, items.Last().KetThuc);
            return Task.CompletedTask;
        });
        var scope = ListBoxOf("cboPhamVi", 165); scope.Items.AddRange(["Một khung", "Cả ca"]); scope.SelectedIndex = 0; Field(content, "Phạm vi đóng hoặc mở lại", scope);
        var reason = Input("txtLyDo", "Nhập lý do"); Field(content, "Lý do", reason); var row = Row(); content.Controls.Add(row);
        Action(row, "Đóng giờ khám", "btnDong", () => Change(false)); Action(row, "Mở lại", "btnMoLai", () => Change(true));
        async Task Change(bool open)
        {
            if (slots.SelectedIndex < 0 || slots.SelectedIndex >= current.Count) throw new NghiepVuException("Chọn khung giờ thuộc ca cần thay đổi.");
            var k = current[slots.SelectedIndex]; var p = new PhamViCa(k.Ca, scope.SelectedIndex == 0 ? k.Ma : null, open, reason.Text.Trim());
            var key = Guid.NewGuid(); var preview = await Task.Run(() => app.DoiTrangThaiCa(actor, p, key, false));
            if (!Confirm(preview)) return;
            await Task.Run(() => app.DoiTrangThaiCa(actor, p, key, true)); await LoadSlots(); status.Text = "Đã cập nhật lịch làm việc.";
        }
    }
    void CreateShift(BacSi doctor, DateOnly day)
    {
        var actor = session!; View("Tạo ca làm việc"); content.Controls.Add(LabelOf(doctor.Ten + " · " + doctor.Khoa, 14, true));
        var type = ListBoxOf("cboLoaiLich"); type.Items.AddRange(["Bổ sung một ngày", "Định kỳ theo tuần"]); type.SelectedIndex = 0; Field(content, "Loại lịch", type);
        var row = Row(); content.Controls.Add(row); var from = Day("dtpTuNgay"); var to = Day("dtpDenNgay");
        from.Value = to.Value = day.ToDateTime(TimeOnly.MinValue); Field(row, "Từ ngày", from); Field(row, "Đến ngày", to); to.Enabled = false;
        var weekdays = new CheckedListBox { Name = "chkThu", Width = 220, Height = 132, CheckOnClick = true, Enabled = false };
        weekdays.Items.AddRange(["Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy", "Chủ nhật"]);
        Field(content, "Thứ áp dụng cho lịch định kỳ", weekdays);
        type.SelectionChangeCommitted += (_, _) => { to.Enabled = weekdays.Enabled = type.SelectedIndex == 1; };
        var periods = Row(); content.Controls.Add(periods);
        var morning = new CheckBox { Name = "chkSang", Text = "Ca sáng · 07:00–11:00", Checked = true, AutoSize = true };
        var afternoon = new CheckBox { Name = "chkChieu", Text = "Ca chiều · 13:00–17:00", AutoSize = true }; periods.Controls.Add(morning); periods.Controls.Add(afternoon);
        Guid request = Guid.NewGuid(); string? last = null;
        Action(content, "Xem trước và tạo ca", "btnXemTruoc", async () =>
        {
            List<string> codes = []; if (morning.Checked) codes.Add("SANG"); if (afternoon.Checked) codes.Add("CHIEU");
            bool recurring = type.SelectedIndex == 1;
            var rule = new QuyTacLich(doctor.Ma, DateOf(from), recurring ? DateOf(to) : DateOf(from), weekdays.CheckedIndices.Cast<int>().Select(i => i + 1).ToArray(), codes.ToArray(), recurring);
            var signature = System.Text.Json.JsonSerializer.Serialize(rule); if (signature != last) { request = Guid.NewGuid(); last = signature; }
            var shifts = await Task.Run(() => app.XemTruoc(actor, rule));
            string detail = string.Join("\n", shifts.Take(8).Select(c => $"{c.Ngay:dd/MM/yyyy} · {GioKham.DiaPhuong(c.BatDau):HH:mm} – {GioKham.DiaPhuong(c.KetThuc):HH:mm}"));
            if (!Confirm($"{doctor.Ten}\n{shifts.Count} ca · {shifts.Count * 12} khung giờ\n{detail}\n\nÁp dụng lịch làm việc?")) return;
            int count = await Task.Run(() => app.TaoLich(actor, rule, request)); await Schedule(doctor.Ma, shifts[0].Ngay); status.Text = $"Đã tạo {count} ca làm việc cho {doctor.Ten}.";
        }, true);
        Action(content, "Quay về lịch làm việc", "btnQuayLai", Schedule);
    }
}
