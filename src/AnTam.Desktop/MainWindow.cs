using Microsoft.Data.SqlClient;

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
    readonly Label status = new() { Dock = DockStyle.Bottom, Height = 38, Padding = new Padding(18, 7, 10, 4), AccessibleName = "Thông báo", Name = "lblKetQua", AutoEllipsis = true };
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
        var header = new Panel { Dock = DockStyle.Top, Height = 51, BackColor = Color.White };
        var mark = new Panel { BackColor = Green, Size = new Size(28, 28), Location = new Point(20, 11) };
        mark.Paint += (_, args) =>
        {
            args.Graphics.FillRectangle(Brushes.White, 7, 12, 14, 4);
            args.Graphics.FillRectangle(Brushes.White, 12, 7, 4, 14);
        };
        var brand = LabelOf("An Tâm", 14, true);
        brand.Location = new Point(60, 11);
        header.Controls.Add(mark);
        header.Controls.Add(brand);
        header.Paint += (_, args) =>
        {
            using var line = new Pen(Divider);
            args.Graphics.DrawLine(line, 0, header.Height - 1, header.Width, header.Height - 1);
        };
        Controls.Add(header);
        status.TextChanged += (_, _) => status.BackColor = status.Text.Length == 0 ? Mist : Color.White;
        status.BackColor = Mist;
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
        input.AccessibleName = label;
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
                Math.Max(18, (page.ClientSize.Height - content.Height) / 4));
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
        button.FlatAppearance.BorderColor = primary ? Green : Divider;
        button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(8, 79, 70) : SelectedRow;
        button.UseVisualStyleBackColor = false;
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
        busy = true; page.Enabled = nav.Enabled = false; UseWaitCursor = true; status.ForeColor = Green; status.Text = "";
        try { await work(); }
        catch (NghiepVuException ex) { status.ForeColor = Color.Maroon; status.Text = ex.Message; }
        catch (SqlException ex) { status.ForeColor = Color.Maroon; status.Text = ex.Number is 2601 or 2627 ? "Dữ liệu đã tồn tại. Hãy tải lại." : "Không thể hoàn tất thao tác SQL. Kiểm tra kết nối rồi thử lại."; }
        finally { busy = false; if (!IsDisposed) { UseWaitCursor = false; page.Enabled = nav.Enabled = true; } }
    }
    bool Confirm(string text, string heading = "Xác nhận thay đổi")
    {
        using var dialog = new Form
        {
            Name = "dlgXacNhan",
            Text = heading,
            Font = Font,
            BackColor = Color.White,
            ClientSize = new Size(486, Math.Clamp(164 + 24 * text.Split('\n').Length, 255, 400)),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false
        };
        var buttons = Row(); buttons.Dock = DockStyle.Bottom; buttons.Padding = new Padding(16, 6, 12, 10);
        var accept = StyleButton("Xác nhận", "btnXacNhan", true); accept.DialogResult = DialogResult.OK;
        var cancel = StyleButton("Quay lại", "btnQuayLai", false); cancel.DialogResult = DialogResult.Cancel;
        buttons.Controls.Add(cancel); buttons.Controls.Add(accept);
        var detail = new TextBox { Multiline = true, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Color.White, Text = text.ReplaceLineEndings(Environment.NewLine), Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };
        var title = LabelOf(heading, 15, true);
        title.Dock = DockStyle.Top;
        title.Padding = new Padding(0, 0, 0, 12);
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22, 18, 20, 4) };
        panel.Controls.Add(detail);
        panel.Controls.Add(title);
        dialog.Controls.Add(panel);
        dialog.Controls.Add(buttons);
        dialog.AcceptButton = accept; dialog.CancelButton = cancel; dialog.Shown += (_, _) => cancel.Focus();
        return dialog.ShowDialog(this) == DialogResult.OK;
    }
    static string Role(string code) => code switch { "QTV" => "Quản trị viên", "NV" => "Nhân viên", "BS" => "Bác sĩ", _ => "Bệnh nhân" };

    void Login()
    {
        reminder.Stop(); session?.DangXuat(); session = null; nav.Visible = false;
        View("Đăng nhập", "");
        var fields = ScreenCard(accent: true);
        SetCardWidth(fields, 365);
        fields.Controls.Add(content.Controls[0]);
        content.Controls.Add(fields);
        var login = Input("txtTenDangNhap", "Tên đăng nhập"); var pass = Input("txtMatKhau", "Mật khẩu", true);
        Field(fields, "Tên đăng nhập", login); Field(fields, "Mật khẩu", pass);
        FitShortFields(fields, 316);
        var show = new CheckBox { Text = "Hiện mật khẩu", AutoSize = true };
        show.CheckedChanged += (_, _) => pass.UseSystemPasswordChar = !show.Checked; fields.Controls.Add(show);
        var signIn = Action(fields, "Đăng nhập", "btnDangNhap", async () =>
        {
            string user = login.Text, pwd = pass.Text;
            session = await Task.Run(() => app.DangNhap(user, pwd));
            pass.Clear(); await Shell(); reminder.Start();
        }, true);
        signIn.MinimumSize = new Size(318, 40);
        AcceptButton = signIn;
        Action(fields, "Đăng ký tài khoản bệnh nhân", "lnkDangKy", () => { Register(); return Task.CompletedTask; });
        if (IsHandleCreated) BeginInvoke((Action)(() => login.Focus())); else Shown += FocusOnce;
        void FocusOnce(object? sender, EventArgs args) { Shown -= FocusOnce; login.Focus(); }
    }
    void Register()
    {
        View("Đăng ký tài khoản bệnh nhân", "");
        var login = Input("txtTenDangNhap"); var name = Input("txtHoTen"); var pass = Input("txtMatKhau", "Ít nhất 8 ký tự", true);
        var repeat = Input("txtNhapLai", "Nhập lại mật khẩu", true); var birth = Day("dtpNgaySinh"); birth.ShowCheckBox = true; birth.Checked = false;
        var phone = Input("txtSoDienThoai"); var email = Input("txtEmail");
        var fields = ScreenCard("Thông tin đăng nhập", accent: true);
        SetCardWidth(fields, 570);
        var heading = content.Controls[0];
        fields.Controls.Add(heading);
        fields.Controls.SetChildIndex(heading, 0);
        content.Controls.Add(fields);
        var credentials = Row();
        Field(credentials, "Tên đăng nhập", login); Field(credentials, "Mật khẩu", pass); Field(credentials, "Nhập lại mật khẩu", repeat);
        FitShortFields(credentials, 240);
        fields.Controls.Add(credentials);
        var show = new CheckBox { Text = "Hiện mật khẩu", AutoSize = true };
        show.CheckedChanged += (_, _) => repeat.UseSystemPasswordChar = pass.UseSystemPasswordChar = !show.Checked;
        fields.Controls.Add(show);
        fields.Controls.Add(LabelOf("Hồ sơ người khám", 14, true));
        var person = Row();
        Field(person, "Họ tên", name); Field(person, "Ngày sinh", birth); Field(person, "Email", email); Field(person, "Điện thoại", phone);
        FitShortFields(person, 240);
        fields.Controls.Add(person);
        var buttons = FormActions(fields);
        AcceptButton = Action(buttons, "Tạo tài khoản", "btnDangKy", async () =>
        {
            if (pass.Text != repeat.Text) throw new NghiepVuException("Hai mật khẩu chưa khớp.");
            string u = login.Text, p = pass.Text, n = name.Text, e = email.Text, t = phone.Text; DateOnly? d = birth.Checked ? DateOf(birth) : null;
            await Task.Run(() => app.DangKy(u, p, n, d, e, t)); Login(); status.Text = "Đã tạo tài khoản. Bạn có thể đăng nhập.";
        }, true);
        Action(buttons, "Quay lại", "btnQuayLai", () => { Login(); return Task.CompletedTask; });
    }
    async Task Shell()
    {
        foreach (Control old in nav.Controls.Cast<Control>().ToArray()) old.Dispose();
        nav.Visible = true; var user = session!.TaiKhoan;
        var accountName = LabelOf(user.Ten, 12, true);
        accountName.MaximumSize = new Size(164, 0);
        nav.Controls.Add(accountName);
        var role = LabelOf(Role(user.VaiTro), 9);
        role.ForeColor = Muted;
        role.Margin = new Padding(3, 0, 3, 18);
        nav.Controls.Add(role);
        if (user.VaiTro == "NV") Action(nav, "Tiếp nhận hôm nay", "navTiepNhan", () => Appointments(reception: true));
        if (user.VaiTro is "BN" or "NV") Action(nav, user.VaiTro == "BN" ? "Đặt lịch khám" : "Đặt lịch hộ", "navDatLich", () => Booking());
        if (user.VaiTro != "QTV") Action(nav, user.VaiTro switch { "NV" => "Tra cứu lịch hẹn", "BS" => "Lịch khám của tôi", _ => "Lịch hẹn của tôi" }, "navLichHen", () => Appointments());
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
        else await Appointments();
    }
}
