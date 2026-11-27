using ClinicBooking.Application;
using ClinicBooking.Domain;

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
        AddPage("profile","Hồ sơ cá nhân",()=>new ManHinhHoSoCaNhan(context));
        AddPage("passwordChange","Đổi mật khẩu",()=>new ManHinhDoiMatKhau(context));
        if (ticket.Role is "BN" or "NV")
        {
            AddPage("specialties","Chuyên khoa",()=>new ManHinhChuyenKhoa(context));
            AddPage("doctors","Tra cứu bác sĩ",()=>new ManHinhTraCuuBacSi(context));
            AddPage("booking","Đặt lịch khám",()=>new ManHinhDatLich(context,ticket.Role=="NV"));
        }
        Controls.Add(bar);
        if (ticket.Role=="BN") AddPage("notices","Thông báo",()=>new ManHinhThongBao(context));
        if (ticket.Role is "QTV" or "BS")
            AddPage("schedule","Lịch làm việc",()=>new ManHinhLichLamViec(context,ticket.Role=="QTV"));
        if (ticket.Role is "BN" or "NV" or "BS")
            AddPage("appointments","Lịch hẹn",()=>new ManHinhLichHen(context,ticket.Role));
        if (ticket.Role=="NV") AddPage("reception","Tra cứu lịch hẹn",()=>new ManHinhTraCuuLichHen(context));
        if (ticket.Role=="QTV")
        {
            AddPage("accounts","Tài khoản và phân quyền",()=>new ManHinhTaiKhoan(context));
            AddPage("catalogDoctors","Quản lý bác sĩ",()=>new QuanTri.ManHinhBacSi(new DieuKhienBacSi(context)));
            AddPage("catalogSpecialties","Quản lý chuyên khoa",()=>new QuanTri.ManHinhChuyenKhoa(new DieuKhienChuyenKhoa(context)));
        }

        void AddPage(string id,string caption,Func<Form> create)
        {
            var button=new Button { Name=id,Text=caption,AutoSize=true };
            button.Click+=(_,_)=> { using var page=create(); page.ShowDialog(this); };
            bar.Controls.Add(button);
        }
    }
}
