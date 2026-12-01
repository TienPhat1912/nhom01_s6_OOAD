using System.Data;
using System.Text.Json;

namespace ClinicBooking.Domain;

public sealed class LichLamViec(IClinicData data, Guid? requestId=null)
{
    public EntityRows<CaTheoNgay> layCaVaTrangThaiTheoNgay(BacSi bacSi, DateOnly ngay)
    {
        var rows = data.Query("DailySlots",("doctor",bacSi.maBacSi),("day",ngay));
        var shifts = rows.AsEnumerable().DistinctBy(r => (int)r["MaCaNgay"]).Select(r => new CaTheoNgay {
            maCaNgay = (int)r["MaCaNgay"], maBacSi = bacSi.maBacSi, ngayLamViec = ngay, maCa = (string)r["MaCa"],
            maQuyTacNguon = r.Field<int?>("MaQuyTacNguon"), daChinhRieng = (bool)r["DaChinhRieng"],
            batDau = (DateTime)r["CaBatDau"], ketThuc = (DateTime)r["CaKetThuc"], dangMo = (bool)r["CaMo"]
        }).ToList();
        return new(rows, shifts);
    }

    public QuyTacVaCa layQuyTacVaCaTheoNgay(BacSi bacSi, DateOnly tuNgay, DateOnly denNgay)
    {
        if (denNgay<tuNgay) throw new InvalidOperationException("Khoảng ngày không hợp lệ.");
        var rules=data.Query("ScheduleRules",("doctor",bacSi.maBacSi));
        var slots=data.Query("ScheduleRows",("doctor",bacSi.maBacSi),("start",tuNgay),("end",denNgay));
        var inRange=rules.Clone();
        foreach (var row in rules.AsEnumerable().Where(r=>DateOnly.FromDateTime(r.Field<DateTime>("TuNgay"))<=denNgay &&
            DateOnly.FromDateTime(r.Field<DateTime>("DenNgay"))>=tuNgay)) inRange.ImportRow(row);
        bool outside=rules.Rows.Count>0 && inRange.Rows.Count==0;
        return new(inRange,slots,outside ? "Ngoài phạm vi quy tắc, không có ca bổ sung." : "Chưa thiết lập ca trong khoảng đã chọn.");
    }

    public EntityRows<CaVaKhung> layCaKhungGioVaTrangThai(BacSi bacSi, DateOnly ngay) {
        var rows=data.Query("ScheduleRows",("doctor",bacSi.maBacSi),("start",ngay),("end",ngay));
        return new(rows,CaVaKhung.Read(rows.AsEnumerable(),bacSi.maBacSi));
    }

    public KetQuaApDungLich? timKetQuaYeuCau(TaiKhoan nguoiThucHien, string maYeuCau) => RequestJournal.FindSchedule(data,nguoiThucHien.maTaiKhoan,Guid.Parse(maYeuCau));

    public PhuongAnLich lapPhuongAnTheoQuyUoc(BacSi bacSi, DuLieuLapLich duLieuLapLich) {
        var request=duLieuLapLich with {Doctor=bacSi.maBacSi};
        return ScheduleEngine.Create(data,request,ScheduleEngine.Expand(request)).Preview();
    }

    public KetQuaThaoTac kiemTraToanBoPhuongAn(PhuongAnLich phuongAn) => phuongAn.Validation;

    public KetQuaApDungLich taoToanBoNeuConHopLe(PhuongAnLich phuongAn, TaiKhoan nguoiThucHien, string maYeuCau)
    {
        if (Guid.Parse(maYeuCau)!=phuongAn.Request.RequestId) throw new InvalidOperationException("Mã yêu cầu không khớp phương án.");
        return ScheduleEngine.Commit(data,nguoiThucHien.maTaiKhoan,phuongAn,ScheduleMode.Recurring,ScheduleMode.Supplement);
    }

    public PhuongAnLich lapPhuongAnDinhKy(QuyTacLich quyTac, DateOnly ngayHieuLuc, DuLieuSuaDinhKy thayDoi) => ScheduleEngine.Adjust(data,thayDoi.Request with {Mode=ScheduleMode.ReplaceRule,RuleId=quyTac.maQuyTac,Doctor=quyTac.maBacSi,Start=ngayHieuLuc}).Preview();

    public PhuongAnLich lapPhuongAnMotNgay(CaTheoNgay ca, DuLieuSuaCa thayDoi) => ScheduleEngine.Adjust(data,thayDoi.Request with {Mode=ScheduleMode.Move,ShiftId=ca.maCaNgay,Doctor=ca.maBacSi,Start=ca.ngayLamViec}).Preview();

    public PhuongAnLich lapPhuongAnGiaHan(QuyTacLich quyTac, DateOnly denNgayMoi)
    {
        var extension = new DuLieuLapLich(quyTac.maBacSi,ScheduleMode.Extend,default,denNgayMoi,
            string.Empty,0,quyTac.maQuyTac,0,null,string.Empty,requestId ?? Guid.NewGuid());
        return ScheduleEngine.Adjust(data,extension).Preview();
    }

    public PhuongAnLich lapPhuongAnMoLai(PhamViMoLai phamViMoLai) => ScheduleEngine.Adjust(data,phamViMoLai.Request with {Mode=ScheduleMode.Reopen}).Preview();

    public static KetQuaThaoTac kiemTraPhamViTrangThaiVaChongLan(PhuongAnLich phuongAn) => phuongAn.Validation;

    public KetQuaApDungLich apDungToanBoNeuConHopLe(PhuongAnLich phuongAn, TaiKhoan nguoiThucHien) => ScheduleEngine.Commit(data,nguoiThucHien.maTaiKhoan,phuongAn,ScheduleMode.ReplaceRule,ScheduleMode.Move,ScheduleMode.Extend,ScheduleMode.Reopen);

    public KetQuaThaoTac kiemTraPhamViThoiDiemVaTrangThai(PhamViDong phamViDong, DateTime thoiDiem) {
        phamViDong.Plan=null;
        return KetQuaThaoTac.Validate(()=>phamViDong.Plan=ScheduleEngine.Adjust(data,phamViDong.Request with {Mode=ScheduleMode.Close},thoiDiem).Preview());
    }

    public KetQuaApDungLich dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(PhamViDong phamViDong, TaiKhoan nguoiThucHien) => ScheduleEngine.Commit(data,nguoiThucHien.maTaiKhoan,phamViDong.Plan ?? throw new InvalidOperationException("Cần kiểm tra phạm vi đóng."),ScheduleMode.Close);

    public TinhTrangKhungGio kiemTraCaTheoNgayVaTrangThaiKhungGio(KhungGio khungGio) {
        var r=data.Query("SlotDetail",("slot",khungGio.maKhungGio)).First();
        if (r==null) return new(null,null,false,false,null);
        var slot=new KhungGio {maKhungGio=(int)r["MaKhungGio"],maCaNgay=(int)r["MaCaNgay"],batDau=(DateTime)r["BatDau"],ketThuc=(DateTime)r["KetThuc"],dangMo=(bool)r["DangMo"]};
        return new(slot,slot.maCaNgay,(bool)r["CaMo"],BookingAvailability.AvailableSlot(r,data.UtcNow)!=null,(string)r["BacSi"]);
    }

}
