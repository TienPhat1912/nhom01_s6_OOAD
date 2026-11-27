using ClinicBooking.Application;
using ClinicBooking.Domain;

namespace ClinicBooking.WinForms;

internal sealed class ManHinhDangNhap : Form
{
    private readonly TextBox username = new() { Name="username", Dock=DockStyle.Fill, MaxLength=100 };
    private readonly TextBox password = new() { Name="password", Dock=DockStyle.Fill, UseSystemPasswordChar=true };
    private readonly Button submit = new() { Name="submit",Text="Đăng nhập", AutoSize=true };
    private readonly Label feedback = new() { Name="feedback",AutoSize=true,MaximumSize=new Size(420,0),ForeColor=Color.Firebrick };
    internal SessionTicket? Ticket;

    internal ManHinhDangNhap(DieuKhienDangNhap login,DieuKhienDangKy registration)
    {
        Text = "Đăng nhập · Quản lý đặt lịch khám";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new(450,330);
        var layout = new TableLayoutPanel { Dock=DockStyle.Fill, Padding=new Padding(24), ColumnCount=1,AutoScroll=true };
        layout.Controls.Add(new Label { Text="Quản lý đặt lịch khám",AutoSize=true,Font=new Font(Font.FontFamily,16,FontStyle.Bold) });
        layout.Controls.Add(new Label { Text="Tên đăng nhập",AutoSize=true });
        layout.Controls.Add(username);
        layout.Controls.Add(new Label { Text="Mật khẩu",AutoSize=true });
        layout.Controls.Add(password);
        layout.Controls.Add(submit);
        var register=new Button {Name="registration",Text="Đăng ký tài khoản bệnh nhân",AutoSize=true};
        register.Click+=(_,_)=>ManHinhDangKy.chonDangKy(this,registration);
        layout.Controls.Add(register);
        layout.Controls.Add(feedback);
        Controls.Add(layout);
        AcceptButton = submit;
        submit.Click += async (_,_) =>
        {
            var name = username.Text;
            var secret = password.Text;
            submit.Enabled=false;
            try
            {
                var result = await Task.Run(() => login.dangNhap(name,secret));
                if (IsDisposed) return;
                Ticket=result;
                DialogResult=DialogResult.OK;
            }
            catch (InvalidOperationException ex) { if (!IsDisposed) feedback.Text=ex.Message; }
            catch (System.Data.Common.DbException) { if (!IsDisposed) feedback.Text="Không thể kết nối SQL Server. Kiểm tra dịch vụ và thử lại."; }
            finally { if (!IsDisposed) submit.Enabled=true; }
        };
        FormClosing += (_,e) => { if (!submit.Enabled && Ticket==null) e.Cancel=true; };
    }
}
