using ClinicBooking.Application;

namespace ClinicBooking.WinForms;

internal sealed partial class MainForm : Form
{
    internal MainForm(SessionTicket ticket, ClinicContext context)
    {
        string role = ticket.Role switch { "BN"=>"Bệnh nhân","BS"=>"Bác sĩ","NV"=>"Nhân viên","QTV"=>"Quản trị viên",_=>throw new UnauthorizedAccessException() };
        Text = $"{role} · {ticket.DisplayName}";
        StartPosition=FormStartPosition.CenterScreen;
        ClientSize=new Size(1000,650);
        var bar = new FlowLayoutPanel { Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(10) };
        bar.Controls.Add(new Label {Text=Text,AutoSize=true,Margin=new Padding(8)});
        var logout = new Button { Name="logout",Text="Đăng xuất",AutoSize=true };
        logout.Click += (_,_) => DialogResult=DialogResult.Retry;
        bar.Controls.Add(logout);
        Controls.Add(bar);
    }
}
