namespace AnTam;

public sealed record PhamViTruyCap(int MaTaiKhoan, string VaiTro, int? MaBenhNhan, string? MaBacSi);

public sealed class PhienDangNhap
{
    public TaiKhoan TaiKhoan { get; }
    public Guid MaPhien { get; } = Guid.NewGuid();
    public int MaTaiKhoan => TaiKhoan.Ma;
    public string VaiTro => TaiKhoan.VaiTro;
    public PhamViTruyCap PhamVi { get; }
    public DateTime BatDau { get; }
    public DateTime HetHan { get; }
    private bool ended;

    private PhienDangNhap(TaiKhoan user, PhamViTruyCap scope, DateTime now)
    {
        TaiKhoan = user;
        PhamVi = scope;
        BatDau = now;
        HetHan = now.AddHours(8);
    }
    internal static KetQua<PhienDangNhap> thietLapPhien(Store s, TaiKhoan taiKhoan) =>
        KetQua<PhienDangNhap>.ThucHien(() =>
        {
            var scope = TaiKhoan.xacDinhPhamViTheoVaiTro(s, taiKhoan.Ma, "DANGNHAP").LayGiaTri();
            if (scope.VaiTro != taiKhoan.VaiTro)
                throw new NghiepVuException("Quyền của tài khoản vừa thay đổi. Đăng nhập lại.");
            return new(taiKhoan, scope, s.UtcNow());
        });
    public void DangXuat() => ended = true;
    internal void KiemTra(Store s, params string[] roles)
    {
        if (ended || s.UtcNow() >= HetHan)
            throw new NghiepVuException("Phiên hết hạn hoặc tài khoản không có quyền thao tác.");
        TaiKhoan.KiemTraQuyenHienHanh(s, TaiKhoan, roles);
    }
}
