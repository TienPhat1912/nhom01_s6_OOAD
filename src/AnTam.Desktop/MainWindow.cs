using Microsoft.Data.SqlClient;
using System.Globalization;

namespace AnTam.Desktop;

public sealed partial class MainWindow : Form
{
    readonly PhongKham app;
    PhienDangNhap? session;
    static readonly Color Green = Color.FromArgb(12, 96, 84);
    static readonly Color Ink = Color.FromArgb(25, 53, 49);
    static readonly Color Mist = Color.FromArgb(244, 247, 245);
    readonly FlowLayoutPanel nav = new() { Dock = DockStyle.Left, Width = 216, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12, 22, 8, 8), AutoScroll = true, BackColor = Color.White };
    readonly Panel page = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(28, 18, 24, 24) };
    readonly Label status = new() { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(16, 10, 8, 4), AccessibleName = "Thông báo", Name = "lblKetQua", BackColor = Color.White };
    readonly System.Windows.Forms.Timer reminder = new() { Interval = 60000 };
    FlowLayoutPanel content = null!;
    bool busy;
    public MainWindow(PhongKham app)
    {
        this.app = app;
        Text = "An Tâm · Quản lý lịch khám"; Name = "AnTam";
        Font = new Font("Segoe UI", 10); ForeColor = Ink; BackColor = Mist; StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1160, 800); MinimumSize = new Size(840, 610);
        Controls.Add(page); Controls.Add(nav); Controls.Add(status);
        page.Resize += (_, _) => AlignPage();
        reminder.Tick += async (_, _) => { if (session != null && !busy) await Safe(async () => { await Task.Run(app.XuLyNhacDenHan); }); };
        FormClosed += (_, _) => { session?.DangXuat(); reminder.Dispose(); };
        Login();
    }
    static FlowLayoutPanel Stack() => new() { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = new Padding(0), Padding = new Padding(0) };
    static FlowLayoutPanel Row() => new() { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Margin = new Padding(0, 3, 0, 6) };
    static Label LabelOf(string title, int size = 10, bool bold = false) => new() { AutoSize = true, MaximumSize = new Size(810, 0), Text = title, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), Margin = new Padding(3, 6, 4, 5) };
    static TextBox Input(string name, string hint = "", bool secret = false) => new() { Name = name, AccessibleName = hint, PlaceholderText = hint, UseSystemPasswordChar = secret, Width = 290, Margin = new Padding(3, 2, 8, 7) };
    static ComboBox ListBoxOf(string name, int width = 230) => new() { Name = name, AccessibleName = name, Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
    static DateTimePicker Day(string name) => new() { Name = name, Width = 155, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = GioKham.HomNay.ToDateTime(TimeOnly.MinValue) };
    static DateOnly DateOf(DateTimePicker picker) => DateOnly.FromDateTime(picker.Value);
    static void Field(Control host, string label, Control input)
    {
        var col = Stack(); col.Margin = new Padding(0, 0, 10, 4);
        col.Controls.Add(LabelOf(label, 10, true)); col.Controls.Add(input); host.Controls.Add(col);
    }
    void View(string title, string? section = null)
    {
        AcceptButton = null; status.Text = ""; page.AutoScrollPosition = Point.Empty;
        foreach (Control old in page.Controls.Cast<Control>().ToArray()) old.Dispose();
        content = Stack(); page.Controls.Add(content); content.BackColor = section == null ? Color.White : Mist;
        content.Padding = new Padding(18, 12, 18, 16);
        content.Controls.Add(LabelOf(title, 22, true));
        foreach (var button in nav.Controls.OfType<Button>().Where(button => button.Name.StartsWith("nav")))
            button.BackColor = button.Name == section ? Color.FromArgb(225, 241, 235) : Color.White;
        if (session == null) content.SizeChanged += (_, _) => AlignPage();
        AlignPage();
    }
    void AlignPage()
    {
        if (content == null || content.IsDisposed) return;
        if (session == null)
            content.Location = new Point(Math.Max(18, (page.ClientSize.Width - content.Width) / 2),
                Math.Max(18, (page.ClientSize.Height - content.Height) / 3));
        else content.Location = new Point(page.Padding.Left, page.Padding.Top);
    }
    static Button StyleButton(string caption, string name, bool primary)
    {
        var button = new Button
        {
            Name = name,
            Text = caption,
            AutoSize = true,
            MinimumSize = new Size(100, 40),
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(10, 3, 10, 3),
            BackColor = primary ? Green : Color.White,
            ForeColor = primary ? Color.White : Ink,
            Cursor = Cursors.Hand,
            Margin = new Padding(3, 5, 7, 5)
        };
        button.FlatAppearance.BorderColor = primary ? Green : Color.LightGray;
        return button;
    }
    Button Action(Control host, string caption, string name, Func<Task> handler, bool primary = false)
    {
        var button = StyleButton(caption, name, primary);
        if (host == nav)
        {
            button.MinimumSize = new Size(166, 40);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 245, 241);
            button.Margin = new Padding(3, 3, 0, 3);
        }
        button.Click += async (_, _) => await Safe(handler);
        host.Controls.Add(button); return button;
    }
    async Task Safe(Func<Task> work)
    {
        if (busy || IsDisposed) return;
        busy = true; page.Enabled = nav.Enabled = false; UseWaitCursor = true; status.Text = "";
        try { await work(); }
        catch (NghiepVuException ex) { status.Text = ex.Message; }
        catch (SqlException ex) { status.Text = ex.Number is 2601 or 2627 ? "Dữ liệu đã tồn tại. Hãy tải lại." : "Không thể hoàn tất thao tác SQL. Kiểm tra kết nối rồi thử lại."; }
        finally { busy = false; if (!IsDisposed) { UseWaitCursor = false; page.Enabled = nav.Enabled = true; } }
    }
    bool Confirm(string text)
    {
        using var dialog = new Form
        {
            Name = "dlgXacNhan",
            Text = "Xác nhận",
            Font = Font,
            BackColor = Color.White,
            ClientSize = new Size(490, 330),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false
        };
        var buttons = Row(); buttons.Dock = DockStyle.Bottom; buttons.Padding = new Padding(12, 5, 12, 10);
        var accept = StyleButton("Xác nhận", "btnXacNhan", true); accept.DialogResult = DialogResult.OK;
        var cancel = StyleButton("Quay lại", "btnQuayLai", false); cancel.DialogResult = DialogResult.Cancel;
        buttons.Controls.Add(cancel); buttons.Controls.Add(accept);
        var detail = new TextBox { Multiline = true, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Color.White, Text = text.ReplaceLineEndings(Environment.NewLine), Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22) }; panel.Controls.Add(detail); dialog.Controls.Add(panel); dialog.Controls.Add(buttons);
        dialog.AcceptButton = accept; dialog.CancelButton = cancel; dialog.Shown += (_, _) => cancel.Focus();
        return dialog.ShowDialog(this) == DialogResult.OK;
    }
    static string Role(string code) => code switch { "QTV" => "Quản trị viên", "NV" => "Nhân viên", "BS" => "Bác sĩ", _ => "Bệnh nhân" };

    void Login()
    {
        reminder.Stop(); session?.DangXuat(); session = null; nav.Visible = false;
        View("Đăng nhập An Tâm");
        var login = Input("txtTenDangNhap", "Tên đăng nhập"); var pass = Input("txtMatKhau", "Mật khẩu", true);
        Field(content, "Tên đăng nhập", login); Field(content, "Mật khẩu", pass);
        var show = new CheckBox { Text = "Hiện mật khẩu", AutoSize = true };
        show.CheckedChanged += (_, _) => pass.UseSystemPasswordChar = !show.Checked; content.Controls.Add(show);
        AcceptButton = Action(content, "Đăng nhập", "btnDangNhap", async () =>
        {
            string user = login.Text, pwd = pass.Text;
            session = await Task.Run(() => app.DangNhap(user, pwd));
            pass.Clear(); await Shell(); reminder.Start();
        }, true);
        Action(content, "Đăng ký tài khoản bệnh nhân", "lnkDangKy", () => { Register(); return Task.CompletedTask; });
        if (IsHandleCreated) BeginInvoke((Action)(() => login.Focus())); else Shown += FocusOnce;
        void FocusOnce(object? sender, EventArgs args) { Shown -= FocusOnce; login.Focus(); }
    }
    void Register()
    {
        View("Đăng ký tài khoản bệnh nhân");
        var login = Input("txtTenDangNhap"); var name = Input("txtHoTen"); var pass = Input("txtMatKhau", "Ít nhất 8 ký tự", true);
        var repeat = Input("txtNhapLai", "Nhập lại mật khẩu", true); var birth = Day("dtpNgaySinh"); birth.ShowCheckBox = true; birth.Checked = false;
        var phone = Input("txtSoDienThoai"); var email = Input("txtEmail");
        Field(content, "Tên đăng nhập", login); Field(content, "Họ tên", name); Field(content, "Ngày sinh", birth);
        Field(content, "Email", email); Field(content, "Điện thoại", phone); Field(content, "Mật khẩu", pass); Field(content, "Nhập lại mật khẩu", repeat);
        Action(content, "Tạo tài khoản", "btnDangKy", async () =>
        {
            if (pass.Text != repeat.Text) throw new NghiepVuException("Hai mật khẩu chưa khớp.");
            string u = login.Text, p = pass.Text, n = name.Text, e = email.Text, t = phone.Text; DateOnly? d = birth.Checked ? DateOf(birth) : null;
            await Task.Run(() => app.DangKy(u, p, n, d, e, t)); Login(); status.Text = "Đã tạo tài khoản. Bạn có thể đăng nhập.";
        }, true);
        Action(content, "Quay lại", "btnQuayLai", () => { Login(); return Task.CompletedTask; });
    }
    async Task Shell()
    {
        foreach (Control old in nav.Controls.Cast<Control>().ToArray()) old.Dispose();
        nav.Visible = true; var user = session!.TaiKhoan;
        nav.Controls.Add(LabelOf("An Tâm", 20, true)); nav.Controls.Add(LabelOf(user.Ten)); nav.Controls.Add(LabelOf(Role(user.VaiTro), 10, true));
        if (user.VaiTro is "BN" or "NV") Action(nav, "Đặt lịch khám", "navDatLich", () => Booking());
        if (user.VaiTro != "QTV") Action(nav, user.VaiTro == "NV" ? "Tra cứu lịch hẹn" : "Lịch hẹn", "navLichHen", () => Appointments());
        if (user.VaiTro == "NV") Action(nav, "Tiếp nhận hôm nay", "navTiepNhan", () => Appointments(reception: true));
        if (user.VaiTro is "QTV" or "BS") Action(nav, "Lịch làm việc", "navLichLamViec", Schedule);
        if (user.VaiTro == "BN") Action(nav, "Thông báo", "navThongBao", Inbox);
        if (user.VaiTro == "QTV")
        {
            Action(nav, "Tài khoản", "navTaiKhoan", Accounts);
            Action(nav, "Bác sĩ", "navBacSi", () => Catalog(true));
            Action(nav, "Chuyên khoa", "navChuyenKhoa", () => Catalog(false));
        }
        Action(nav, "Hồ sơ cá nhân", "navHoSo", Profile);
        Action(nav, "Đăng xuất", "btnDangXuat", () => { Login(); return Task.CompletedTask; });
        if (user.VaiTro is "QTV" or "BS") await Schedule();
        else if (user.VaiTro == "NV") await Appointments(reception: true);
        else await Booking();
    }
}
