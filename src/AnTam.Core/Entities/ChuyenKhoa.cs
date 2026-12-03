namespace AnTam;

public sealed record ChuyenKhoa(string Ma, string Ten)
{
    public string MaChuyenKhoa => Ma;
    public string TenChuyenKhoa => Ten;
    public string? MoTa { get; init; }
    public bool DangHoatDong { get; init; }
    public IReadOnlyList<DauVetCapNhat> LichSuCapNhat { get; init; } = [];

    public override string ToString() => Ten;

    private static List<ChuyenKhoa> Doc(Store s, string? id = null, bool activeOnly = false) => s.Read("""
        SELECT MaChuyenKhoa,TenChuyenKhoa,MoTa,DangHoatDong
        FROM CHUYENKHOA WHERE (@p0 IS NULL OR MaChuyenKhoa=@p0) AND (@p1=0 OR DangHoatDong=1)
        ORDER BY TenChuyenKhoa
        """, row => new ChuyenKhoa(row.GetString(0), row.GetString(1))
        {
            MoTa = row.IsDBNull(2) ? null : row.GetString(2),
            DangHoatDong = row.GetBoolean(3)
        }, id, activeOnly);

    internal static List<MucDanhMuc> DocDanhMuc(Store s) => Doc(s).Select(ToDanhMuc).ToList();

    internal static MucDanhMuc ToDanhMuc(ChuyenKhoa item) =>
        new(item.Ma, item.Ten, item.MoTa ?? "", item.DangHoatDong, null);

    internal static List<ChuyenKhoa> layChuyenKhoaHoatDong(Store s) => Doc(s, activeOnly: true);

    internal static List<ChuyenKhoa> timChuyenKhoaHoatDong(Store s, string term) =>
        layChuyenKhoaHoatDong(s).Where(row => (row.Ma + " " + row.Ten)
            .Contains(term.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToList();

    internal static ChuyenKhoa? layThongTinChuyenKhoa(Store s, string id) => Doc(s, id).SingleOrDefault();

    internal static bool kiemTraTrangThaiHienTai(Store s, string id) => layThongTinChuyenKhoa(s, id)?.DangHoatDong == true;

    internal static bool kiemTraHoatDong(Store s, string id) => kiemTraTrangThaiHienTai(s, id);

    internal static void kiemTraChuyenKhoaHoatDong(Store s, string? id)
    {
        if (id == null || !kiemTraHoatDong(s, id))
            throw new NghiepVuException("Chọn chuyên khoa đang hoạt động.");
    }

    internal static void kiemTraMaChuyenKhoaDuyNhat(Store s, string id)
    {
        if (layThongTinChuyenKhoa(s, id) != null)
            throw new NghiepVuException("Mã đã tồn tại hoặc dữ liệu đã thay đổi. Hãy tải lại.");
    }

    internal static ChuyenKhoa? layThongTinHienTai(Store s, string id)
    {
        var item = layThongTinChuyenKhoa(s, id);
        return item == null ? null : item with { LichSuCapNhat = NhatKy.LichSu(s, "CHUYENKHOA", item.Ma) };
    }

    internal static List<BacSi> xacDinhBacSiLienQuan(Store s, string id) => BacSi.DocTheoKhoa(s, id);

    internal static List<LichLamViec> xacDinhQuyTacVaCaTheoNgayTheoKhoa(Store s, string id, DateTime now) =>
        xacDinhBacSiLienQuan(s, id).Select(doctor => BacSi.xacDinhQuyTacVaCaTheoNgayLienQuan(s, doctor.Ma, now)).ToList();

    internal static void taoChuyenKhoa(Store s, MucDanhMuc after, int actor)
    {
        kiemTraMaChuyenKhoaDuyNhat(s, after.Ma);
        s.Exec("INSERT CHUYENKHOA VALUES(@p0,@p1,@p2,@p3)", after.Ma, after.Ten, after.MoTa, after.HoatDong);
        NhatKy.Ghi(s, actor, "THEM", Guid.NewGuid(), System.Text.Json.JsonSerializer.Serialize(after), "CHUYENKHOA", after.Ma, 1, null);
    }

    internal static void capNhatVaNgungSinhCaNeuNgungHoatDong(Store s, MucDanhMuc before, MucDanhMuc after, int actor)
    {
        s.Exec("UPDATE CHUYENKHOA SET TenChuyenKhoa=@p1,MoTa=@p2,DangHoatDong=@p3 WHERE MaChuyenKhoa=@p0",
            after.Ma, after.Ten, after.MoTa, after.HoatDong);
        if (before.HoatDong && !after.HoatDong)
            foreach (var doctor in xacDinhBacSiLienQuan(s, after.Ma))
                QuyTacLich.ngungApDung(s, doctor.Ma);
        NhatKy.Ghi(s, actor, "CAPNHAT", Guid.NewGuid(), System.Text.Json.JsonSerializer.Serialize(after), "CHUYENKHOA", after.Ma, 1, null);
    }
}
