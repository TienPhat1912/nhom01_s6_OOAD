namespace AnTam;

public sealed record ThongTinTaiKhoan(int Ma, string Login, string Ten, string Email, string DienThoai, string VaiTro, bool HoatDong, string? BacSi)
{
    public override string ToString() => $"{Login} · {Ten} · {VaiTro} · {(HoatDong ? "Hoạt động" : "Ngừng hoạt động")}";
}
public sealed record MucDanhMuc(string Ma, string Ten, string MoTa, bool HoatDong, string? Khoa)
{
    public override string ToString() => $"{Ma} · {Ten} · {(HoatDong ? "Hoạt động" : "Ngừng hoạt động")}";
}

public sealed partial class PhongKham
{
    public List<ThongTinTaiKhoan> DanhBa(PhienDangNhap session, bool personal = false) => db.Run(s =>
    {
        session.KiemTra(s, personal ? ["QTV", "BN", "BS", "NV"] : ["QTV"]);
        return personal ? [TaiKhoan.layHoSoCaNhan(s, session.MaTaiKhoan)] : TaiKhoan.DocDanhBa(s, null);
    });

    public void DoiMatKhau(PhienDangNhap session, string old, string value) => db.Run(s =>
    {
        session.KiemTra(s, "QTV", "BN", "BS", "NV");
        return TaiKhoan.doiThongTinXacThucAnToan(s, session.MaTaiKhoan, old, value);
    }, true);

    public int LuuTaiKhoan(PhienDangNhap session, ThongTinTaiKhoan? before, ThongTinTaiKhoan after, string? password, bool personal = false) => db.Run(s =>
    {
        session.KiemTra(s, personal ? ["QTV", "BN", "BS", "NV"] : ["QTV"]);
        int actor = session.MaTaiKhoan;
        if (personal) return TaiKhoan.capNhatThongTinCaNhan(s, actor, before, after);
        if (before == null) return TaiKhoan.capTaiKhoanVaGanVaiTro(s, actor, after, password ?? "");
        if (before.VaiTro != after.VaiTro || before.BacSi != after.BacSi)
            return TaiKhoan.ganVaiTroVaGhiLichSu(s, actor, before, after);
        return TaiKhoan.capNhatNeuDuLieuVanHienHanh(s, actor, before, after);
    }, true);

    public List<MucDanhMuc> DanhMuc(PhienDangNhap session, bool doctors) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        return doctors ? BacSi.DocDanhMuc(s) : ChuyenKhoa.DocDanhMuc(s);
    });

    public string LuuDanhMuc(PhienDangNhap session, bool doctors, MucDanhMuc? before, MucDanhMuc after, bool apply) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        if (after.Ma.Trim().Length is 0 or > 20 || after.Ten.Trim().Length is 0 or > 120)
            throw new NghiepVuException("Kiểm tra mã và tên danh mục.");
        var current = doctors
            ? BacSi.layThongTinHoSoHienTai(s, after.Ma) is { } doctor ? BacSi.ToDanhMuc(doctor) : null
            : ChuyenKhoa.layThongTinHienTai(s, after.Ma) is { } khoa ? ChuyenKhoa.ToDanhMuc(khoa) : null;
        if (current != before || (before != null && before.Ma != after.Ma))
            throw new NghiepVuException("Mã đã tồn tại hoặc dữ liệu đã thay đổi. Hãy tải lại.");
        if (doctors) BacSi.kiemTraThongTinVaChuyenKhoa(s, before, after);

        int shifts = 0;
        if (before != null && ((before.HoatDong && !after.HoatDong) || before.Khoa != after.Khoa))
        {
            var now = s.UtcNow();
            var calendars = doctors ? [BacSi.xacDinhQuyTacVaCaTheoNgayLienQuan(s, after.Ma, now)]
                : ChuyenKhoa.xacDinhQuyTacVaCaTheoNgayTheoKhoa(s, after.Ma, now);
            shifts = calendars.SelectMany(calendar => calendar.CaTheoNgay).Count(shift => shift.KetThuc > now);
            var affected = doctors ? LichHen.xacDinhLichBiAnhHuongBoiBacSi(s, after.Ma, now)
                : LichHen.xacDinhLichBiAnhHuongBoiChuyenKhoa(s, after.Ma, now);
            var blocking = affected.Where(row => row.ChiemCho).Select(row => row.MaLichHen).Distinct().ToArray();
            if (blocking.Length > 0)
                throw new NghiepVuException("Lịch bị ảnh hưởng: " + string.Join(", ", blocking.Select(id => "LH" + id)));
        }

        if (apply)
        {
            if (doctors)
            {
                if (before == null) BacSi.taoHoSoBacSi(s, after, session.MaTaiKhoan);
                else BacSi.capNhatVaNgungSinhCaNeuNgungHoatDong(s, before, after, session.MaTaiKhoan);
            }
            else
            {
                if (before == null) ChuyenKhoa.taoChuyenKhoa(s, after, session.MaTaiKhoan);
                else ChuyenKhoa.capNhatVaNgungSinhCaNeuNgungHoatDong(s, before, after, session.MaTaiKhoan);
            }
        }
        return $"{after.Ma} · {after.Ten}\n{(after.HoatDong ? "Hoạt động" : "Ngừng hoạt động")}\nCa làm việc liên quan: {shifts}";
    }, apply);
}
