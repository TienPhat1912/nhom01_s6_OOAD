using System.Reflection;
using AnTam;

internal static class DesignChecks
{
    internal static void Run(Action<bool, string> require)
    {
        // Chapter 5 business signatures mapped to C# storage IDs and collection types.
        (Type Entity, string Properties, string Methods)[] design =
        [
            (typeof(TaiKhoan),
                "MaTaiKhoan:Int32, TenDangNhap:String, MatKhauBam:String, MuoiBam:String, TenHienThi:String, Email:String, SoDienThoai:String, VaiTro:String, DangHoatDong:Boolean, LichSuQuanTri:ThayDoiQuanTriTaiKhoan[]",
                """
                kiemTraTonTai(String):Boolean
                taoTaiKhoan(DuLieuDangKyTaiKhoan):KetQua<Int32>
                xacThucVaKiemTraTrangThai(String,String):KetQua<TaiKhoan>
                layHoSoCaNhan(Int32):KetQua<ThongTinCaNhan>
                capNhatThongTinCaNhan(Int32,ThongTinCaNhan):KetQua<ThongTinCaNhan>
                kiemTraMatKhauHienTai(Int32,String):Boolean
                doiThongTinXacThucAnToan(Int32,String,String):KetQuaKiemTra
                xacDinhPhamViTheoVaiTro(Int32,String):KetQua<PhamViTruyCap>
                kiemTraDangNhapDuyNhat(String,Int32?):KetQuaKiemTra
                capTaiKhoanVaGanVaiTro(DuLieuCapTaiKhoan,Int32):KetQua<ThongTinQuanLyTaiKhoan>
                layThongTinQuanLyTaiKhoan(Int32,Int32):KetQua<ThongTinQuanLyTaiKhoan>
                kiemTraTrungPhamViVaQuanTriCuoiCung(Int32,DuLieuCapNhatTaiKhoan,Int32):KetQuaKiemTra
                capNhatNeuDuLieuVanHienHanh(Int32,ThongTinQuanLyTaiKhoan,DuLieuCapNhatTaiKhoan,Int32):KetQua<ThongTinQuanLyTaiKhoan>
                layTaiKhoanVaVaiTro(Int32,Int32):KetQua<ThongTinQuanLyTaiKhoan>
                kiemTraQuanTriCuoiCungVaVaiTro(Int32,String,Int32):KetQuaKiemTra
                ganVaiTroVaGhiLichSu(ThongTinQuanLyTaiKhoan,String,String,Int32):KetQua<ThongTinQuanLyTaiKhoan>
                """),
            (typeof(BenhNhan),
                "MaBenhNhan:Int32, MaTaiKhoan:Int32, HoTen:String, NgaySinh:DateOnly?",
                """
                static taoHoSoBenhNhan(Int32,ThongTinBenhNhan):KetQua<Int32>
                """),
            (typeof(PhienDangNhap),
                "MaPhien:Guid, MaTaiKhoan:Int32, VaiTro:String, PhamVi:PhamViTruyCap, BatDau:DateTime, HetHan:DateTime",
                """
                static thietLapPhien(TaiKhoan):KetQua<PhienDangNhap>
                """),
            (typeof(ChuyenKhoa),
                "MaChuyenKhoa:String, TenChuyenKhoa:String, MoTa:String, DangHoatDong:Boolean, LichSuCapNhat:DauVetCapNhat[]",
                """
                layChuyenKhoaHoatDong():ChuyenKhoa[]
                timChuyenKhoaHoatDong(String):ChuyenKhoa[]
                kiemTraTrangThaiHienTai(String):KetQuaKiemTra
                kiemTraHoatDong(String):KetQuaKiemTra
                layThongTinChuyenKhoa(String):KetQua<ThongTinChuyenKhoa>
                kiemTraChuyenKhoaHoatDong(String):KetQuaKiemTra
                kiemTraMaChuyenKhoaDuyNhat(String):KetQuaKiemTra
                taoChuyenKhoa(String,DuLieuChuyenKhoa,Int32):KetQua<ChuyenKhoa>
                layThongTinHienTai(String,Int32):KetQua<ThongTinChuyenKhoa>
                xacDinhQuyTacVaCaTheoNgayTheoKhoa(String,DateTime):LichLamViec[]
                xacDinhBacSiLienQuan(String):BacSi[]
                capNhatVaNgungSinhCaNeuNgungHoatDong(ThongTinChuyenKhoa,DuLieuChuyenKhoa,Int32):KetQua<ChuyenKhoa>
                """),
            (typeof(BacSi),
                "MaBacSi:String, HoTen:String, MaChuyenKhoa:String, MaTaiKhoan:Int32?, GioiThieu:String, DangHoatDong:Boolean, LichSuCapNhat:DauVetCapNhat[]",
                """
                layBacSiHoatDong():BacSi[]
                timBacSiTheoChuyenKhoa(String,String):BacSi[]
                layTrangThaiHienTai(String):KetQua<Boolean>
                layThongTinCongKhai(String):KetQua<ThongTinBacSiCongKhai>
                kiemTraBacSiVaChuyenKhoaHoatDong(String):KetQuaKiemTra
                kiemTraHoatDongBacSiVaKhoa(String):KetQua<TrangThaiBacSiVaKhoa>
                kiemTraHoSoBacSiVaLienKetTaiKhoan(String):KetQuaKiemTra
                kiemTraHoSoBacSiTuongUng(String,Int32):KetQuaKiemTra
                kiemTraMaBacSiDuyNhat(String):KetQuaKiemTra
                taoHoSoBacSi(String,DuLieuBacSi,Int32):KetQua<BacSi>
                layThongTinHoSoHienTai(String,Int32):KetQua<ThongTinBacSi>
                kiemTraThongTinVaChuyenKhoa(DuLieuBacSi):KetQuaKiemTra
                xacDinhQuyTacVaCaTheoNgayLienQuan(String,DateTime):KetQua<LichLamViec>
                capNhatVaNgungSinhCaNeuNgungHoatDong(ThongTinBacSi,DuLieuBacSi,Int32):KetQua<BacSi>
                """),
            (typeof(LichLamViec),
                "MaBacSi:String, QuyTacLich:QuyTacLich[], CaTheoNgay:CaTheoNgay[], LichSuApDung:LanApDungLich[]",
                """
                layCaVaTrangThaiTheoNgay(String,DateOnly):CaTheoNgay[]
                layQuyTacVaCaTheoNgay(String,DateOnly,DateOnly):KetQua<DuLieuLichTheoKhoang>
                timKetQuaYeuCau(Int32,Guid):LichDaApDung
                lapPhuongAnTheoQuyUoc(String,YeuCauLapLich):KetQua<PhuongAnLich>
                kiemTraToanBoPhuongAn(PhuongAnLich,DateTime):KetQuaKiemTra
                taoToanBoNeuConHopLe(PhuongAnLich,Int32,Guid):KetQua<LichDaApDung>
                lapPhuongAnDinhKy(Int32,DateOnly,DateOnly,MauLap[]):KetQua<PhuongAnLich>
                lapPhuongAnMotNgay(Int32,KhoangGio):KetQua<PhuongAnLich>
                lapPhuongAnGiaHan(Int32,DateOnly):KetQua<PhuongAnLich>
                lapPhuongAnMoLai(PhamViCa,String):KetQua<PhuongAnLich>
                kiemTraPhamViTrangThaiVaChongLan(PhuongAnLich,DateTime):KetQuaKiemTra
                apDungToanBoNeuConHopLe(PhuongAnLich,Int32,Guid):KetQua<LichDaApDung>
                layCaKhungGioVaTrangThai(String,DateOnly):CaTheoNgay[]
                kiemTraPhamViThoiDiemVaTrangThai(PhamViCa,DateTime):KetQuaKiemTra
                dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(PhamViCa,String,Int32,Guid):KetQua<LichDaApDung>
                kiemTraCaTheoNgayVaTrangThaiKhungGio(Int32):ThongTinKhungDat
                """),
            (typeof(LichHen),
                "MaLichHen:Int32, MaBenhNhan:Int32, MaKhungGio:Int32, TrangThai:String, LichSuThayDoi:SuKienLichHen[], LichSuNhac:LichNhac[], NhacLichHienTai:LichNhac",
                """
                layLichHenConHieuLuc(Int32[]):ThongTinLichHen[]
                layLichHenLienQuan(Int32[]):AnhHuongLichHen[]
                xacDinhLichBiAnhHuong(PhuongAnLich):AnhHuongLichHen[]
                layLichDangChiemTrongPhamVi(PhamViCa):ThongTinLichHen[]
                timKetQuaYeuCauDat(Int32,Guid):ThayDoiLichDaGhi
                datLichVaChiemChoNeuConHopLe(Int32,Int32,Int32,Guid):KetQua<ThayDoiLichDaGhi>
                kiemTraLichDangChiemKhungGio(Int32,Int32?):Boolean
                kiemTraGiaoNhau(BenhNhan,KhungGio,Int32?):Boolean
                timLichTheoPhamViVaTieuChi(PhamViTruyCap,TieuChiLichHen):KetQua<DanhSachLichHen>
                layChiTietVaTrangThaiHienTai(Int32,PhamViTruyCap):KetQua<ThongTinLichHen>
                timLichTrongPhamViCongViec(Int32,TieuChiLichHen):KetQua<DanhSachLichHen>
                layLichDeKiemTraQuyen(Int32,Int32):KetQua<ThongTinLichHen>
                doiLichChuyenChoVaGhiLichSuNeuHopLe(Int32,Int32,String,Int32,Guid):KetQua<ThayDoiLichDaGhi>
                huyNeuDuQuyenVaBR06(Int32,String,Int32,Guid):KetQua<ThayDoiLichDaGhi>
                layLichVaTrangThaiHienTai(Int32,Int32):KetQua<ThongTinLichHen>
                tiepNhanNeuVanDuDieuKien(Int32,Int32,Int32,DateTime):KetQua<ThayDoiLichDaGhi>
                layTrangThaiVaGioKetThuc(Int32,Int32):KetQua<TrangThaiVaGioKetThuc>
                ghiKhongDenNeuVanDuDieuKien(Int32,Int32,DateTime):KetQua<ThayDoiLichDaGhi>
                xacDinhLichBiAnhHuongBoiBacSi(String,DateTime):AnhHuongLichHen[]
                xacDinhLichBiAnhHuongBoiChuyenKhoa(String,DateTime):AnhHuongLichHen[]
                """),
            (typeof(ThongBao),
                "MaThongBao:Int32, MaLichHen:Int32, MaThayDoi:Int32, LoaiThongBao:String, NoiDung:String, ThoiDiemTao:DateTime",
                """
                taoXacNhanVaLapNhacTheoBR10(ThayDoiLichDaGhi):KetQua<ThongBaoVaLichNhac>
                taoThongBaoDoiVaCapNhatNhac(ThayDoiLichDaGhi):KetQua<ThongBaoVaLichNhac>
                taoThongBaoHuyVaBoNhacChuaGui(ThayDoiLichDaGhi):KetQua<ThongBaoVaLichNhac>
                layThongBaoTheoChuSoHuuVaThoiGian(Int32,DateOnly?,DateOnly?):KetQua<DanhSachThongBao>
                layThongTinChuSoHuu(Int32):Int32?
                layNoiDungVaThoiDiemTao(Int32,Int32):KetQua<ChiTietThongBao>
                """),
            (typeof(QuyTacLich),
                "MaQuyTac:Int32, TuNgay:DateOnly, DenNgay:DateOnly, DangApDung:Boolean, MauLap:MauLap[]",
                """
                lietKeNgayVaCa(DateOnly,DateOnly):NgayVaCa[]
                giaHan(DateOnly):KetQuaKiemTra
                ketThucTu(DateOnly):KetQuaKiemTra
                ngungApDung():KetQuaKiemTra
                """),
            (typeof(CaTheoNgay),
                "MaCaNgay:Int32, MaQuyTacNguon:Int32?, NgayLamViec:DateOnly, Ca:String, GioCa:KhoangGio, DangMo:Boolean, DaChinhRieng:Boolean, KhungGio:KhungGio[]",
                """
                taoCa(NgayVaCa,Int32?):KetQua<CaTheoNgay>
                apDungThayDoiKhung(KhoangGio,ThayDoiDuKien<DuLieuKhung>[]):KetQuaKiemTra
                doiTrangThai(Boolean):KetQuaKiemTra
                ghiNhanChinhRieng():KetQuaKiemTra
                """),
            (typeof(KhungGio),
                "MaKhungGio:Int32, GioKhung:KhoangGio, DangMo:Boolean",
                """
                kiemTraMoVaChuaBatDau(DateTime):KetQuaKiemTra
                doiTrangThai(Boolean):KetQuaKiemTra
                """),
            (typeof(SuKienLichHen),
                "MaThayDoi:Int32, MaLichHen:Int32, DuLieu:ThayDoiLichHen",
                """
                ghiNhan(Int32,ThayDoiLichHen):KetQua<SuKienLichHen>
                """),
            (typeof(LichNhac),
                "MaThayDoiDatHoacDoi:Int32, ThoiDiemNhac:DateTime, TrangThai:String",
                """
                lapNeuConDuThoiGian(SuKienLichHen,DateTime,DateTime):LichNhac
                ngungNeuDangCho():Boolean
                kiemTraDenHan(DateTime):KetQuaKiemTra
                danhDauDaTaoThongBao():KetQuaKiemTra
                """)
        ];

        const BindingFlags members = BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var missing = new List<string>();
        foreach (var entry in design)
        {
            var methods = entry.Entity.GetMethods(members);
            var signatures = methods.Select(Signature).ToHashSet(StringComparer.Ordinal);
            var staticSignatures = methods.Where(method => method.IsStatic).Select(Signature).ToHashSet(StringComparer.Ordinal);
            var properties = entry.Entity.GetProperties(members).Select(property => $"{property.Name}:{TypeName(property.PropertyType)}")
                .ToHashSet(StringComparer.Ordinal);
            foreach (var property in entry.Properties.Split(',', StringSplitOptions.TrimEntries))
                if (!properties.Contains(property)) missing.Add($"{entry.Entity.Name}.{property}");
            foreach (var signature in entry.Methods.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                bool requiresStatic = signature.StartsWith("static ", StringComparison.Ordinal);
                if (requiresStatic ? !staticSignatures.Contains(signature["static ".Length..]) : !signatures.Contains(signature))
                    missing.Add($"{entry.Entity.Name}.{signature}");
            }
        }
        require(missing.Count == 0, missing.Count == 0
            ? "13 entity, 71 thuộc tính và 101 chữ ký nghiệp vụ theo thiết kế"
            : "Thiếu khai báo theo thiết kế: " + string.Join(", ", missing));
    }

    private static string Signature(MethodInfo method)
    {
        var parameters = method.GetParameters();
        // The SQL transaction is supplied separately from the UML business arguments.
        int first = parameters.Length > 0 && parameters[0].ParameterType == typeof(Store) ? 1 : 0;
        return $"{method.Name}({string.Join(",", parameters.Skip(first).Select(parameter => TypeName(parameter.ParameterType)))}):{TypeName(method.ReturnType)}";
    }

    private static string TypeName(Type type)
    {
        if (Nullable.GetUnderlyingType(type) is { } valueType) return TypeName(valueType) + "?";
        if (type.IsArray) return TypeName(type.GetElementType()!) + "[]";
        if (!type.IsGenericType) return type.Name;

        var definition = type.GetGenericTypeDefinition();
        var arguments = type.GetGenericArguments().Select(TypeName).ToArray();
        if (definition == typeof(List<>) || definition == typeof(IEnumerable<>) || definition == typeof(IReadOnlyList<>))
            return arguments[0] + "[]";
        return definition.Name.Split((char)96)[0] + "<" + string.Join(",", arguments) + ">";
    }
}
