namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    async Task Booking(LichHen? moving = null)
    {
        var actor = session!;
        bool assisted = actor.TaiKhoan.VaiTro == "NV";
        View(moving != null ? $"Đổi giờ khám · LH{moving.Ma}" : assisted ? "Đặt lịch hộ" : "Đặt lịch khám",
            moving == null ? "navDatLich" : "navLichHen");
        var criteria = ScreenCard();
        var details = ScreenCard("Lịch đang chọn", accent: true);
        var filters = Row();
        var specialty = ListBoxOf("cboChuyenKhoa", 190); var doctor = ListBoxOf("cboBacSi", 200); var day = Day("dtpNgayKham"); day.Value = GioKham.HomNay.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var searchKhoa = Input("txtTimChuyenKhoa", "Tên hoặc mã chuyên khoa"); var searchDoctor = Input("txtTimBacSi", "Tên hoặc mã bác sĩ");
        var lookup = Row();
        searchKhoa.Width = searchDoctor.Width = 153;
        Field(lookup, "Tìm chuyên khoa", searchKhoa);
        Field(lookup, "Tìm bác sĩ", searchDoctor);
        Field(filters, "Chuyên khoa", specialty); Field(filters, "Bác sĩ", doctor); Field(filters, "Ngày khám", day);
        specialty.Width = doctor.Width = 153;
        day.Width = 142;
        doctor.DisplayMember = nameof(BacSi.Ten);
        specialty.DisplayMember = nameof(ChuyenKhoa.Ten);
        var info = LabelOf("");
        info.ForeColor = Muted;
        var people = ListBoxOf("cboBenhNhan", 355);
        var search = Input("txtTimBenhNhan", "Tên, mã hồ sơ hoặc số điện thoại");
        if (assisted && moving == null)
        {
            criteria.Controls.Add(LabelOf("Hồ sơ người khám", 14, true));
            var row = Row(); criteria.Controls.Add(row); Field(row, "Tên, mã hồ sơ hoặc số điện thoại", search);
            Action(row, "Tìm hồ sơ", "btnTimHoSo", async () => { var term = search.Text; people.DataSource = await Task.Run(() => app.BenhNhanDuocChon(actor, term)); people.SelectedIndex = -1; });
            Field(criteria, "Chọn người khám", people);
        }
        else details.Controls.Add(people);
        var all = await Task.Run(() => app.BenhNhanDuocChon(actor));
        people.DataSource = moving == null ? all : all.Where(x => x.Ma == moving.BenhNhan).ToList();
        people.Enabled = moving == null && actor.TaiKhoan.VaiTro == "NV";
        if (!people.Enabled) people.Visible = false;
        if (people.Enabled) people.SelectedIndex = -1;
        criteria.Controls.Add(LabelOf("Bác sĩ và ngày khám", 14, true));
        criteria.Controls.Add(lookup);
        criteria.Controls.Add(filters);
        criteria.Controls.Add(DateStrip(day));
        criteria.Controls.Add(info);
        criteria.Controls.Add(LabelOf("Chọn giờ khám", 14, true));
        var times = Stack();
        criteria.Controls.Add(times);
        var summary = LabelOf("");
        summary.ForeColor = Muted;
        details.Controls.Add(summary);
        var reason = Input("txtLyDoHoTro", "Lý do hỗ trợ");
        if (moving != null && assisted)
        {
            reason.Width = 184;
            Field(details, "Lý do đổi lịch", reason);
        }
        KhungGio? chosen = null; Guid request = Guid.NewGuid();
        Button confirm = null!;
        confirm = Action(details, "Xem lại và xác nhận", "btnXemLai", async () =>
        {
            if (chosen == null || people.SelectedItem is not BenhNhan person || doctor.SelectedItem is not BacSi bs)
                throw new NghiepVuException("Chọn người khám, bác sĩ và khung giờ.");
            var slot = chosen; string note = reason.Text;
            if (!Confirm($"Người khám: {person.HoTen}\nBác sĩ: {bs.Ten}\nChuyên khoa: {bs.Khoa}\nNgày khám: {DateOf(day):dd/MM/yyyy}\nGiờ khám: {slot}",
                moving == null ? "Xác nhận đặt lịch" : $"Xác nhận đổi giờ · LH{moving.Ma}")) return;
            int id;
            try
            {
                id = await Task.Run(() => moving == null ? app.DatLich(actor, person.Ma, slot.Ma, request) :
                    app.XuLyLich(actor, moving.Ma, "DOI", slot.Ma, note, request, person.Ma));
            }
            catch (NghiepVuException) { await LoadSlots(); throw; }
            View(moving == null ? "Đặt lịch thành công" : "Đã đổi giờ khám", "navLichHen");
            var receipt = ScreenCard($"LH{id} · {person.HoTen}", accent: true);
            receipt.Controls.Add(LabelOf($"Bác sĩ: {bs.Ten}\nChuyên khoa: {bs.Khoa}\nNgày khám: {DateOf(day):dd/MM/yyyy}\nGiờ khám: {slot}"));
            Action(FormActions(receipt), "Xem lịch đã lưu", "btnXemLich", () => Appointments(id), true);
            WorkspaceCards(receipt);
        }, true);
        if (moving != null)
            Action(details, "Quay về lịch hẹn", "btnQuayLai", () => Appointments(moving.Ma));

        void Summarize()
        {
            string patient = (people.SelectedItem as BenhNhan)?.HoTen ?? "Chưa chọn hồ sơ";
            string doctorName = (doctor.SelectedItem as BacSi)?.Ten ?? "Chưa chọn bác sĩ";
            summary.Text = $"Người khám: {patient}\nBác sĩ: {doctorName}\nNgày khám: {DateOf(day):dd/MM/yyyy}\nGiờ khám: {chosen?.ToString() ?? "Chưa chọn giờ"}";
            confirm.Enabled = chosen != null && people.SelectedItem != null;
        }
        async Task LoadSlots()
        {
            chosen = null; request = Guid.NewGuid(); confirm.Enabled = false;
            foreach (Control old in times.Controls.Cast<Control>().ToArray()) old.Dispose();
            Summarize();
            if (doctor.SelectedItem is not BacSi bs) { info.Text = "Chưa có bác sĩ phù hợp."; return; }
            var profile = await Task.Run(() => app.ThongTinBacSi(actor, bs.Ma));
            info.Text = $"{profile.Ten} · {profile.GioiThieu}";
            var date = DateOf(day);
            var slots = await Task.Run(() => app.LichNgay(actor, bs.Ma, date));
            var available = slots.Where(k => k.CaMo && k.DangMo && (!k.DaDat || k.Ma == moving?.Khung) && k.BatDau > DateTime.UtcNow);
            var buttons = new List<Button>();
            foreach (var group in available.GroupBy(slot => GioKham.DiaPhuong(slot.BatDau).Hour < 12))
            {
                times.Controls.Add(LabelOf(group.Key ? "Buổi sáng" : "Buổi chiều", 10, true));
                var period = Row();
                foreach (var slot in group)
                {
                    var button = StyleButton(GioKham.DiaPhuong(slot.BatDau).ToString("HH:mm"), "slot" + slot.Ma, false);
                    button.MinimumSize = new Size(68, 36);
                    button.AutoSize = false;
                    button.Size = new Size(70, 36);
                    button.Padding = Padding.Empty;
                    button.Margin = new Padding(3, 3, 4, 3);
                    button.Click += (_, _) =>
                    {
                        foreach (var other in buttons) SelectionStyle(other, other == button);
                        chosen = slot;
                        request = Guid.NewGuid();
                        Summarize();
                    };
                    buttons.Add(button);
                    period.Controls.Add(button);
                }
                times.Controls.Add(period);
            }
            if (times.Controls.Count == 0) times.Controls.Add(LabelOf("Ngày này đã hết giờ trống. Bạn có thể chọn ngày hoặc bác sĩ khác."));
            FitCardChildren(criteria);
        }
        async Task LoadDoctors()
        {
            string? key = (specialty.SelectedItem as ChuyenKhoa)?.Ma;
            var term = searchDoctor.Text.Trim();
            doctor.DataSource = key == null ? new List<BacSi>() : await Task.Run(() => app.DanhSachBacSi(actor, key, term));
            await LoadSlots();
        }
        async Task Search()
        {
            var term = searchKhoa.Text.Trim(); var old = (specialty.SelectedItem as ChuyenKhoa)?.Ma;
            var rows = await Task.Run(() => app.Khoa(actor, term));
            specialty.DataSource = rows; if (rows.Find(x => x.Ma == old) is { } current) specialty.SelectedItem = current;
            await LoadDoctors();
        }
        var findDoctor = Action(lookup, "Tìm", "btnTimBacSi", Search);
        findDoctor.Margin = new Padding(3, 29, 5, 3);
        WorkspaceCards(criteria, details);
        await Search();
        specialty.SelectionChangeCommitted += async (_, _) => await Safe(LoadDoctors);
        doctor.SelectionChangeCommitted += async (_, _) => await Safe(LoadSlots);
        day.ValueChanged += async (_, _) => await Safe(LoadSlots);
        people.SelectionChangeCommitted += (_, _) => request = Guid.NewGuid();
        people.SelectedIndexChanged += (_, _) => Summarize();
        reason.TextChanged += (_, _) => request = Guid.NewGuid();
    }

    async Task Appointments(int? selected = null, bool reception = false)
    {
        var actor = session!;
        View(reception ? "Tiếp nhận hôm nay" : actor.TaiKhoan.VaiTro switch
        {
            "NV" => "Tra cứu lịch hẹn",
            "BS" => "Lịch khám của tôi",
            _ => "Lịch hẹn của tôi"
        }, reception ? "navTiepNhan" : "navLichHen");
        var list = ScreenCard("Danh sách lịch");
        var details = ScreenCard(accent: true);
        var row = Row(); list.Controls.Add(row);
        var term = Input("txtTim", "Mã lịch, họ tên, điện thoại"); term.Width = 205; Field(row, "Tìm lịch", term);
        var filter = ListBoxOf("cboTrangThai", 142); filter.Items.AddRange(["Tất cả", "Đã xác nhận", "Đã tiếp nhận", "Đã hủy", "Không đến"]); filter.SelectedIndex = 0; Field(row, "Trạng thái", filter);
        var range = Row(); var from = Day("dtpTuNgay"); var to = Day("dtpDenNgay");
        from.ShowCheckBox = to.ShowCheckBox = true; from.Checked = to.Checked = false;
        if (!reception)
        {
            Field(range, "Từ ngày", from); Field(range, "Đến ngày", to);
            list.Controls.Add(range);
        }
        else list.Controls.Add(LabelOf(GioKham.HomNay.ToString("dddd, dd/MM/yyyy", Vietnamese)));
        bool showPatient = actor.TaiKhoan.VaiTro != "BN";
        bool showDoctor = actor.TaiKhoan.VaiTro != "BS";
        var table = DataTable("dgvLichHen", "Danh sách lịch hẹn", "Mã", "Người khám", "Bác sĩ", "Giờ khám", "Trạng thái");
        table.Height = 278;
        table.Columns[0].FillWeight = 58;
        table.Columns[1].FillWeight = 126;
        table.Columns[2].FillWeight = 110;
        table.Columns[3].FillWeight = 114;
        table.Columns[4].FillWeight = 121;
        table.Columns[1].Visible = showPatient;
        table.Columns[2].Visible = showDoctor;
        list.Controls.Add(table);
        var count = LabelOf("");
        count.ForeColor = Muted;
        list.Controls.Add(count);
        var detailTitle = LabelOf("Chi tiết lịch hẹn", 14, true);
        details.Controls.Add(detailTitle);
        var detail = LabelOf("");
        detail.ForeColor = Muted;
        details.Controls.Add(detail);
        var actions = FormActions(details);
        WorkspaceCards(list, details);
        LichHen? Current() => table.CurrentRow?.Tag as LichHen;
        async Task LoadRows()
        {
            string query = term.Text;
            int? activeId = Current()?.Ma ?? selected;
            var rows = await Task.Run(() => app.LichHenCuaToi(actor, query));
            table.Rows.Clear();
            foreach (var item in rows.Where(x => (!reception || DateOnly.FromDateTime(GioKham.DiaPhuong(x.BatDau)) == GioKham.HomNay) && (filter.SelectedIndex == 0 || filter.Text == x.TenTrangThai)))
            {
                var local = DateOnly.FromDateTime(GioKham.DiaPhuong(item.BatDau));
                if (!reception && ((from.Checked && local < DateOf(from)) || (to.Checked && local > DateOf(to)))) continue;
                int index = table.Rows.Add("LH" + item.Ma, item.NguoiKham, item.BacSi, GioKham.DiaPhuong(item.BatDau).ToString("dd/MM HH:mm"), item.TenTrangThai);
                table.Rows[index].Tag = item;
                if (item.Ma == activeId) table.CurrentCell = table.Rows[index].Cells[0];
            }
            if (table.CurrentRow == null && table.Rows.Count > 0) table.CurrentCell = table.Rows[0].Cells[0];
            count.Text = table.Rows.Count == 0 ? "Chưa có lịch phù hợp." : $"{table.Rows.Count} lịch hẹn";
            Display();
        }
        void Display()
        {
            var item = Current();
            detailTitle.Text = item == null ? "Chi tiết lịch hẹn" : $"LH{item.Ma}";
            detail.Text = item == null ? "Chọn một lịch để xem chi tiết."
                : $"Trạng thái: {item.TenTrangThai}\nNgười khám: {item.NguoiKham} (BN{item.BenhNhan})\nBác sĩ: {item.BacSi}\nGiờ khám: {GioKham.DiaPhuong(item.BatDau):dd/MM/yyyy HH:mm}";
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
        var find = Action(row, "Tìm lịch", "btnTim", LoadRows);
        find.Margin = new Padding(3, 30, 5, 3);
        AcceptButton = find;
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
            if (!Confirm($"Mã lịch: LH{item.Ma}\nNgười khám: {item.NguoiKham} (BN{item.BenhNhan})\nBác sĩ: {item.BacSi}\nGiờ khám: {GioKham.DiaPhuong(item.BatDau):dd/MM/yyyy HH:mm}", action)) return;
            await Task.Run(() => app.XuLyLich(actor, item.Ma, op, null, note, Guid.NewGuid(), item.BenhNhan)); await LoadRows();
        }
        table.SelectionChanged += (_, _) => Display(); filter.SelectionChangeCommitted += async (_, _) => await Safe(LoadRows);
        from.ValueChanged += async (_, _) => await Safe(LoadRows); to.ValueChanged += async (_, _) => await Safe(LoadRows);
        await LoadRows();
    }
    async Task Inbox()
    {
        var actor = session!; View("Thông báo", "navThongBao");
        await Task.Run(app.XuLyNhacDenHan);
        var inbox = ScreenCard("Hộp thư");
        var pane = ScreenCard("Chi tiết thông báo", accent: true);
        var dates = Row(); inbox.Controls.Add(dates); var from = Day("dtpTuNgay"); var to = Day("dtpDenNgay");
        from.ShowCheckBox = to.ShowCheckBox = true; from.Checked = to.Checked = false; Field(dates, "Từ ngày", from); Field(dates, "Đến ngày", to);
        var results = DataTable("dgvThongBao", "Hộp thư", "Thời điểm", "Thông báo");
        results.Columns[0].FillWeight = 95;
        results.Columns[1].FillWeight = 245;
        results.Height = 260;
        inbox.Controls.Add(results);
        var message = LabelOf("");
        pane.Controls.Add(message);
        int? notification = null;
        var open = Action(pane, "Xem lịch liên quan", "btnLichLienQuan", async () =>
        {
            if (notification is not int id) return;
            var item = await Task.Run(() => app.DocThongBao(actor, id));
            await Appointments(item.MaLichHen);
        }, true);
        void SelectMessage()
        {
            var row = results.CurrentRow;
            notification = row?.Cells[1].Tag as int?;
            message.Text = row == null ? "Chọn một thông báo để xem nội dung."
                : $"{row.Cells[0].Value}\n{row.Cells[1].Value}";
            open.Enabled = notification.HasValue;
        }
        async Task LoadMessages()
        {
            DateOnly? start = from.Checked ? DateOf(from) : null, end = to.Checked ? DateOf(to) : null;
            if (start > end) throw new NghiepVuException("Ngày kết thúc phải từ ngày bắt đầu.");
            var items = await Task.Run(() => app.HopThu(actor, start, end));
            results.Rows.Clear();
            foreach (var item in items)
            {
                int index = results.Rows.Add(GioKham.DiaPhuong(item.Tao).ToString("dd/MM HH:mm"), item.NoiDung);
                results.Rows[index].Tag = item.Lich;
                results.Rows[index].Cells[1].Tag = item.MaThongBao;
            }
            if (results.Rows.Count > 0) results.CurrentCell = results.Rows[0].Cells[0];
            SelectMessage();
            if (items.Count == 0) message.Text = "Chưa có thông báo trong khoảng đã chọn.";
        }
        var filter = Action(dates, "Lọc thông báo", "btnLoc", LoadMessages);
        filter.Margin = new Padding(3, 30, 5, 3);
        results.SelectionChanged += (_, _) => SelectMessage();
        WorkspaceCards(inbox, pane);
        await LoadMessages();
    }
}
