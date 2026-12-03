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

    internal static KetQua<ThongTinChuyenKhoa> layThongTinChuyenKhoa(Store s, string maChuyenKhoa)
    {
        var item = Doc(s, maChuyenKhoa).SingleOrDefault();
        return item == null ? KetQua<ThongTinChuyenKhoa>.TuChoi("Không tìm thấy chuyên khoa.") :
            KetQua<ThongTinChuyenKhoa>.Dat(new(item.Ma, new(item.Ten, item.MoTa ?? "", item.DangHoatDong)));
    }

    internal static KetQuaKiemTra kiemTraTrangThaiHienTai(Store s, string maChuyenKhoa)
    {
        var result = layThongTinChuyenKhoa(s, maChuyenKhoa);
        return result.ThanhCong && result.LayGiaTri().DuLieu.DangHoatDong ?
            new() : new(result.LyDo ?? "Chuyên khoa đã ngừng hoạt động.");
    }

    internal static KetQuaKiemTra kiemTraHoatDong(Store s, string maChuyenKhoa) => kiemTraTrangThaiHienTai(s, maChuyenKhoa);

    internal static KetQuaKiemTra kiemTraChuyenKhoaHoatDong(Store s, string? maChuyenKhoa) =>
        maChuyenKhoa != null && kiemTraHoatDong(s, maChuyenKhoa).Dat ? new() : new("Chọn chuyên khoa đang hoạt động.");

    internal static KetQuaKiemTra kiemTraMaChuyenKhoaDuyNhat(Store s, string maChuyenKhoa) =>
        layThongTinChuyenKhoa(s, maChuyenKhoa).ThanhCong ?
            new("Mã đã tồn tại hoặc dữ liệu đã thay đổi. Hãy tải lại.") : new();

    internal static KetQua<ThongTinChuyenKhoa> layThongTinHienTai(Store s, string maChuyenKhoa, int nguoiThucHien) =>
        KetQua<ThongTinChuyenKhoa>.ThucHien(() =>
        {
            TaiKhoan.xacDinhPhamViTheoVaiTro(s, nguoiThucHien, "QUANTRI").LayGiaTri();
            return layThongTinChuyenKhoa(s, maChuyenKhoa).LayGiaTri();
        });

    internal static List<BacSi> xacDinhBacSiLienQuan(Store s, string id) => BacSi.DocTheoKhoa(s, id);

    internal static List<LichLamViec> xacDinhQuyTacVaCaTheoNgayTheoKhoa(Store s, string id, DateTime now) =>
        xacDinhBacSiLienQuan(s, id).Select(doctor => BacSi.xacDinhQuyTacVaCaTheoNgayLienQuan(s, doctor.Ma, now).LayGiaTri()).ToList();

    internal static KetQua<ChuyenKhoa> taoChuyenKhoa(Store s, string maChuyenKhoa, DuLieuChuyenKhoa thongTin, int nguoiThucHien) =>
        KetQua<ChuyenKhoa>.ThucHien(() =>
        {
            TaiKhoan.xacDinhPhamViTheoVaiTro(s, nguoiThucHien, "QUANTRI").LayGiaTri();
            kiemTraMaChuyenKhoaDuyNhat(s, maChuyenKhoa).XacNhan();
            s.Exec("INSERT CHUYENKHOA VALUES(@p0,@p1,@p2,@p3)", maChuyenKhoa, thongTin.TenChuyenKhoa, thongTin.MoTa, thongTin.DangHoatDong);
            return DocVaGhi(s, maChuyenKhoa, nguoiThucHien, "THEM");
        });

    internal static KetQua<ChuyenKhoa> capNhatVaNgungSinhCaNeuNgungHoatDong(Store s, ThongTinChuyenKhoa daXem,
        DuLieuChuyenKhoa deXuat, int nguoiThucHien) => KetQua<ChuyenKhoa>.ThucHien(() =>
    {
        var id = daXem.MaChuyenKhoa;
        if (layThongTinHienTai(s, id, nguoiThucHien).LayGiaTri() != daXem)
            throw new NghiepVuException("Mã đã tồn tại hoặc dữ liệu đã thay đổi. Hãy tải lại.");
        s.Exec("UPDATE CHUYENKHOA SET TenChuyenKhoa=@p1,MoTa=@p2,DangHoatDong=@p3 WHERE MaChuyenKhoa=@p0",
            id, deXuat.TenChuyenKhoa, deXuat.MoTa, deXuat.DangHoatDong);
        if (daXem.DuLieu.DangHoatDong && !deXuat.DangHoatDong)
            foreach (var doctor in xacDinhBacSiLienQuan(s, id))
                QuyTacLich.NgungTheoBacSi(s, doctor.Ma);
        return DocVaGhi(s, id, nguoiThucHien, "CAPNHAT");
    });

    private static ChuyenKhoa DocVaGhi(Store s, string id, int actor, string operation)
    {
        var item = Doc(s, id).Single();
        NhatKy.Ghi(s, actor, operation, Guid.NewGuid(), System.Text.Json.JsonSerializer.Serialize(ToDanhMuc(item)), "CHUYENKHOA", id, 1, null);
        return item with { LichSuCapNhat = NhatKy.LichSu(s, "CHUYENKHOA", id) };
    }
}
