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
        if (!personal) return TaiKhoan.DocDanhBa(s, null);
        var item = TaiKhoan.DocDanhBa(s, session.MaTaiKhoan).Single();
        var info = TaiKhoan.layHoSoCaNhan(s, session.MaTaiKhoan).LayGiaTri();
        return [item with { Ten = info.TenHienThi, Email = info.Email ?? "", DienThoai = info.SoDienThoai ?? "" }];
    });

    public void DoiMatKhau(PhienDangNhap session, string old, string value) => db.Run(s =>
    {
        session.KiemTra(s, "QTV", "BN", "BS", "NV");
        TaiKhoan.doiThongTinXacThucAnToan(s, session.MaTaiKhoan, old, value).XacNhan();
        return true;
    }, true);

    public int LuuTaiKhoan(PhienDangNhap session, ThongTinTaiKhoan? before, ThongTinTaiKhoan after, string? password, bool personal = false) => db.Run(s =>
    {
        session.KiemTra(s, personal ? ["QTV", "BN", "BS", "NV"] : ["QTV"]);
        int actor = session.MaTaiKhoan;
        var info = new ThongTinCaNhan(after.Ten, after.Email, after.DienThoai);
        if (personal)
        {
            if (before == null || before.Ma != actor || after != before with
                { Ten = after.Ten, Email = after.Email, DienThoai = after.DienThoai })
                throw new NghiepVuException("Thông tin nằm ngoài phạm vi hồ sơ.");
            if (TaiKhoan.DocDanhBa(s, actor).Single() != before)
                throw new NghiepVuException("Tài khoản vừa thay đổi. Hãy tải lại trước khi lưu.");
            TaiKhoan.capNhatThongTinCaNhan(s, actor, info).LayGiaTri();
            return actor;
        }
        if (before == null)
            return TaiKhoan.capTaiKhoanVaGanVaiTro(s, new(new(after.Login, password ?? "", info), after.VaiTro, after.BacSi),
                actor).LayGiaTri().MaTaiKhoan;
        if (after.Ma != before.Ma)
            throw new NghiepVuException("Tài khoản vừa thay đổi. Hãy tải lại trước khi lưu.");
        var snapshot = ThongTinQuanLyTaiKhoan.Tu(before);
        var update = new DuLieuCapNhatTaiKhoan(after.Login, info, after.HoatDong);
        if (before.VaiTro == after.VaiTro && before.BacSi == after.BacSi)
            return TaiKhoan.capNhatNeuDuLieuVanHienHanh(s, before.Ma, snapshot, update, actor).LayGiaTri().MaTaiKhoan;
        if (after.Login != before.Login || info != snapshot.ThongTinCaNhan || after.HoatDong != before.HoatDong)
            snapshot = TaiKhoan.capNhatNeuDuLieuVanHienHanh(s, before.Ma, snapshot, update, actor).LayGiaTri();
        return TaiKhoan.ganVaiTroVaGhiLichSu(s, snapshot, after.VaiTro, after.BacSi, actor).LayGiaTri().MaTaiKhoan;
    }, true);

    public List<MucDanhMuc> DanhMuc(PhienDangNhap session, bool doctors) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        return doctors ? BacSi.DocDanhMuc(s) : ChuyenKhoa.DocDanhMuc(s);
    });

    public string LuuDanhMuc(PhienDangNhap session, bool doctors, MucDanhMuc? before, MucDanhMuc after, bool apply) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        int actor = session.MaTaiKhoan;
        if (after.Ma.Trim().Length is 0 or > 20 || after.Ten.Trim().Length is 0 or > 120)
            throw new NghiepVuException("Kiểm tra mã và tên danh mục.");
        var doctorRecord = doctors ? BacSi.layThongTinHoSoHienTai(s, after.Ma, actor) : null;
        var specialtyRecord = doctors ? null : ChuyenKhoa.layThongTinHienTai(s, after.Ma, actor);
        var currentDoctor = doctorRecord is { ThanhCong: true } ? doctorRecord.LayGiaTri() : null;
        var currentSpecialty = specialtyRecord is { ThanhCong: true } ? specialtyRecord.LayGiaTri() : null;
        var current = currentDoctor?.SangDanhMuc() ?? currentSpecialty?.SangDanhMuc();
        if (current != before || (before != null && before.Ma != after.Ma))
            throw new NghiepVuException("Mã đã tồn tại hoặc dữ liệu đã thay đổi. Hãy tải lại.");
        var doctorInfo = new DuLieuBacSi(after.Ten, after.Khoa, after.MoTa, after.HoatDong);
        if (doctors) BacSi.kiemTraThongTinVaChuyenKhoa(s,
            doctorInfo with { DangHoatDong = after.HoatDong || before == null || before.Khoa != after.Khoa }).XacNhan();

        int shifts = 0;
        if (before != null && ((before.HoatDong && !after.HoatDong) || before.Khoa != after.Khoa))
        {
            var now = s.UtcNow();
            var calendars = doctors ? [BacSi.xacDinhQuyTacVaCaTheoNgayLienQuan(s, after.Ma, now).LayGiaTri()]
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
                if (currentDoctor == null) BacSi.taoHoSoBacSi(s, after.Ma, doctorInfo, actor).LayGiaTri();
                else BacSi.capNhatVaNgungSinhCaNeuNgungHoatDong(s, currentDoctor, doctorInfo, actor).LayGiaTri();
            }
            else
            {
                var specialty = new DuLieuChuyenKhoa(after.Ten, after.MoTa, after.HoatDong);
                if (currentSpecialty == null) ChuyenKhoa.taoChuyenKhoa(s, after.Ma, specialty, actor).LayGiaTri();
                else ChuyenKhoa.capNhatVaNgungSinhCaNeuNgungHoatDong(s, currentSpecialty, specialty, actor).LayGiaTri();
            }
        }
        return $"{after.Ma} · {after.Ten}\n{(after.HoatDong ? "Hoạt động" : "Ngừng hoạt động")}\nCa làm việc liên quan: {shifts}";
    }, apply);
}
