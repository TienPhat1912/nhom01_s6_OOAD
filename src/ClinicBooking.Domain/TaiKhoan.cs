using System.Data;
using System.Text.Json;

namespace ClinicBooking.Domain;

public sealed class TaiKhoan
{
    public int maTaiKhoan { get; set; }
    public string maVaiTro { get; set; } = string.Empty;
    public string tenDangNhap { get; set; } = string.Empty;
    public string matKhauBam { get; set; } = string.Empty;
    public string tenHienThi { get; set; } = string.Empty;
    public string? email { get; set; }
    public string? soDienThoai { get; set; }
    public bool dangHoatDong { get; set; }

    public void capNhatLienHe(string? email,string? sdt)
    {
        this.email=string.IsNullOrWhiteSpace(email)?null:email.Trim();
        soDienThoai=string.IsNullOrWhiteSpace(sdt)?null:sdt.Trim();
    }

    public void doiMatKhau(string bamMoi) => matKhauBam=bamMoi;

    public void ganVaiTro(VaiTro vaiTro) => maVaiTro=vaiTro.maVaiTro;

    public void ngungHoatDong() => dangHoatDong=false;

    public static bool kiemTraDangNhapDuyNhat(IClinicData d,string login) => !kiemTraTonTai(d,login);

    public static int capTaiKhoanVaGanVaiTro(IClinicData d,int actor,AccountIssue e,string password)
    {
        var model=new TaiKhoan(); model.ganVaiTro(new VaiTro {maVaiTro=e.Role});
        int account=taoTaiKhoan(d,e.Login,d.HashPassword(password),model.maVaiTro,new(e.Name,e.Email,e.Phone,null));
        if (e.Role=="BS") d.Query("LinkDoctor",("doctor",e.Doctor),("account",account));
        Audit.Save(d,actor,"CAPTAIKHOAN","TaiKhoan",account.ToString(),e.Role);return account;
    }

    public static ManagedAccount layThongTinQuanLyTaiKhoan(IClinicData d,int id) => ManagedAccounts.Get(d,id);

    public static ManagedAccount layTaiKhoanVaVaiTro(IClinicData d,int id) => ManagedAccounts.Get(d,id);

    public static void kiemTraTrungPhamViVaQuanTriCuoiCung(IClinicData d,AccountChange c)
    {
        if (ManagedAccounts.Get(d,c.Original.Id)!=c.Original) throw new InvalidOperationException("Tài khoản vừa thay đổi. Hãy tải lại.");
        var n=c.Updated;
        IdentityRules.LoginName(n.Login);IdentityRules.Contact(new(n.Name,n.Email,n.Phone,null),d.UtcNow);
        var other=d.Query("AccountByLogin",("login",n.Login.Trim().ToLowerInvariant())).First();
        if (other!=null && other.Field<int>("MaTaiKhoan")!=c.Original.Id) throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
        if (n.Role!=c.Original.Role) throw new InvalidOperationException("Đổi vai trò qua chức năng Phân quyền.");
        ManagedAccounts.LastAdmin(d,c.Original,n.Role,n.Active);
    }

    public static void capNhatNeuDuLieuVanHienHanh(IClinicData d,int actor,AccountChange c)
    {
        kiemTraTrungPhamViVaQuanTriCuoiCung(d,c);
        var n=c.Updated; var account=new TaiKhoan {dangHoatDong=true};if (!n.Active) account.ngungHoatDong();
        d.Query("SetAccount",("id",c.Original.Id),("login",n.Login.Trim().ToLowerInvariant()),("name",n.Name.Trim()),
            ("email",n.Email),("phone",n.Phone),("active",account.dangHoatDong));
        Audit.Save(d,actor,"SUA_TAIKHOAN","TaiKhoan",c.Original.Id.ToString(),JsonSerializer.Serialize(c));
    }

    public static void kiemTraQuanTriCuoiCungVaVaiTro(IClinicData d,AccountChange c)
    {
        if (ManagedAccounts.Get(d,c.Original.Id)!=c.Original) throw new InvalidOperationException("Tài khoản vừa thay đổi.");
        var role=c.Updated.Role;
        if (role is not ("BN" or "QTV" or "NV" or "BS") || role=="BN" && c.Original.Patient==null)
            throw new InvalidOperationException("Vai trò không phù hợp với hồ sơ.");
        ManagedAccounts.LastAdmin(d,c.Original,role,c.Original.Active);
    }

    public static void ganVaiTroVaGhiLichSu(IClinicData d,int actor,AccountChange c)
    {
        var model=new TaiKhoan();model.ganVaiTro(new VaiTro {maVaiTro=c.Updated.Role});
        var doctor=model.maVaiTro=="BS"?c.Updated.Doctor:null;
        d.Query("SetRole",("id",c.Original.Id),("role",model.maVaiTro),("doctor",doctor));
        if (doctor!=null) d.Query("LinkDoctor",("doctor",doctor),("account",c.Original.Id));
        Audit.Save(d,actor,"PHANQUYEN","TaiKhoan",c.Original.Id.ToString(),$"{c.Original.Role} → {model.maVaiTro}");
    }

    public static TaiKhoan xacThucVaKiemTraTrangThai(IClinicData data, string username, string password)
    {
        var row = data.Query("AccountByLogin", ("login", username.Trim().ToLowerInvariant())).First();
        if (row == null || !data.VerifyPassword(password, row.Field<string>("MatKhauBam")!))
            throw new InvalidOperationException("Thông tin đăng nhập không hợp lệ.");
        if (!row.Field<bool>("DangHoatDong"))
            throw new InvalidOperationException("Tài khoản đã ngừng hoạt động. Vui lòng liên hệ người phụ trách.");
        return new TaiKhoan
        {
            maTaiKhoan = row.Field<int>("MaTaiKhoan"),
            maVaiTro = row.Field<string>("MaVaiTro")!,
            tenDangNhap = row.Field<string>("TenDangNhap")!,
            tenHienThi = row.Field<string>("TenHienThi")!,
            dangHoatDong = true
        };
    }

    public static bool kiemTraTonTai(IClinicData d,string username) => d.Query("AccountByLogin",("login",username.Trim().ToLowerInvariant())).Rows.Count>0;

    public static int taoTaiKhoan(IClinicData d,string login,string hash,string role,PersonalInfo info) =>
        d.Query("AddAccount",("role",role),("login",login.Trim().ToLowerInvariant()),("hash",hash),("name",info.Name.Trim()),("email",info.Email),("phone",info.Phone)).Rows[0].Field<int>("MaTaiKhoan");

    public static DataRow layHoSoCaNhan(IClinicData d,int account) => d.Query("Profile",("account",account)).First() ?? throw new InvalidOperationException("Không tìm thấy hồ sơ.");

    public static void capNhatThongTinCaNhan(IClinicData d,int account,PersonalInfo info)
    {
        var model=new TaiKhoan {maTaiKhoan=account}; model.capNhatLienHe(info.Email,info.Phone);
        var patient=new BenhNhan(); patient.capNhatHoTen(info.Name); patient.capNhatNgaySinh(info.Birth);
        d.Query("UpdateProfile",("account",account),("name",patient.hoTen),("email",model.email),("phone",model.soDienThoai),("birth",patient.ngaySinh));
    }

    public static bool kiemTraMatKhauHienTai(IClinicData d,int account,string current) =>
        d.VerifyPassword(current,d.Query("CurrentPassword",("account",account)).Rows[0].Field<string>("MatKhauBam")!);

    public static void doiThongTinXacThucAnToan(IClinicData d,int account,string password)
    {
        var model=new TaiKhoan(); model.doiMatKhau(d.HashPassword(password));
        d.Query("UpdatePassword",("account",account),("hash",model.matKhauBam));
    }

    public static string xacDinhPhamViTheoVaiTro(string role,string? ownDoctor,string selected) =>
        role switch
        {
            "BS" when ownDoctor!=null && (selected=="" || selected==ownDoctor) => ownDoctor,
            "QTV" when !string.IsNullOrWhiteSpace(selected) => selected,
            "BN" or "NV" when selected=="" => "",
            _ => throw new UnauthorizedAccessException("Ngoài phạm vi lịch làm việc.")
        };
}
