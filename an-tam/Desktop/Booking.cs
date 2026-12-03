namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    async Task Booking(LichHen? moving = null)
    {
        var actor = session!;
        View(moving == null ? "Đặt lịch khám" : $"Đổi giờ khám · LH{moving.Ma}");
        var filters = Row(); content.Controls.Add(filters);
        var specialty = ListBoxOf("cboChuyenKhoa", 190); var doctor = ListBoxOf("cboBacSi", 200); var day = Day("dtpNgayKham"); day.Value = GioKham.HomNay.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var searchKhoa = Input("txtTimChuyenKhoa", "Tên hoặc mã chuyên khoa"); var searchDoctor = Input("txtTimBacSi", "Tên hoặc mã bác sĩ");
        var lookup = Row(); content.Controls.Add(lookup); lookup.Controls.Add(searchKhoa); lookup.Controls.Add(searchDoctor);
        Field(filters, "Chuyên khoa", specialty); Field(filters, "Bác sĩ", doctor); Field(filters, "Ngày khám", day);
        var info = LabelOf(""); content.Controls.Add(info);
        var people = ListBoxOf("cboBenhNhan", 355);
        var search = Input("txtTimBenhNhan", "Tên, mã hồ sơ hoặc số điện thoại");
        if (actor.TaiKhoan.VaiTro == "NV" && moving == null)
        {
            var row = Row(); content.Controls.Add(row); Field(row, "Tìm người khám", search);
            Action(row, "Tìm hồ sơ", "btnTimHoSo", async () => { var term = search.Text; people.DataSource = await Task.Run(() => app.BenhNhanDuocChon(actor, term)); people.SelectedIndex = -1; });
        }
        Field(content, "Người khám", people);
        var all = await Task.Run(() => app.BenhNhanDuocChon(actor));
        people.DataSource = moving == null ? all : all.Where(x => x.Ma == moving.BenhNhan).ToList();
        people.Enabled = moving == null && actor.TaiKhoan.VaiTro == "NV";
        if (people.Enabled) people.SelectedIndex = -1;
        var times = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MaximumSize = new Size(720, 0), WrapContents = true };
        content.Controls.Add(LabelOf("Giờ khám còn trống", 13, true)); content.Controls.Add(times);
        var summary = LabelOf("Chọn một khung giờ để xem lại."); content.Controls.Add(summary);
        var reason = Input("txtLyDoHoTro", "Lý do hỗ trợ");
        if (moving != null && actor.TaiKhoan.VaiTro == "NV") Field(content, "Lý do đổi lịch", reason);
        KhungGio? chosen = null; Guid request = Guid.NewGuid();
        Button confirm = null!;
        confirm = Action(content, "Xem lại và xác nhận", "btnXemLai", async () =>
        {
            if (chosen == null || people.SelectedItem is not BenhNhan person || doctor.SelectedItem is not BacSi bs)
                throw new NghiepVuException("Chọn người khám, bác sĩ và khung giờ.");
            var slot = chosen; string note = reason.Text;
            if (!Confirm($"{person}\n{bs.Ten} · {bs.Khoa}\n{DateOf(day):dd/MM/yyyy} · {slot}\n\n{(moving == null ? "Đặt lịch này?" : $"Đổi giờ cho lịch LH{moving.Ma}?")}")) return;
            int id;
            try
            {
                id = await Task.Run(() => moving == null ? app.DatLich(actor, person.Ma, slot.Ma, request) :
                    app.XuLyLich(actor, moving.Ma, "DOI", slot.Ma, note, request, person.Ma));
            }
            catch (NghiepVuException) { await LoadSlots(); throw; }
            View(moving == null ? "Đặt lịch thành công" : "Đã đổi giờ khám");
            content.Controls.Add(LabelOf($"LH{id} · {person.HoTen}", 16, true)); content.Controls.Add(LabelOf($"{bs.Ten} · {DateOf(day):dd/MM/yyyy} · {slot}"));
            Action(content, "Xem lịch đã lưu", "btnXemLich", () => Appointments(id), true);
        }, true);
        async Task LoadSlots()
        {
            chosen = null; request = Guid.NewGuid(); confirm.Enabled = false;
            foreach (Control old in times.Controls.Cast<Control>().ToArray()) old.Dispose();
            summary.Text = "Chọn một khung giờ để xem lại.";
            if (doctor.SelectedItem is not BacSi bs) { info.Text = "Chưa có bác sĩ phù hợp."; return; }
            info.Text = $"{bs.Ten} · {bs.GioiThieu}";
            var date = DateOf(day);
            var slots = await Task.Run(() => app.LichNgay(actor, bs.Ma, date));
            foreach (var slot in slots.Where(k => k.CaMo && k.DangMo && (!k.DaDat || k.Ma == moving?.Khung) && k.BatDau > DateTime.UtcNow))
            {
                var button = StyleButton(GioKham.DiaPhuong(slot.BatDau).ToString("HH:mm"), "slot" + slot.Ma, false);
                button.Click += (_, _) =>
                {
                    foreach (Button other in times.Controls.OfType<Button>()) { other.BackColor = Color.White; other.ForeColor = Ink; }
                    chosen = slot; request = Guid.NewGuid(); button.BackColor = Green; button.ForeColor = Color.White;
                    summary.Text = $"{bs.Ten} · {date:dd/MM/yyyy} · {slot}"; confirm.Enabled = true;
                };
                times.Controls.Add(button);
            }
            if (times.Controls.Count == 0) times.Controls.Add(LabelOf("Ngày này đã hết giờ trống. Bạn có thể chọn ngày hoặc bác sĩ khác."));
        }
        async Task LoadDoctors()
        {
            string? key = (specialty.SelectedItem as ChuyenKhoa)?.Ma;
            var term = searchDoctor.Text.Trim();
            var doctors = key == null ? [] : await Task.Run(() => app.DanhSachBacSi(actor, key));
            doctor.DataSource = doctors.Where(x => (x.Ma + " " + x.Ten).Contains(term, StringComparison.CurrentCultureIgnoreCase)).ToList();
            await LoadSlots();
        }
        async Task Search()
        {
            var term = searchKhoa.Text.Trim(); var old = (specialty.SelectedItem as ChuyenKhoa)?.Ma;
            var rows = (await Task.Run(() => app.Khoa(actor))).Where(x => (x.Ma + " " + x.Ten).Contains(term, StringComparison.CurrentCultureIgnoreCase)).ToList();
            specialty.DataSource = rows; if (rows.Find(x => x.Ma == old) is { } current) specialty.SelectedItem = current;
            await LoadDoctors();
        }
        Action(lookup, "Tìm", "btnTimBacSi", Search);
        await Search();
        specialty.SelectionChangeCommitted += async (_, _) => await Safe(LoadDoctors);
        doctor.SelectionChangeCommitted += async (_, _) => await Safe(LoadSlots);
        day.ValueChanged += async (_, _) => await Safe(LoadSlots);
        people.SelectionChangeCommitted += (_, _) => request = Guid.NewGuid();
        reason.TextChanged += (_, _) => request = Guid.NewGuid();
    }

    async Task Appointments(int? selected = null, bool reception = false)
    {
        var actor = session!;
        View(reception ? "Tiếp nhận hôm nay" : actor.TaiKhoan.VaiTro == "NV" ? "Tra cứu lịch hẹn" : "Lịch hẹn");
        var row = Row(); content.Controls.Add(row); var term = Input("txtTim", "Mã lịch, họ tên, điện thoại"); row.Controls.Add(term);
        var filter = ListBoxOf("cboTrangThai", 155); filter.Items.AddRange(["Tất cả", "Đã xác nhận", "Đã tiếp nhận", "Đã hủy", "Không đến"]); filter.SelectedIndex = 0; row.Controls.Add(filter);
        var range = Row(); content.Controls.Add(range); var from = Day("dtpTuNgay"); var to = Day("dtpDenNgay");
        from.ShowCheckBox = to.ShowCheckBox = true; from.Checked = to.Checked = false;
        if (!reception) { Field(range, "Từ ngày", from); Field(range, "Đến ngày", to); }
        var table = new DataGridView { Name = "dgvLichHen", Width = 730, Height = 245, ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, AutoGenerateColumns = false };
        foreach (var col in new[] { "Mã lịch", "Người khám", "Bác sĩ", "Giờ khám", "Trạng thái" }) table.Columns.Add(col, col);
        content.Controls.Add(table); var detail = LabelOf(""); content.Controls.Add(detail);
        var actions = Row(); content.Controls.Add(actions);
        LichHen? Current() => table.CurrentRow?.Tag as LichHen;
        async Task LoadRows()
        {
            string query = term.Text; var rows = await Task.Run(() => app.LichHenCuaToi(actor, query));
            table.Rows.Clear();
            foreach (var item in rows.Where(x => (!reception || DateOnly.FromDateTime(GioKham.DiaPhuong(x.BatDau)) == GioKham.HomNay) && (filter.SelectedIndex == 0 || filter.Text == x.TenTrangThai)))
            {
                var local = DateOnly.FromDateTime(GioKham.DiaPhuong(item.BatDau));
                if (!reception && ((from.Checked && local < DateOf(from)) || (to.Checked && local > DateOf(to)))) continue;
                int index = table.Rows.Add("LH" + item.Ma, item.NguoiKham, item.BacSi, GioKham.DiaPhuong(item.BatDau).ToString("dd/MM/yyyy HH:mm"), item.TenTrangThai);
                table.Rows[index].Tag = item;
                if (item.Ma == selected) table.CurrentCell = table.Rows[index].Cells[0];
            }
            Display();
        }
        void Display()
        {
            var item = Current();
            detail.Text = item == null ? "Chưa có lịch phù hợp." : $"LH{item.Ma} · {item.NguoiKham} (BN{item.BenhNhan}) · {item.TenTrangThai}";
            foreach (Control b in actions.Controls)
            {
                var now = DateTime.UtcNow;
                b.Enabled = item?.TrangThai == "XACNHAN" && (b.Name switch
                {
                    "btnKhongDen" => now >= item.KetThuc,
                    "btnTiepNhan" => now < item.KetThuc,
                    _ => actor.TaiKhoan.VaiTro == "BN" ? now.AddHours(2) <= item.BatDau : now < item.BatDau
                });
            }
        }
        Action(row, "Tìm lịch", "btnTim", LoadRows); AcceptButton = (Button)row.Controls[^1];
        if (actor.TaiKhoan.VaiTro != "BS")
        {
            if (!reception)
            {
                Action(actions, "Đổi giờ", "btnDoiLich", async () => { if (Current() is { } item) await Booking(item); });
                Action(actions, "Hủy lịch", "btnHuyLich", () => Transition("HUY"));
            }
            else
            {
                Action(actions, "Tiếp nhận", "btnTiepNhan", () => Transition("TIEPNHAN"), true);
                Action(actions, "Ghi không đến", "btnKhongDen", () => Transition("KHONGDEN"));
            }
        }
        async Task Transition(string op)
        {
            if (Current() is not { } item) return;
            string? note = null;
            if (op == "HUY" && actor.TaiKhoan.VaiTro == "NV")
            {
                note = Microsoft.VisualBasic.Interaction.InputBox("Lý do hỗ trợ hủy lịch", "Hủy lịch");
                if (string.IsNullOrWhiteSpace(note)) return;
            }
            string action = op switch { "HUY" => "Hủy lịch", "TIEPNHAN" => "Tiếp nhận", _ => "Ghi không đến" };
            if (!Confirm($"{action} · LH{item.Ma}\n{item.NguoiKham} · BN{item.BenhNhan}\n{item.BacSi} · {GioKham.DiaPhuong(item.BatDau):dd/MM/yyyy HH:mm}")) return;
            await Task.Run(() => app.XuLyLich(actor, item.Ma, op, null, note, Guid.NewGuid(), item.BenhNhan)); await LoadRows();
        }
        table.SelectionChanged += (_, _) => Display(); filter.SelectionChangeCommitted += async (_, _) => await Safe(LoadRows);
        from.ValueChanged += async (_, _) => await Safe(LoadRows); to.ValueChanged += async (_, _) => await Safe(LoadRows);
        await LoadRows();
    }
    async Task Inbox()
    {
        var actor = session!; View("Thông báo");
        await Task.Run(app.XuLyNhacDenHan);
        var dates = Row(); content.Controls.Add(dates); var from = Day("dtpTuNgay"); var to = Day("dtpDenNgay");
        from.ShowCheckBox = to.ShowCheckBox = true; from.Checked = to.Checked = false; Field(dates, "Từ ngày", from); Field(dates, "Đến ngày", to);
        var results = Stack(); content.Controls.Add(results);
        async Task LoadMessages()
        {
            DateOnly? start = from.Checked ? DateOf(from) : null, end = to.Checked ? DateOf(to) : null;
            if (start > end) throw new NghiepVuException("Ngày kết thúc phải từ ngày bắt đầu.");
            var items = await Task.Run(() => app.HopThu(actor, start, end));
            foreach (Control old in results.Controls.Cast<Control>().ToArray()) old.Dispose();
            if (items.Count == 0) results.Controls.Add(LabelOf("Chưa có thông báo trong khoảng đã chọn."));
            foreach (var item in items)
            {
                results.Controls.Add(LabelOf($"{GioKham.DiaPhuong(item.Tao):dd/MM HH:mm} · {item.NoiDung}"));
                Action(results, "Xem lịch LH" + item.Lich, "btnLich" + item.Ma, () => Appointments(item.Lich));
            }
        }
        Action(dates, "Lọc thông báo", "btnLoc", LoadMessages); await LoadMessages();
    }
}
