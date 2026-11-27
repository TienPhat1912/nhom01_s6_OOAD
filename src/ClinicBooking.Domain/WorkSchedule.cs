using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ClinicBooking.Domain;

public enum ScheduleMode { Supplement, Recurring, ReplaceRule, Extend, Move, Reopen, Close }
public sealed record ScheduleRequest(string Doctor,ScheduleMode Mode,DateOnly Start,DateOnly End,
    string Shift,int Weekdays,int RuleId,int ShiftId,int? SlotId,string Reason,Guid RequestId, bool BothShifts=false);
public sealed record PlannedShift(DateOnly Day,string Shift,DateTime Start,DateTime End);
public sealed record ScheduleView(DataTable Rules,DataTable Slots,string EmptyText);
public sealed record SchedulePreview(ScheduleRequest Request,string Stamp,string Description,int? PreviousResult=null);

public sealed partial class QuyTacLich
{
    public bool khopNgay(DateOnly ngay) => ngay>=tuNgay && ngay<=denNgay;
    public void themMauLap(MauLapTuan mau)
    {
        if (mau.thuTrongTuan is <1 or >7 || mau.maCa is not ("SANG" or "CHIEU"))
            throw new ArgumentException("Mẫu thứ hoặc ca không hợp lệ.");
        mau.maQuyTac=maQuyTac;
    }
    public void giaHan(DateOnly denNgayMoi)
    {
        if (!dangApDung || denNgayMoi<=denNgay) throw new InvalidOperationException("Ngày gia hạn phải muộn hơn ngày kết thúc hiện tại.");
        denNgay=denNgayMoi;
    }
    public void ngungApDung() => dangApDung=false;
}

public sealed partial class MauLapTuan
{
    public bool khop(int thu,string ca) => thuTrongTuan==thu && maCa==ca;
}

public sealed partial class CaTheoNgay
{
    public void themKhungGio(KhungGio khung)
    {
        if (khung.batDau<batDau || khung.ketThuc>ketThuc || khung.ketThuc-khung.batDau!=TimeSpan.FromMinutes(20))
            throw new InvalidOperationException("Khung giờ phải dài 20 phút và nằm trọn trong ca.");
        khung.maCaNgay=maCaNgay;
    }
    public void dong() => dangMo=false;
    public void moLai() => dangMo=true;
    public void danhDauChinhRieng() => daChinhRieng=true;
}
public sealed partial class KhungGio
{
    public void dong() => dangMo=false;
    public void moLai() => dangMo=true;
}

public static class RequestJournal
{
    public static int? Find(IClinicData data,int account,string op,Guid key,string payload)
    {
        if (key==Guid.Empty) throw new InvalidOperationException("Thiếu mã yêu cầu.");
        var row=data.Query("Replay",("account",account),("op",op),("request",key.ToString("D"))).First();
        if (row==null) return null;
        var log=new NhatKyThaoTac {maYeuCau=row.Field<string>("MaYeuCau"),chiTiet=row.Field<string>("ChiTiet")};
        if (!log.khopYeuCau(key.ToString("D")) || log.chiTiet!=payload) throw new InvalidOperationException("Mã yêu cầu đã dùng cho nội dung khác.");
        return int.Parse(row.Field<string>("MaDoiTuong")!);
    }
    public static void Save(IClinicData data,int account,string op,string kind,int result,Guid key,string payload) =>
        data.Query("LogWrite",("account",account),("op",op),("now",data.UtcNow),("kind",kind),("result",result.ToString()),
            ("payload",payload),("request",key.ToString("D")));
}

public sealed partial class BacSi
{
    public static void kiemTraBacSiVaChuyenKhoaHoatDong(IClinicData data,string doctor)
    {
        var row=layTrangThaiHienTai(data,doctor);
        if (row==null || !row.Field<bool>("DangHoatDong") || !ChuyenKhoa.kiemTraHoatDong(data,row.Field<string>("MaChuyenKhoa")!))
            throw new InvalidOperationException("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.");
    }
}

public sealed partial class TaiKhoan
{
    public static string xacDinhPhamViTheoVaiTro(string role,string? ownDoctor,string selected) =>
        role switch
        {
            "BS" when ownDoctor!=null && (selected=="" || selected==ownDoctor) => ownDoctor,
            "QTV" when !string.IsNullOrWhiteSpace(selected) => selected,
            "BN" or "NV" when selected=="" => "",
            _ => throw new UnauthorizedAccessException("Ngoài phạm vi lịch làm việc.")
        };
}

public static partial class LichLamViec
{
    public static ScheduleView layQuyTacVaCaTheoNgay(IClinicData data,string doctor,DateOnly start,DateOnly end)
    {
        if (end<start) throw new InvalidOperationException("Khoảng ngày không hợp lệ.");
        var rules=data.Query("ScheduleRules",("doctor",doctor));
        var slots=data.Query("ScheduleRows",("doctor",doctor),("start",start),("end",end));
        bool outside=rules.Rows.Count>0 && !rules.AsEnumerable().Any(r=>DateOnly.FromDateTime(r.Field<DateTime>("TuNgay"))<=end &&
            DateOnly.FromDateTime(r.Field<DateTime>("DenNgay"))>=start);
        return new(rules,slots,outside ? "Ngoài phạm vi quy tắc, không có ca bổ sung." : "Chưa thiết lập ca trong khoảng đã chọn.");
    }

    public static ScheduleView layCaKhungGioVaTrangThai(IClinicData data,string doctor,DateOnly start,DateOnly end) =>
        layQuyTacVaCaTheoNgay(data,doctor,start,end);

    public static int? timKetQuaYeuCau(IClinicData data,int account,ScheduleRequest request) =>
        RequestJournal.Find(data,account,"LICHLAMVIEC",request.RequestId,JsonSerializer.Serialize(request));

    public static List<PlannedShift> lapPhuongAnTheoQuyUoc(ScheduleRequest request) =>
        ScheduleEngine.Expand(request);

    public static SchedulePreview kiemTraToanBoPhuongAn(IClinicData data,ScheduleRequest request,List<PlannedShift> shifts) =>
        ScheduleEngine.Create(data,request,shifts).Preview();

    public static int taoToanBoNeuConHopLe(IClinicData data,int account,SchedulePreview preview) =>
        ScheduleEngine.Commit(data,account,preview);
}

public sealed partial class LichHen
{
    public static DataTable layLichHenLienQuan(IClinicData data,string doctor,DateOnly start,DateOnly end) =>
        data.Query("ScheduleHistory",("doctor",doctor),("start",start),("end",end));
}
