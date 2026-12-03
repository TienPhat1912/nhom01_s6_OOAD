namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    async Task Catalog(bool doctors)
    {
        var actor = session!;
        var data = await Task.Run(() =>
            (Rows: app.DanhMuc(actor, doctors), Related: app.DanhMuc(actor, !doctors)));
        var relatedNames = data.Related.ToDictionary(item => item.Ma, item => item.Ten, StringComparer.OrdinalIgnoreCase);
        var doctorCounts = data.Related.ToLookup(item => item.Khoa, StringComparer.OrdinalIgnoreCase);
        string Group(MucDanhMuc item) => doctors
            ? relatedNames.GetValueOrDefault(item.Khoa ?? "", item.Khoa ?? "")
            : $"{doctorCounts[item.Ma].Count()} bác sĩ";

        string entity = doctors ? "bác sĩ" : "chuyên khoa";
        var detail = ManagementDetail(out var title, out var metadata, out var actions);
        var view = ManagementDirectory(doctors ? "Bác sĩ" : "Chuyên khoa",
            doctors ? "navBacSi" : "navChuyenKhoa", "Danh sách " + entity, "Thêm " + entity, "btnThem",
            () => CatalogEdit(doctors, null), detail, doctors ? "dgvBacSi" : "dgvChuyenKhoa",
            "Mã", doctors ? "Tên bác sĩ" : "Tên chuyên khoa", doctors ? "Chuyên khoa" : "Quy mô", "Trạng thái");
        var edit = Action(actions, "Sửa thông tin", "btnSua",
            () => view.Grid.CurrentRow?.Tag is MucDanhMuc item ? CatalogEdit(doctors, item) : Task.CompletedTask, true);
        BindDirectory(view, data.Rows,
            item => MatchesActivity(view.Filter, item.HoatDong) &&
                MatchesTerm(view.Search.Text.Trim(), $"{item.Ma} {item.Ten}", Group(item)),
            item => [item.Ma, item.Ten, Group(item), Activity(item.HoatDong)],
            item =>
            {
                title.Text = item?.Ten ?? "Chi tiết";
                metadata.Text = item == null ? "Chọn một dòng để xem thông tin."
                    : $"Mã: {item.Ma}\n{(doctors ? "Chuyên khoa: " : "Quy mô: ")}{Group(item)}\n{Activity(item.HoatDong)}";
                edit.Enabled = item != null;
            });
    }
    async Task CatalogEdit(bool doctors, MucDanhMuc? before)
    {
        var actor = session!;
        string entity = doctors ? "bác sĩ" : "chuyên khoa";
        View((before == null ? "Thêm " : "Cập nhật ") + entity, doctors ? "navBacSi" : "navChuyenKhoa");
        var editor = ManagementEditor(out var form);
        editor.Controls.Add(LabelOf("Thông tin " + entity, 13, true), 0, 0);

        var code = Input("txtMa");
        code.Text = before?.Ma;
        code.ReadOnly = before != null;
        var name = Input("txtTen");
        name.Text = before?.Ten;
        var info = Input("txtMoTa");
        info.Multiline = true;
        info.ScrollBars = ScrollBars.Vertical;
        info.Text = before?.MoTa;
        ManagementField(form, 0, 0, "Mã", code);
        ManagementField(form, 0, 1, doctors ? "Họ tên bác sĩ" : "Tên chuyên khoa", name);
        var khoa = ListBoxOf("cboKhoa");
        int descriptionRow = doctors ? 2 : 1;
        if (doctors)
        {
            var entries = await Task.Run(() => app.DanhMuc(actor, false));
            var options = entries.Where(x => x.HoatDong || x.Ma == before?.Khoa).ToList();
            khoa.DataSource = options;
            khoa.DisplayMember = nameof(MucDanhMuc.Ten);
            if (before != null) khoa.SelectedItem = options.FirstOrDefault(x => x.Ma == before.Khoa);
            ManagementField(form, 1, 0, "Chuyên khoa", khoa, 2);
        }
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        if (doctors) form.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 116));
        var active = new CheckBox { Name = "chkDangHoatDong", Text = "Đang hoạt động", Checked = before?.HoatDong ?? true, AutoSize = true };
        ManagementField(form, descriptionRow, 0, "Mô tả", info, 2);
        form.Controls.Add(active, 0, descriptionRow + 1);
        var buttons = Row();
        editor.Controls.Add(buttons, 0, 2);

        var detail = ManagementDetail(out var detailTitle, out var metadata, out var detailActions);
        detailTitle.Text = "Ảnh hưởng đến lịch";
        string tip = before == null ? "Kiểm tra thông tin trước khi thêm vào danh mục."
            : "Kiểm tra lịch liên quan trước khi đổi chuyên khoa hoặc ngừng hoạt động.";
        metadata.Text = tip;
        MucDanhMuc ReadForm() => new(code.Text.Trim(), name.Text.Trim(), info.Text.Trim(), active.Checked,
            (khoa.SelectedItem as MucDanhMuc)?.Ma);
        Action(detailActions, "Xem ảnh hưởng", "btnXemAnhHuong", async () =>
        {
            var after = ReadForm();
            metadata.Text = await Task.Run(() => app.LuuDanhMuc(actor, doctors, before, after, false));
        });
        void ResetPreview(object? sender, EventArgs args) => metadata.Text = tip;
        code.TextChanged += ResetPreview;
        name.TextChanged += ResetPreview;
        info.TextChanged += ResetPreview;
        active.CheckedChanged += ResetPreview;
        khoa.SelectedIndexChanged += ResetPreview;

        Action(buttons, "Lưu thay đổi", "btnLuu", async () =>
        {
            var after = ReadForm();
            var preview = await Task.Run(() => app.LuuDanhMuc(actor, doctors, before, after, false)); if (!Confirm(preview)) return;
            await Task.Run(() => app.LuuDanhMuc(actor, doctors, before, after, true)); await Catalog(doctors); status.Text = "Đã lưu " + after.Ten;
        }, true);
        Action(buttons, "Quay lại", "btnQuayLai", () => Catalog(doctors));
        ManagementWorkspace(editor, detail, doctors ? 404 : 342);
    }
    async Task Accounts()
    {
        var actor = session!;
        var users = await Task.Run(() => app.DanhBa(actor));
        var detail = ManagementDetail(out var title, out var metadata, out var actions);
        var view = ManagementDirectory("Quản lý tài khoản", "navTaiKhoan", "Danh sách tài khoản",
            "Cấp tài khoản", "btnCap", () => AccountEdit(null, false, false), detail, "dgvTaiKhoan",
            "Đăng nhập", "Tên hiển thị", "Vai trò", "Trạng thái");
        Task Edit(bool permission) => view.Grid.CurrentRow?.Tag is ThongTinTaiKhoan user
            ? AccountEdit(user, false, permission) : Task.CompletedTask;
        var edit = Action(actions, "Cập nhật", "btnSua", () => Edit(false), true);
        var grant = Action(actions, "Phân quyền", "btnPhanQuyen", () => Edit(true));
        BindDirectory(view, users,
            user => MatchesActivity(view.Filter, user.HoatDong) &&
                MatchesTerm(view.Search.Text.Trim(), user.ToString(), Role(user.VaiTro)),
            user => [user.Login, user.Ten, Role(user.VaiTro), Activity(user.HoatDong)],
            user =>
            {
                title.Text = user?.Ten ?? "Chi tiết";
                metadata.Text = user == null ? "Chọn tài khoản để xem chi tiết."
                    : $"{user.Login}\n{Role(user.VaiTro)}\n{Activity(user.HoatDong)}";
                edit.Enabled = grant.Enabled = user != null;
            });
    }
    async Task Profile()
    {
        var actor = session!; var user = (await Task.Run(() => app.DanhBa(actor, true))).Single();
        View("Hồ sơ cá nhân", "navHoSo");
        var profile = ScreenCard(user.Ten, accent: true);
        var role = LabelOf($"{user.Login} · {Role(user.VaiTro)}");
        role.ForeColor = Muted;
        profile.Controls.Add(role);
        var contact = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, BackColor = Mist, Padding = new Padding(10, 5, 12, 7) };
        contact.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108));
        contact.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        contact.Controls.Add(LabelOf("Email", 10, true), 0, 0);
        contact.Controls.Add(LabelOf(user.Email.Length == 0 ? "Chưa cập nhật" : user.Email), 1, 0);
        contact.Controls.Add(LabelOf("Điện thoại", 10, true), 0, 1);
        contact.Controls.Add(LabelOf(user.DienThoai.Length == 0 ? "Chưa cập nhật" : user.DienThoai), 1, 1);
        profile.Controls.Add(contact);
        var actions = FormActions(profile);
        Action(actions, "Sửa thông tin", "btnSua", () => AccountEdit(user, true, false), true);
        Action(actions, "Đổi mật khẩu", "btnDoiMatKhau", () =>
        {
            View("Đổi mật khẩu", "navHoSo");
            var fields = ScreenCard("Thông tin xác thực", accent: true);
            var old = Input("txtMatKhauHienTai", "", true); var next = Input("txtMatKhauMoi", "Ít nhất 8 ký tự", true); var repeat = Input("txtNhapLai", "", true);
            Field(fields, "Mật khẩu hiện tại", old); Field(fields, "Mật khẩu mới", next); Field(fields, "Nhập lại", repeat);
            var show = new CheckBox { Text = "Hiện mật khẩu", AutoSize = true };
            show.CheckedChanged += (_, _) => old.UseSystemPasswordChar = next.UseSystemPasswordChar = repeat.UseSystemPasswordChar = !show.Checked;
            fields.Controls.Add(show);
            var buttons = FormActions(fields);
            AcceptButton = Action(buttons, "Lưu mật khẩu", "btnLuu", async () =>
            {
                string o = old.Text, n = next.Text; if (n != repeat.Text) throw new NghiepVuException("Hai mật khẩu chưa khớp.");
                await Task.Run(() => app.DoiMatKhau(actor, o, n)); await Profile(); status.Text = "Đã đổi mật khẩu.";
            }, true);
            Action(buttons, "Quay lại", "btnQuayLai", Profile);
            WorkspaceCards(fields);
            return Task.CompletedTask;
        });
        WorkspaceCards(profile);
    }
    async Task AccountEdit(ThongTinTaiKhoan? before, bool personal, bool permission)
    {
        var actor = session!;
        View(personal ? "Cập nhật hồ sơ" : permission ? "Phân quyền tài khoản" :
            before == null ? "Cấp tài khoản" : "Cập nhật tài khoản", personal ? "navHoSo" : "navTaiKhoan");
        var editor = ManagementEditor(out var form);
        editor.Controls.Add(LabelOf("Thông tin tài khoản", 13, true), 0, 0);
        form.RowCount = 4;
        for (int i = 0; i < 4; i++) form.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        var login = Input("txtTenDangNhap"); login.Text = before?.Login; login.ReadOnly = personal || permission;
        var name = Input("txtTenHienThi"); name.Text = before?.Ten; name.ReadOnly = permission;
        ManagementField(form, 0, 0, "Tên đăng nhập", login);
        ManagementField(form, 0, 1, "Tên hiển thị", name);
        var password = Input("txtMatKhau", "Ít nhất 8 ký tự", true);
        if (before == null) ManagementField(form, 1, 0, "Mật khẩu khởi tạo", password, 2);
        var email = Input("txtEmail"); email.Text = before?.Email; var phone = Input("txtDienThoai"); phone.Text = before?.DienThoai;
        if (!permission)
        {
            int contactRow = before == null ? 2 : 1;
            ManagementField(form, contactRow, 0, "Email", email);
            ManagementField(form, contactRow, 1, "Điện thoại", phone);
        }
        var role = ListBoxOf("cboVaiTro"); role.Items.AddRange(before == null ? ["NV", "BS", "QTV"] : ["NV", "BS", "QTV", "BN"]); role.SelectedItem = before?.VaiTro ?? "NV";
        role.FormattingEnabled = true;
        role.Format += (_, args) =>
        {
            if (args.ListItem is string code) args.Value = Role(code);
        };
        string SelectedRole() => role.SelectedItem as string ?? before?.VaiTro ?? "NV";
        var doctor = ListBoxOf("cboLienKetBacSi");
        if (permission || before == null)
        {
            int roleRow = permission ? 1 : 3;
            ManagementField(form, roleRow, 0, "Vai trò", role);
            ManagementField(form, roleRow, 1, "Hồ sơ bác sĩ", doctor);
            var docs = await Task.Run(() => app.DanhMuc(actor, true)); doctor.DataSource = docs; doctor.SelectedItem = docs.FirstOrDefault(x => x.Ma == before?.BacSi);
            doctor.DisplayMember = nameof(MucDanhMuc.Ten);
            doctor.Enabled = SelectedRole() == "BS"; role.SelectedIndexChanged += (_, _) => doctor.Enabled = SelectedRole() == "BS";
        }
        var active = new CheckBox { Text = "Đang hoạt động", Checked = before?.HoatDong ?? true, AutoSize = true };
        if (before != null && !personal && !permission) form.Controls.Add(active, 0, 2);
        var buttons = Row();
        editor.Controls.Add(buttons, 0, 2);
        Action(buttons, "Xác nhận lưu", "btnLuu", async () =>
        {
            var linked = permission || before == null ? (doctor.SelectedItem as MucDanhMuc)?.Ma : before.BacSi;
            string roleCode = SelectedRole();
            var after = new ThongTinTaiKhoan(before?.Ma ?? 0, login.Text.Trim(), name.Text.Trim(), email.Text.Trim(), phone.Text.Trim(), roleCode, active.Checked, roleCode == "BS" ? linked : null);
            string pwd = password.Text;
            if (!Confirm($"{after.Login} · {after.Ten}\n{Role(after.VaiTro)}\nLưu thay đổi?")) return;
            await Task.Run(() => app.LuuTaiKhoan(actor, before, after, pwd, personal));
            if (after.Ma == actor.TaiKhoan.Ma && (!after.HoatDong || after.VaiTro != actor.TaiKhoan.VaiTro)) Login();
            else if (personal) await Profile(); else await Accounts();
            status.Text = "Đã lưu tài khoản.";
        }, true);
        Action(buttons, "Quay lại", "btnQuayLai", personal ? Profile : Accounts);
        editor.Height = before == null ? 386 : 320;
        content.Controls.Add(editor);
        FitManagementWidth(editor);
    }
}
