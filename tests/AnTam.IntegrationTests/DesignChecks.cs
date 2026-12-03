using System.Reflection;
using AnTam;

internal static class DesignChecks
{
    internal static void Run(Action<bool, string> require)
    {
        // Entity declarations in sections 5.3 and 5.4 of the approved class design.
        (Type Entity, string Properties, string Methods)[] design =
        [
            (typeof(TaiKhoan),
                "MaTaiKhoan,TenDangNhap,MatKhauBam,MuoiBam,TenHienThi,Email,SoDienThoai,VaiTro,DangHoatDong,LichSuQuanTri",
                "kiemTraTonTai,taoTaiKhoan,xacThucVaKiemTraTrangThai,layHoSoCaNhan,capNhatThongTinCaNhan,kiemTraMatKhauHienTai,doiThongTinXacThucAnToan,xacDinhPhamViTheoVaiTro,kiemTraDangNhapDuyNhat,capTaiKhoanVaGanVaiTro,layThongTinQuanLyTaiKhoan,kiemTraTrungPhamViVaQuanTriCuoiCung,capNhatNeuDuLieuVanHienHanh,layTaiKhoanVaVaiTro,kiemTraQuanTriCuoiCungVaVaiTro,ganVaiTroVaGhiLichSu"),
            (typeof(BenhNhan),
                "MaBenhNhan,MaTaiKhoan,HoTen,NgaySinh",
                "taoHoSoBenhNhan"),
            (typeof(PhienDangNhap),
                "MaPhien,MaTaiKhoan,VaiTro,PhamVi,BatDau,HetHan",
                "thietLapPhien"),
            (typeof(ChuyenKhoa),
                "MaChuyenKhoa,TenChuyenKhoa,MoTa,DangHoatDong,LichSuCapNhat",
                "layChuyenKhoaHoatDong,timChuyenKhoaHoatDong,kiemTraTrangThaiHienTai,kiemTraHoatDong,layThongTinChuyenKhoa,kiemTraChuyenKhoaHoatDong,kiemTraMaChuyenKhoaDuyNhat,taoChuyenKhoa,layThongTinHienTai,xacDinhQuyTacVaCaTheoNgayTheoKhoa,xacDinhBacSiLienQuan,capNhatVaNgungSinhCaNeuNgungHoatDong"),
            (typeof(BacSi),
                "MaBacSi,HoTen,MaChuyenKhoa,MaTaiKhoan,GioiThieu,DangHoatDong,LichSuCapNhat",
                "layBacSiHoatDong,timBacSiTheoChuyenKhoa,layTrangThaiHienTai,layThongTinCongKhai,kiemTraBacSiVaChuyenKhoaHoatDong,kiemTraHoatDongBacSiVaKhoa,kiemTraHoSoBacSiVaLienKetTaiKhoan,kiemTraHoSoBacSiTuongUng,kiemTraMaBacSiDuyNhat,taoHoSoBacSi,layThongTinHoSoHienTai,kiemTraThongTinVaChuyenKhoa,xacDinhQuyTacVaCaTheoNgayLienQuan,capNhatVaNgungSinhCaNeuNgungHoatDong"),
            (typeof(LichLamViec),
                "MaBacSi,QuyTacLich,CaTheoNgay,LichSuApDung",
                "layCaVaTrangThaiTheoNgay,layQuyTacVaCaTheoNgay,timKetQuaYeuCau,lapPhuongAnTheoQuyUoc,kiemTraToanBoPhuongAn,taoToanBoNeuConHopLe,lapPhuongAnDinhKy,lapPhuongAnMotNgay,lapPhuongAnGiaHan,lapPhuongAnMoLai,kiemTraPhamViTrangThaiVaChongLan,apDungToanBoNeuConHopLe,layCaKhungGioVaTrangThai,kiemTraPhamViThoiDiemVaTrangThai,dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng,kiemTraCaTheoNgayVaTrangThaiKhungGio"),
            (typeof(LichHen),
                "MaLichHen,MaBenhNhan,MaKhungGio,TrangThai,LichSuThayDoi,LichSuNhac,NhacLichHienTai",
                "layLichHenConHieuLuc,layLichHenLienQuan,xacDinhLichBiAnhHuong,layLichDangChiemTrongPhamVi,timKetQuaYeuCauDat,datLichVaChiemChoNeuConHopLe,kiemTraLichDangChiemKhungGio,kiemTraGiaoNhau,timLichTheoPhamViVaTieuChi,layChiTietVaTrangThaiHienTai,timLichTrongPhamViCongViec,layLichDeKiemTraQuyen,doiLichChuyenChoVaGhiLichSuNeuHopLe,huyNeuDuQuyenVaBR06,layLichVaTrangThaiHienTai,tiepNhanNeuVanDuDieuKien,layTrangThaiVaGioKetThuc,ghiKhongDenNeuVanDuDieuKien,xacDinhLichBiAnhHuongBoiBacSi,xacDinhLichBiAnhHuongBoiChuyenKhoa"),
            (typeof(ThongBao),
                "MaThongBao,MaLichHen,MaThayDoi,LoaiThongBao,NoiDung,ThoiDiemTao",
                "taoXacNhanVaLapNhacTheoBR10,taoThongBaoDoiVaCapNhatNhac,taoThongBaoHuyVaBoNhacChuaGui,layThongBaoTheoChuSoHuuVaThoiGian,layThongTinChuSoHuu,layNoiDungVaThoiDiemTao"),
            (typeof(QuyTacLich),
                "MaQuyTac,TuNgay,DenNgay,DangApDung,MauLap",
                "lietKeNgayVaCa,giaHan,ketThucTu,ngungApDung"),
            (typeof(CaTheoNgay),
                "MaCaNgay,MaQuyTacNguon,NgayLamViec,Ca,GioCa,DangMo,DaChinhRieng,KhungGio",
                "taoCa,apDungThayDoiKhung,doiTrangThai,ghiNhanChinhRieng"),
            (typeof(KhungGio),
                "MaKhungGio,GioKhung,DangMo",
                "kiemTraMoVaChuaBatDau,doiTrangThai"),
            (typeof(SuKienLichHen),
                "MaThayDoi,MaLichHen,DuLieu",
                "ghiNhan"),
            (typeof(LichNhac),
                "MaThayDoiDatHoacDoi,ThoiDiemNhac,TrangThai",
                "lapNeuConDuThoiGian,ngungNeuDangCho,kiemTraDenHan,danhDauDaTaoThongBao"),
        ];

        const BindingFlags members = BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var missing = new List<string>();
        foreach (var entry in design)
        {
            var methods = entry.Entity.GetMethods(members).Select(method => method.Name).ToHashSet(StringComparer.Ordinal);
            foreach (var name in entry.Properties.Split(','))
                if (entry.Entity.GetProperty(name, members) == null) missing.Add($"{entry.Entity.Name}.{name}");
            foreach (var name in entry.Methods.Split(','))
                if (!methods.Contains(name)) missing.Add($"{entry.Entity.Name}.{name}");
        }
        require(missing.Count == 0, missing.Count == 0
            ? "13 entity khai báo đủ thuộc tính và 101 phương thức theo thiết kế"
            : "Thiếu khai báo theo thiết kế: " + string.Join(", ", missing));
    }
}
