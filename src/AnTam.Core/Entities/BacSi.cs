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

    private static List<BacSi> Doc(Store s, string? id = null, string? khoa = null, bool activeOnly = false) =>
        s.Read("""
            SELECT b.MaBacSi,b.HoTen,c.TenChuyenKhoa,COALESCE(b.GioiThieu,''),b.MaChuyenKhoa,b.MaTaiKhoan,b.DangHoatDong
            FROM BACSI b JOIN CHUYENKHOA c ON c.MaChuyenKhoa=b.MaChuyenKhoa
            WHERE (@p0 IS NULL OR b.MaBacSi=@p0) AND (@p1 IS NULL OR b.MaChuyenKhoa=@p1)
            AND (@p2=0 OR (b.DangHoatDong=1 AND c.DangHoatDong=1))
            ORDER BY b.HoTen
            """, r => new BacSi(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3))
            {
                MaChuyenKhoa = r.GetString(4),
                MaTaiKhoan = r.IsDBNull(5) ? null : r.GetInt32(5),
                DangHoatDong = r.GetBoolean(6)
            }, id, khoa, activeOnly);

    internal static MucDanhMuc ToDanhMuc(BacSi item) =>
        new(item.Ma, item.Ten, item.GioiThieu, item.DangHoatDong, item.MaChuyenKhoa);

    internal static List<MucDanhMuc> DocDanhMuc(Store s) => Doc(s).Select(ToDanhMuc).ToList();

    internal static List<BacSi> DocTheoKhoa(Store s, string khoa) => Doc(s, khoa: khoa);

    internal static List<BacSi> layBacSiHoatDong(Store s) => Doc(s, activeOnly: true);

    internal static List<BacSi> timBacSiTheoChuyenKhoa(Store s, string? maChuyenKhoa, string? tuKhoa) =>
        layBacSiHoatDong(s).Where(row => (maChuyenKhoa == null || row.MaChuyenKhoa.Equals(maChuyenKhoa, StringComparison.OrdinalIgnoreCase)) &&
            (row.Ma + " " + row.Ten).Contains(tuKhoa?.Trim() ?? "", StringComparison.CurrentCultureIgnoreCase)).ToList();

    internal static KetQua<ThongTinBacSiCongKhai> layThongTinCongKhai(Store s, string maBacSi)
    {
        var item = Doc(s, id: maBacSi, activeOnly: true).SingleOrDefault();
        return item == null ? KetQua<ThongTinBacSiCongKhai>.TuChoi("Bác sĩ hoặc chuyên khoa không còn hoạt động.") :
            KetQua<ThongTinBacSiCongKhai>.Dat(new(item.Ma, item.Ten, item.MaChuyenKhoa, item.GioiThieu)
                { TenChuyenKhoa = item.Khoa });
    }

    internal static KetQua<bool> layTrangThaiHienTai(Store s, string maBacSi)
    {
        var item = Doc(s, id: maBacSi).SingleOrDefault();
        return item == null ? KetQua<bool>.TuChoi("Không tìm thấy bác sĩ.") : KetQua<bool>.Dat(item.DangHoatDong);
    }

    internal static KetQua<TrangThaiBacSiVaKhoa> kiemTraHoatDongBacSiVaKhoa(Store s, string maBacSi)
    {
        var doctor = Doc(s, id: maBacSi).SingleOrDefault();
        return doctor == null ? KetQua<TrangThaiBacSiVaKhoa>.TuChoi("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.") :
            KetQua<TrangThaiBacSiVaKhoa>.Dat(new(layTrangThaiHienTai(s, maBacSi).LayGiaTri(),
                ChuyenKhoa.kiemTraHoatDong(s, doctor.MaChuyenKhoa).Dat));
    }

    internal static KetQuaKiemTra kiemTraBacSiVaChuyenKhoaHoatDong(Store s, string maBacSi)
    {
        var state = kiemTraHoatDongBacSiVaKhoa(s, maBacSi);
        return state.ThanhCong && state.LayGiaTri() is { BacSiHoatDong: true, ChuyenKhoaHoatDong: true } ?
            new() : new("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.");
    }

    internal static KetQuaKiemTra kiemTraHoSoBacSiVaLienKetTaiKhoan(Store s, string? maBacSi) =>
        kiemTraHoSoBacSiTuongUng(s, maBacSi, 0);

    internal static KetQuaKiemTra kiemTraHoSoBacSiTuongUng(Store s, string? maBacSi, int maTaiKhoan) =>
        maBacSi != null && s.Count("SELECT COUNT(*) FROM BACSI WHERE MaBacSi=@p0 AND (MaTaiKhoan IS NULL OR MaTaiKhoan=@p1)",
            maBacSi, maTaiKhoan) == 1 ? new() : new("Chọn hồ sơ bác sĩ có thể liên kết.");

    internal static KetQuaKiemTra kiemTraMaBacSiDuyNhat(Store s, string maBacSi) =>
        Doc(s, id: maBacSi).Count == 0 ? new() : new("Mã đã tồn tại hoặc dữ liệu đã thay đổi. Hãy tải lại.");

    internal static KetQua<ThongTinBacSi> layThongTinHoSoHienTai(Store s, string maBacSi, int nguoiThucHien) =>
        KetQua<ThongTinBacSi>.ThucHien(() =>
        {
            TaiKhoan.xacDinhPhamViTheoVaiTro(s, nguoiThucHien, "QUANTRI").LayGiaTri();
            var doctor = Doc(s, id: maBacSi).SingleOrDefault() ?? throw new NghiepVuException("Không tìm thấy bác sĩ.");
            return new(doctor.Ma, new(doctor.Ten, doctor.MaChuyenKhoa, doctor.GioiThieu, doctor.DangHoatDong), doctor.MaTaiKhoan);
        });

    internal static KetQuaKiemTra kiemTraThongTinVaChuyenKhoa(Store s, DuLieuBacSi thongTin)
    {
        if (thongTin.HoTen.Trim().Length is 0 or > 120) return new("Kiểm tra mã và tên danh mục.");
        return thongTin.DangHoatDong ? ChuyenKhoa.kiemTraChuyenKhoaHoatDong(s, thongTin.MaChuyenKhoa) : new();
    }

    internal static KetQua<LichLamViec> xacDinhQuyTacVaCaTheoNgayLienQuan(Store s, string maBacSi, DateTime thoiDiem) =>
        KetQua<LichLamViec>.ThucHien(() =>
        {
            var data = LichLamViec.layQuyTacVaCaTheoNgay(s, maBacSi,
                DateOnly.FromDateTime(GioKham.DiaPhuong(thoiDiem)), DateOnly.MaxValue).LayGiaTri();
            return new(maBacSi, data.QuyTac, data.Ca, []);
        });

    internal static KetQua<BacSi> taoHoSoBacSi(Store s, string maBacSi, DuLieuBacSi thongTin, int nguoiThucHien) =>
        KetQua<BacSi>.ThucHien(() =>
        {
            TaiKhoan.xacDinhPhamViTheoVaiTro(s, nguoiThucHien, "QUANTRI").LayGiaTri();
            kiemTraMaBacSiDuyNhat(s, maBacSi).XacNhan();
            kiemTraThongTinVaChuyenKhoa(s, thongTin with { DangHoatDong = true }).XacNhan();
            s.Exec("INSERT BACSI VALUES(@p0,@p1,NULL,@p2,@p3,@p4)", maBacSi, thongTin.MaChuyenKhoa, thongTin.HoTen,
                thongTin.GioiThieu, thongTin.DangHoatDong);
            return DocVaGhi(s, maBacSi, nguoiThucHien, "THEM");
        });

    internal static KetQua<BacSi> capNhatVaNgungSinhCaNeuNgungHoatDong(Store s, ThongTinBacSi daXem,
        DuLieuBacSi deXuat, int nguoiThucHien) => KetQua<BacSi>.ThucHien(() =>
    {
        var id = daXem.MaBacSi;
        if (layThongTinHoSoHienTai(s, id, nguoiThucHien).LayGiaTri() != daXem)
            throw new NghiepVuException("Mã đã tồn tại hoặc dữ liệu đã thay đổi. Hãy tải lại.");
        bool chuyenKhoaMoi = daXem.DuLieu.MaChuyenKhoa != deXuat.MaChuyenKhoa;
        kiemTraThongTinVaChuyenKhoa(s, deXuat with { DangHoatDong = deXuat.DangHoatDong || chuyenKhoaMoi }).XacNhan();
        s.Exec("UPDATE BACSI SET MaChuyenKhoa=@p1,HoTen=@p2,GioiThieu=@p3,DangHoatDong=@p4 WHERE MaBacSi=@p0",
            id, deXuat.MaChuyenKhoa, deXuat.HoTen, deXuat.GioiThieu, deXuat.DangHoatDong);
        if ((daXem.DuLieu.DangHoatDong || chuyenKhoaMoi) && !deXuat.DangHoatDong) QuyTacLich.NgungTheoBacSi(s, id);
        return DocVaGhi(s, id, nguoiThucHien, "CAPNHAT");
    });

    private static BacSi DocVaGhi(Store s, string id, int actor, string operation)
    {
        var item = Doc(s, id: id).Single();
        NhatKy.Ghi(s, actor, operation, Guid.NewGuid(), System.Text.Json.JsonSerializer.Serialize(ToDanhMuc(item)), "BACSI", id, 1, null);
        return item with { LichSuCapNhat = NhatKy.LichSu(s, "BACSI", id) };
    }
}
