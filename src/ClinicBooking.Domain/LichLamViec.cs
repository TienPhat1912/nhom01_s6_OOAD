using System.Data;
using System.Text.Json;

namespace ClinicBooking.Domain;

public static class LichLamViec
{
    public static DataTable layCaVaTrangThaiTheoNgay(IClinicData data,string doctor,DateOnly day) =>
        data.Query("DailySlots",("doctor",doctor),("day",day));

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

    public static ScheduleEngine lapPhuongAnDinhKy(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static ScheduleEngine lapPhuongAnMotNgay(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static ScheduleEngine lapPhuongAnGiaHan(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static ScheduleEngine lapPhuongAnMoLai(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static void kiemTraPhamViTrangThaiVaChongLan(IClinicData data,ScheduleRequest r) =>
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(data,r.Doctor);
    public static int apDungToanBoNeuConHopLe(IClinicData data,int account,SchedulePreview preview) =>
        ScheduleEngine.Commit(data,account,preview);
    public static ScheduleEngine kiemTraPhamViThoiDiemVaTrangThai(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static int dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(IClinicData data,int account,SchedulePreview preview) =>
        ScheduleEngine.Commit(data,account,preview);

    public static KhungGio kiemTraCaTheoNgayVaTrangThaiKhungGio(IClinicData data,int id)
    {
        var row=data.Query("SlotDetail",("slot",id)).First() ?? throw new InvalidOperationException("Không tìm thấy khung giờ.");
        var slot=new KhungGio {maKhungGio=id,maCaNgay=row.Field<int>("MaCaNgay"),batDau=row.Field<DateTime>("BatDau"),ketThuc=row.Field<DateTime>("KetThuc"),dangMo=row.Field<bool>("DangMo")};
        if (!slot.dangMo || !row.Field<bool>("CaMo") || !slot.chuaBatDau(data.UtcNow) || slot.batDau<row.Field<DateTime>("CaBatDau") || slot.ketThuc>row.Field<DateTime>("CaKetThuc"))
            throw new InvalidOperationException("Ca hoặc khung đã đóng, ngoài ca hoặc đã bắt đầu.");
        return slot;
    }
}
