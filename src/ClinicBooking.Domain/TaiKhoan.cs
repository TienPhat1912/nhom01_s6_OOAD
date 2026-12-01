using System.Data;
using System.Text.Json;

namespace ClinicBooking.Domain;

public sealed class TaiKhoan(IClinicData? storage=null) : StoredEntity(storage)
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

    public bool kiemTraDangNhapDuyNhat(string tenDangNhap) => !kiemTraTonTai(tenDangNhap);

    public KetQuaThaoTac capTaiKhoanVaGanVaiTro(ThongTinTaiKhoanMoi thongTinTaiKhoan, VaiTro vaiTro, BacSi? hoSoBacSi, TaiKhoan nguoiThucHien)
    {
        var account = taoTaiKhoan(thongTinTaiKhoan.TenDangNhap,thongTinTaiKhoan.MatKhau,vaiTro,thongTinTaiKhoan.LienHe);
        if (vaiTro.maVaiTro=="BS") Data.Query("LinkDoctor",("doctor",hoSoBacSi?.maBacSi),("account",account.maTaiKhoan));
        Audit.Save(Data,nguoiThucHien.maTaiKhoan,"CAPTAIKHOAN","TaiKhoan",account.maTaiKhoan.ToString(),vaiTro.maVaiTro);
        return new("Đã tạo", account.maTaiKhoan.ToString());
    }

    public ThongTinQuanLyTaiKhoan layThongTinQuanLyTaiKhoan(TaiKhoan taiKhoan) => ManagedAccounts.Get(Data,taiKhoan.maTaiKhoan);

    public ThongTinQuanLyTaiKhoan layTaiKhoanVaVaiTro(TaiKhoan taiKhoan) => ManagedAccounts.Get(Data,taiKhoan.maTaiKhoan);

    public KetQuaThaoTac kiemTraTrungPhamViVaQuanTriCuoiCung(TaiKhoan taiKhoan, DuLieuSuaTaiKhoan thayDoi, TaiKhoan nguoiThucHien)
    {
        if (taiKhoan.maTaiKhoan!=thayDoi.Original.Id || ManagedAccounts.Get(Data,taiKhoan.maTaiKhoan)!=thayDoi.Original)
            return new("Dữ liệu đã thay đổi",LyDo:"Tài khoản vừa thay đổi. Hãy tải lại.");
        if (nguoiThucHien.maVaiTro!="QTV") throw new UnauthorizedAccessException("Cần quyền quản trị.");
        var n=thayDoi.Updated;
        if (n.Id!=taiKhoan.maTaiKhoan || n.Role!=thayDoi.Original.Role)
            return new("Sai phạm vi cập nhật",LyDo:"Đổi vai trò qua chức năng Phân quyền.");
        var valid=KetQuaThaoTac.Validate(()=> {
            IdentityRules.LoginName(n.Login);
            IdentityRules.Contact(new(n.Name,n.Email,n.Phone,null),Data.UtcNow);
        });
        if (valid.LyDo!=null) return valid;
        var other=Data.Query("AccountByLogin",("login",n.Login.Trim().ToLowerInvariant())).First();
        if (other!=null && (int)other["MaTaiKhoan"]!=taiKhoan.maTaiKhoan)
            return new("Tên đăng nhập bị trùng",LyDo:"Tên đăng nhập đã tồn tại.");
        return ManagedAccounts.LastAdmin(Data,thayDoi.Original,n.Role,n.Active);
    }

    public KetQuaThaoTac capNhatNeuDuLieuVanHienHanh(TaiKhoan taiKhoan, ThongTinQuanLyTaiKhoan duLieuLucMo, DuLieuSuaTaiKhoan thayDoi, TaiKhoan nguoiThucHien)
    {
        if (duLieuLucMo!=thayDoi.Original) throw new InvalidOperationException("Bản dữ liệu lúc mở không khớp.");
        var c = thayDoi;
        kiemTraTrungPhamViVaQuanTriCuoiCung(taiKhoan,c,nguoiThucHien).KiemTra();
        var n=c.Updated; var account=new TaiKhoan {dangHoatDong=true};if (!n.Active) account.ngungHoatDong();
        Data.Query("SetAccount",("id",c.Original.Id),("login",n.Login.Trim().ToLowerInvariant()),("name",n.Name.Trim()),
            ("email",n.Email),("phone",n.Phone),("active",account.dangHoatDong));
        Audit.Save(Data,nguoiThucHien.maTaiKhoan,"SUA_TAIKHOAN","TaiKhoan",c.Original.Id.ToString(),JsonSerializer.Serialize(c));
        return new("Đã cập nhật");
    }

    public KetQuaThaoTac kiemTraQuanTriCuoiCungVaVaiTro(TaiKhoan taiKhoan, VaiTro vaiTroMoi)
    {
        var current=layTaiKhoanVaVaiTro(taiKhoan);
        var role=vaiTroMoi.maVaiTro;
        if (role is not ("BN" or "QTV" or "NV" or "BS") || role=="BN" && current.Patient==null)
            return new("Vai trò không hợp lệ",LyDo:"Vai trò không phù hợp với hồ sơ.");
        return ManagedAccounts.LastAdmin(Data,current,role,current.Active);
    }

    public KetQuaThaoTac ganVaiTroVaGhiLichSu(TaiKhoan taiKhoan, VaiTro vaiTroMoi, BacSi? hoSoBacSi, TaiKhoan nguoiThucHien)
    {
        var original = layTaiKhoanVaVaiTro(taiKhoan);
        taiKhoan.ganVaiTro(vaiTroMoi);
        var doctor=taiKhoan.maVaiTro=="BS"?hoSoBacSi?.maBacSi:null;
        Data.Query("SetRole",("id",original.Id),("role",taiKhoan.maVaiTro),("doctor",doctor));
        if (doctor!=null) Data.Query("LinkDoctor",("doctor",doctor),("account",original.Id));
        Audit.Save(Data,nguoiThucHien.maTaiKhoan,"PHANQUYEN","TaiKhoan",original.Id.ToString(),$"{original.Role} → {taiKhoan.maVaiTro}");
        return new("Đã cập nhật");
    }

    public KetQuaXacThuc xacThucVaKiemTraTrangThai(string tenDangNhap, string matKhau)
    {
        var row = Data.Query("AccountByLogin", ("login", tenDangNhap.Trim().ToLowerInvariant())).First();
        if (row == null || !Data.VerifyPassword(matKhau, row.Field<string>("MatKhauBam")!))
            return new(null,"Thông tin đăng nhập không hợp lệ.");
        if (!row.Field<bool>("DangHoatDong"))
            return new(null,"Tài khoản đã ngừng hoạt động. Vui lòng liên hệ người phụ trách.");
        return new(new TaiKhoan
        {
            maTaiKhoan = row.Field<int>("MaTaiKhoan"),
            maVaiTro = row.Field<string>("MaVaiTro")!,
            tenDangNhap = row.Field<string>("TenDangNhap")!,
            tenHienThi = row.Field<string>("TenHienThi")!,
            dangHoatDong = true
        });
    }

    public bool kiemTraTonTai(string tenDangNhap) => Data.Query("AccountByLogin",("login",tenDangNhap.Trim().ToLowerInvariant())).Rows.Count>0;

    public TaiKhoan taoTaiKhoan(string tenDangNhap, string matKhau, VaiTro vaiTro, ThongTinLienHe thongTinCaNhan)
    {
        var account = new TaiKhoan {
            tenDangNhap = tenDangNhap.Trim().ToLowerInvariant(), tenHienThi = thongTinCaNhan.Name.Trim(),
            matKhauBam = Data.HashPassword(matKhau), dangHoatDong = true
        };
        account.ganVaiTro(vaiTro);
        account.capNhatLienHe(thongTinCaNhan.Email ?? "", thongTinCaNhan.Phone ?? "");
        account.maTaiKhoan = Data.Query("AddAccount", ("role", account.maVaiTro), ("login", account.tenDangNhap),
            ("hash", account.matKhauBam), ("name", account.tenHienThi), ("email", account.email), ("phone", account.soDienThoai))
            .Rows[0].Field<int>("MaTaiKhoan");
        return account;
    }

    public HoSoCaNhan layHoSoCaNhan(TaiKhoan taiKhoan) {
        var r=Data.Query("Profile",("account",taiKhoan.maTaiKhoan)).First() ?? throw new InvalidOperationException("Không tìm thấy hồ sơ.");
        return new((int)r["MaTaiKhoan"],(string)r["TenHienThi"],r.Field<string>("Email"),r.Field<string>("SoDienThoai"),(string)r["MaVaiTro"],r.Field<string>("HoTen"),r.Field<DateTime?>("NgaySinh"));
    }

    public KetQuaThaoTac capNhatThongTinCaNhan(TaiKhoan taiKhoan, DuLieuSuaCaNhan thongTinMoi)
    {
        var model=new TaiKhoan {maTaiKhoan=taiKhoan.maTaiKhoan}; model.capNhatLienHe(thongTinMoi.Contact.Email ?? "",thongTinMoi.Contact.Phone ?? "");
        var patient=new BenhNhan(); patient.capNhatHoTen(thongTinMoi.Contact.Name); patient.capNhatNgaySinh(thongTinMoi.Contact.Birth);
        Data.Query("UpdateProfile",("account",taiKhoan.maTaiKhoan),("name",patient.hoTen),("email",model.email),("phone",model.soDienThoai),("birth",patient.ngaySinh));
        return new("Đã cập nhật");
    }

    public bool kiemTraMatKhauHienTai(TaiKhoan taiKhoan, string matKhauHienTai) =>
        Data.VerifyPassword(matKhauHienTai,Data.Query("CurrentPassword",("account",taiKhoan.maTaiKhoan)).Rows[0].Field<string>("MatKhauBam")!);

    public KetQuaThaoTac doiThongTinXacThucAnToan(TaiKhoan taiKhoan, string matKhauMoi)
    {
        var model=new TaiKhoan(); model.doiMatKhau(Data.HashPassword(matKhauMoi));
        Data.Query("UpdatePassword",("account",taiKhoan.maTaiKhoan),("hash",model.matKhauBam));
        return new("Đã cập nhật");
    }

    public PhamViTruyCap xacDinhPhamViTheoVaiTro(TaiKhoan taiKhoan, NghiepVuXem nghiepVu)
    {
        var row = Data.Query("CurrentScope",("account",taiKhoan.maTaiKhoan)).First();
        if (row==null) return new("",null,null);
        var viewer = new PhamViTruyCap(row.Field<string>("MaVaiTro")!,row.Field<int?>("MaBenhNhan"),row.Field<string>("MaBacSi"));
        return viewer.Role switch
        {
            "BS" when viewer.Doctor!=null && (string.IsNullOrEmpty(nghiepVu.MaBacSi) || nghiepVu.MaBacSi==viewer.Doctor) => viewer,
            "QTV" when !string.IsNullOrWhiteSpace(nghiepVu.MaBacSi) => viewer with {Doctor=nghiepVu.MaBacSi},
            "BN" when nghiepVu.MaBacSi==null && viewer.Patient!=null => viewer,
            "NV" when nghiepVu.MaBacSi==null => viewer,
            _ => new("",null,null)
        };
    }
}
