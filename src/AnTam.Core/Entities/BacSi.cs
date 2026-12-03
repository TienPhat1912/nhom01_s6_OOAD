namespace AnTam;

public sealed record BacSi(string Ma, string Ten, string Khoa, string GioiThieu)
{
    public string MaBacSi => Ma;
    public string HoTen => Ten;
    public string MaChuyenKhoa { get; init; } = "";
    public int? MaTaiKhoan { get; init; }
    public bool DangHoatDong { get; init; }
    public IReadOnlyList<DauVetCapNhat> LichSuCapNhat { get; init; } = [];

    public override string ToString() => Ten;

    private static List<BacSi> Doc(Store s, string? id = null, string? khoa = null, int? owner = null, bool activeOnly = false) =>
        s.Read("""
            SELECT b.MaBacSi,b.HoTen,c.TenChuyenKhoa,COALESCE(b.GioiThieu,''),b.MaChuyenKhoa,b.MaTaiKhoan,b.DangHoatDong
            FROM BACSI b JOIN CHUYENKHOA c ON c.MaChuyenKhoa=b.MaChuyenKhoa
            WHERE (@p0 IS NULL OR b.MaBacSi=@p0) AND (@p1 IS NULL OR b.MaChuyenKhoa=@p1)
            AND (@p2 IS NULL OR b.MaTaiKhoan=@p2) AND (@p3=0 OR (b.DangHoatDong=1 AND c.DangHoatDong=1))
            ORDER BY b.HoTen
            """, r => new BacSi(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3))
            {
                MaChuyenKhoa = r.GetString(4),
                MaTaiKhoan = r.IsDBNull(5) ? null : r.GetInt32(5),
                DangHoatDong = r.GetBoolean(6)
            }, id, khoa, owner, activeOnly);

    internal static MucDanhMuc ToDanhMuc(BacSi item) =>
        new(item.Ma, item.Ten, item.GioiThieu, item.DangHoatDong, item.MaChuyenKhoa);

    internal static List<MucDanhMuc> DocDanhMuc(Store s) => Doc(s).Select(ToDanhMuc).ToList();

    internal static List<BacSi> DocTheoKhoa(Store s, string khoa) => Doc(s, khoa: khoa);

    internal static List<BacSi> layBacSiHoatDong(Store s, string? khoa, int? owner) =>
        Doc(s, khoa: khoa, owner: owner, activeOnly: true);

    internal static List<BacSi> timBacSiTheoChuyenKhoa(Store s, string? khoa, string? term, int? owner) =>
        layBacSiHoatDong(s, khoa, owner).Where(row => (row.Ma + " " + row.Ten)
            .Contains(term?.Trim() ?? "", StringComparison.CurrentCultureIgnoreCase)).ToList();

    internal static BacSi? layThongTinCongKhai(Store s, string id, int? owner) =>
        Doc(s, id: id, owner: owner, activeOnly: true).SingleOrDefault();

    internal static bool layTrangThaiHienTai(Store s, string id) => Doc(s, id: id).SingleOrDefault()?.DangHoatDong == true;

    internal static (bool BacSi, bool ChuyenKhoa) kiemTraHoatDongBacSiVaKhoa(Store s, string id)
    {
        var doctor = Doc(s, id: id).SingleOrDefault();
        return doctor == null ? (false, false)
            : (layTrangThaiHienTai(s, id), ChuyenKhoa.kiemTraHoatDong(s, doctor.MaChuyenKhoa));
    }

    internal static void kiemTraBacSiVaChuyenKhoaHoatDong(Store s, string doctor)
    {
        var state = kiemTraHoatDongBacSiVaKhoa(s, doctor);
        if (!state.BacSi || !state.ChuyenKhoa) throw new NghiepVuException("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.");
    }

    internal static void kiemTraHoSoBacSiVaLienKetTaiKhoan(Store s, string? id) =>
        kiemTraHoSoBacSiTuongUng(s, id, 0);

    internal static void kiemTraHoSoBacSiTuongUng(Store s, string? id, int account)
    {
        if (id == null || s.Count("SELECT COUNT(*) FROM BACSI WHERE MaBacSi=@p0 AND (MaTaiKhoan IS NULL OR MaTaiKhoan=@p1)", id, account) != 1)
            throw new NghiepVuException("Chọn hồ sơ bác sĩ có thể liên kết.");
    }

    internal static void kiemTraMaBacSiDuyNhat(Store s, string id)
    {
        if (Doc(s, id: id).Count != 0)
            throw new NghiepVuException("Mã đã tồn tại hoặc dữ liệu đã thay đổi. Hãy tải lại.");
    }

    internal static BacSi? layThongTinHoSoHienTai(Store s, string id)
    {
        var doctor = Doc(s, id: id).SingleOrDefault();
        return doctor == null ? null : doctor with { LichSuCapNhat = NhatKy.LichSu(s, "BACSI", doctor.Ma) };
    }

    internal static void kiemTraThongTinVaChuyenKhoa(Store s, MucDanhMuc? before, MucDanhMuc after)
    {
        if (after.Ma.Trim().Length is 0 or > 20 || after.Ten.Trim().Length is 0 or > 120)
            throw new NghiepVuException("Kiểm tra mã và tên danh mục.");
        if (before == null || after.Khoa != before.Khoa || after.HoatDong)
            ChuyenKhoa.kiemTraChuyenKhoaHoatDong(s, after.Khoa);
    }

    internal static LichLamViec xacDinhQuyTacVaCaTheoNgayLienQuan(Store s, string id, DateTime now) =>
        LichLamViec.layQuyTacVaCaTheoNgay(s, id, DateOnly.FromDateTime(GioKham.DiaPhuong(now)), DateOnly.MaxValue);

    internal static void taoHoSoBacSi(Store s, MucDanhMuc after, int actor)
    {
        kiemTraMaBacSiDuyNhat(s, after.Ma);
        kiemTraThongTinVaChuyenKhoa(s, null, after);
        s.Exec("INSERT BACSI VALUES(@p0,@p1,NULL,@p2,@p3,@p4)", after.Ma, after.Khoa, after.Ten, after.MoTa, after.HoatDong);
        NhatKy.Ghi(s, actor, "THEM", Guid.NewGuid(), System.Text.Json.JsonSerializer.Serialize(after), "BACSI", after.Ma, 1, null);
    }

    internal static void capNhatVaNgungSinhCaNeuNgungHoatDong(Store s, MucDanhMuc before, MucDanhMuc after, int actor)
    {
        kiemTraThongTinVaChuyenKhoa(s, before, after);
        s.Exec("UPDATE BACSI SET MaChuyenKhoa=@p1,HoTen=@p2,GioiThieu=@p3,DangHoatDong=@p4 WHERE MaBacSi=@p0",
            after.Ma, after.Khoa, after.Ten, after.MoTa, after.HoatDong);
        if ((before.HoatDong || before.Khoa != after.Khoa) && !after.HoatDong) QuyTacLich.ngungApDung(s, after.Ma);
        NhatKy.Ghi(s, actor, "CAPNHAT", Guid.NewGuid(), System.Text.Json.JsonSerializer.Serialize(after), "BACSI", after.Ma, 1, null);
    }
}
