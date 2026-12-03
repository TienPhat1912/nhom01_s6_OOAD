namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    async Task Catalog(bool doctors)
    {
        var actor = session!; View(doctors ? "Danh mục bác sĩ" : "Danh mục chuyên khoa");
        var rows = await Task.Run(() => app.DanhMuc(actor, doctors)); var search = Input("txtTim", "Tìm theo mã hoặc tên"); content.Controls.Add(search);
        var list = new ListBox { Name = "lstDanhMuc", Width = 620, Height = 200 }; content.Controls.Add(list);
        void Filter() => list.DataSource = rows.Where(x => (x.Ma + " " + x.Ten).Contains(search.Text, StringComparison.CurrentCultureIgnoreCase)).ToList();
        Filter(); search.TextChanged += (_, _) => Filter();
        var actions = Row(); content.Controls.Add(actions);
        Action(actions, doctors ? "Thêm bác sĩ" : "Thêm chuyên khoa", "btnThem", () => CatalogEdit(doctors, null), true);
        Action(actions, "Cập nhật", "btnSua", () => list.SelectedItem is MucDanhMuc item ? CatalogEdit(doctors, item) : Task.CompletedTask);
    }
    async Task CatalogEdit(bool doctors, MucDanhMuc? before)
    {
        var actor = session!; View((before == null ? "Thêm " : "Cập nhật ") + (doctors ? "bác sĩ" : "chuyên khoa"));
        var code = Input("txtMa"); code.Text = before?.Ma; code.ReadOnly = before != null; Field(content, "Mã", code);
        var name = Input("txtTen"); name.Text = before?.Ten; Field(content, doctors ? "Họ tên bác sĩ" : "Tên chuyên khoa", name);
        var info = Input("txtMoTa"); info.Width = 440; info.Multiline = true; info.Height = 65; info.Text = before?.MoTa; Field(content, "Giới thiệu", info);
        var khoa = ListBoxOf("cboKhoa"); if (doctors)
        {
            var entries = await Task.Run(() => app.DanhMuc(actor, false));
            khoa.DataSource = entries.Where(x => x.HoatDong || x.Ma == before?.Khoa).ToList();
            if (before != null) khoa.SelectedItem = entries.FirstOrDefault(x => x.Ma == before.Khoa);
            Field(content, "Chuyên khoa", khoa);
        }
        var active = new CheckBox { Text = "Đang hoạt động", Checked = before?.HoatDong ?? true, AutoSize = true }; content.Controls.Add(active);
        Action(content, "Xem ảnh hưởng và lưu", "btnLuu", async () =>
        {
            var after = new MucDanhMuc(code.Text.Trim(), name.Text.Trim(), info.Text.Trim(), active.Checked, (khoa.SelectedItem as MucDanhMuc)?.Ma);
            var preview = await Task.Run(() => app.LuuDanhMuc(actor, doctors, before, after, false)); if (!Confirm(preview)) return;
            await Task.Run(() => app.LuuDanhMuc(actor, doctors, before, after, true)); await Catalog(doctors); status.Text = "Đã lưu " + after.Ten;
        }, true);
        Action(content, "Quay lại", "btnQuayLai", () => Catalog(doctors));
    }
    async Task Accounts()
    {
        var actor = session!; View("Quản lý tài khoản"); var users = await Task.Run(() => app.DanhBa(actor));
        var search = Input("txtTim", "Tên, tài khoản hoặc vai trò"); content.Controls.Add(search);
        var list = new ListBox { Name = "lstTaiKhoan", Width = 680, Height = 245 }; content.Controls.Add(list);
        void Filter() => list.DataSource = users.Where(x => x.ToString().Contains(search.Text, StringComparison.CurrentCultureIgnoreCase)).ToList();
        Filter(); search.TextChanged += (_, _) => Filter();
        var row = Row(); content.Controls.Add(row);
        Action(row, "Cấp tài khoản", "btnCap", () => AccountEdit(null, false, false), true);
        Action(row, "Cập nhật", "btnSua", () => list.SelectedItem is ThongTinTaiKhoan u ? AccountEdit(u, false, false) : Task.CompletedTask);
        Action(row, "Phân quyền", "btnPhanQuyen", () => list.SelectedItem is ThongTinTaiKhoan u ? AccountEdit(u, false, true) : Task.CompletedTask);
    }
    async Task Profile()
    {
        var actor = session!; var user = (await Task.Run(() => app.DanhBa(actor, true))).Single();
        View("Hồ sơ cá nhân"); content.Controls.Add(LabelOf(user.Ten, 16, true)); content.Controls.Add(LabelOf($"{user.Login} · {Role(user.VaiTro)}"));
        content.Controls.Add(LabelOf("Email · " + user.Email)); content.Controls.Add(LabelOf("Điện thoại · " + user.DienThoai));
        Action(content, "Sửa thông tin", "btnSua", () => AccountEdit(user, true, false), true);
        Action(content, "Đổi mật khẩu", "btnDoiMatKhau", () =>
        {
            View("Đổi mật khẩu"); var old = Input("txtMatKhauHienTai", "", true); var next = Input("txtMatKhauMoi", "Ít nhất 8 ký tự", true); var repeat = Input("txtNhapLai", "", true);
            Field(content, "Mật khẩu hiện tại", old); Field(content, "Mật khẩu mới", next); Field(content, "Nhập lại", repeat);
            Action(content, "Lưu mật khẩu", "btnLuu", async () =>
            {
                string o = old.Text, n = next.Text; if (n != repeat.Text) throw new NghiepVuException("Hai mật khẩu chưa khớp.");
                await Task.Run(() => app.DoiMatKhau(actor, o, n)); await Profile(); status.Text = "Đã đổi mật khẩu.";
            }, true);
            Action(content, "Quay lại", "btnQuayLai", Profile); return Task.CompletedTask;
        });
    }
    async Task AccountEdit(ThongTinTaiKhoan? before, bool personal, bool permission)
    {
        var actor = session!; View(personal ? "Cập nhật hồ sơ" : permission ? "Phân quyền tài khoản" : before == null ? "Cấp tài khoản" : "Cập nhật tài khoản");
        var login = Input("txtTenDangNhap"); login.Text = before?.Login; login.ReadOnly = personal || permission; Field(content, "Tên đăng nhập", login);
        var name = Input("txtTenHienThi"); name.Text = before?.Ten; name.ReadOnly = permission; Field(content, "Tên hiển thị", name);
        var password = Input("txtMatKhau", "Ít nhất 8 ký tự", true); if (before == null) Field(content, "Mật khẩu khởi tạo", password);
        var email = Input("txtEmail"); email.Text = before?.Email; var phone = Input("txtDienThoai"); phone.Text = before?.DienThoai;
        if (!permission) { Field(content, "Email", email); Field(content, "Điện thoại", phone); }
        var role = ListBoxOf("cboVaiTro"); role.Items.AddRange(before == null ? ["NV", "BS", "QTV"] : ["NV", "BS", "QTV", "BN"]); role.SelectedItem = before?.VaiTro ?? "NV";
        var doctor = ListBoxOf("cboLienKetBacSi");
        if (permission || before == null)
        {
            Field(content, "Vai trò", role); Field(content, "Hồ sơ bác sĩ", doctor);
            var docs = await Task.Run(() => app.DanhMuc(actor, true)); doctor.DataSource = docs; doctor.SelectedItem = docs.FirstOrDefault(x => x.Ma == before?.BacSi);
            doctor.Enabled = role.Text == "BS"; role.SelectionChangeCommitted += (_, _) => doctor.Enabled = role.Text == "BS";
        }
        var active = new CheckBox { Text = "Đang hoạt động", Checked = before?.HoatDong ?? true, AutoSize = true }; if (before != null && !personal && !permission) content.Controls.Add(active);
        Action(content, "Xác nhận lưu", "btnLuu", async () =>
        {
            var linked = permission || before == null ? (doctor.SelectedItem as MucDanhMuc)?.Ma : before.BacSi;
            var after = new ThongTinTaiKhoan(before?.Ma ?? 0, login.Text.Trim(), name.Text.Trim(), email.Text.Trim(), phone.Text.Trim(), role.Text, active.Checked, role.Text == "BS" ? linked : null);
            string pwd = password.Text;
            if (!Confirm($"{after.Login} · {after.Ten}\n{Role(after.VaiTro)}\nLưu thay đổi?")) return;
            await Task.Run(() => app.LuuTaiKhoan(actor, before, after, pwd, personal));
            if (after.Ma == actor.TaiKhoan.Ma && (!after.HoatDong || after.VaiTro != actor.TaiKhoan.VaiTro)) Login();
            else if (personal) await Profile(); else await Accounts();
            status.Text = "Đã lưu tài khoản.";
        }, true);
        Action(content, "Quay lại", "btnQuayLai", personal ? Profile : Accounts);
    }
}
