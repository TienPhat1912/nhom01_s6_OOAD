using System.Data;

namespace ClinicBooking.Domain;

public enum TrangThaiLichHen { DaXacNhan=1, DaHuy, DaTiepNhan, KhongDen }
public static class AppointmentStatus
{
    public static TrangThaiLichHen Parse(string text) => text switch {
        "Đã xác nhận"=>TrangThaiLichHen.DaXacNhan, "Đã hủy"=>TrangThaiLichHen.DaHuy,
        "Đã tiếp nhận"=>TrangThaiLichHen.DaTiepNhan, "Không đến"=>TrangThaiLichHen.KhongDen,
        _=>throw new InvalidOperationException("Trạng thái lịch hẹn không hợp lệ.")
    };
    public static string ToText(this TrangThaiLichHen status) => status switch {
        TrangThaiLichHen.DaXacNhan=>"Đã xác nhận", TrangThaiLichHen.DaHuy=>"Đã hủy",
        TrangThaiLichHen.DaTiepNhan=>"Đã tiếp nhận", TrangThaiLichHen.KhongDen=>"Không đến",
        _=>throw new InvalidOperationException("Trạng thái lịch hẹn không hợp lệ.")
    };
}
public sealed record PhamViTruyCap(string Role,int? Patient,string? Doctor);
public sealed record ChiTietLichHen(int Id,int Patient,string PatientName,string Doctor,KhungGio Slot,string Status,bool CanChange=false);
public sealed record KhoangNgay(DateOnly Start,DateOnly End);
public sealed record TieuChiXemLich(DateOnly Start,DateOnly End,string Status);
public sealed record TrangThaiVaGioKetThuc(ChiTietLichHen ChiTiet)
{
    public string TrangThai => ChiTiet.Status;
    public DateTime GioKetThuc => ChiTiet.Slot.ketThuc;
}
public sealed record ChangeChoice(ChiTietLichHen Original,int? NewSlot,string Reason,Guid Key,DateTime? NewStart=null,DateTime? NewEnd=null);
public static class AppointmentReader
{
    internal static EntityRows<LichHen> Visits(DataTable rows)
    {
        // One appointment can have several historical links to the selected schedule.
        bool history = rows.Columns.Contains("KhungHienTai");
        var visits = rows.AsEnumerable().DistinctBy(row => (int)row["MaLichHen"]).Select(row =>
        {
            var slot = new KhungGio {
                maKhungGio = (int)row[history ? "KhungHienTai" : "MaKhungGio"],
                batDau = (DateTime)row[history ? "BatDauHienTai" : "BatDau"],
                ketThuc = (DateTime)row[history ? "KetThucHienTai" : "KetThuc"]
            };
            return new LichHen(slot) {
                maLichHen = (int)row["MaLichHen"], maBenhNhan = (int)row["MaBenhNhan"],
                trangThai = AppointmentStatus.Parse((string)row[history ? "TrangThaiHienTai" : "TrangThai"])
            };
        }).ToList();
        return new(rows, visits);
    }

    public static DataTable List(IClinicData d,PhamViTruyCap scope,DateOnly? start,DateOnly? end,string status,string term)
    {
        if (start>end) throw new InvalidOperationException("Khoảng ngày không hợp lệ.");
        return d.Query("AppointmentList",("role",scope.Role),("patient",scope.Patient),("doctor",scope.Doctor),("start",start),("end",end),("status",status),("term",term.Trim()));
    }
    public static ChiTietLichHen? Detail(IClinicData d,PhamViTruyCap scope,int id)
    {
        var row=d.Query("AppointmentDetail",("role",scope.Role),("patient",scope.Patient),("doctor",scope.Doctor),("id",id)).First();
        if (row==null) return null;
        return new(id,row.Field<int>("MaBenhNhan"),row.Field<string>("BenhNhan")!,row.Field<string>("BacSi")!,
            new KhungGio {maKhungGio=row.Field<int>("MaKhungGio"),batDau=row.Field<DateTime>("BatDau"),ketThuc=row.Field<DateTime>("KetThuc")},row.Field<string>("TrangThai")!);
    }
    internal static PhamViTruyCap WriteScope(IClinicData data,TaiKhoan actor,bool staffOnly=false)
    {
        var scope=new TaiKhoan(data).xacDinhPhamViTheoVaiTro(actor,new NghiepVuXem());
        if (staffOnly ? scope.Role!="NV" : scope.Role is not ("BN" or "NV"))
            throw new UnauthorizedAccessException("Ngoài phạm vi xử lý lịch hẹn.");
        return scope;
    }

    internal static void RequireReason(PhamViTruyCap scope,string? reason)
    {
        if (scope.Role=="NV" && string.IsNullOrWhiteSpace(reason)) throw new InvalidOperationException("Nhân viên cần nhập lý do hỗ trợ.");
    }

    public static ChiTietLichHen Require(this ChiTietLichHen? detail) => detail ?? throw new UnauthorizedAccessException("Lịch không tồn tại hoặc nằm ngoài phạm vi.");

    public static LichHen Model(ChiTietLichHen a) => new(a.Slot) {maLichHen=a.Id,maBenhNhan=a.Patient,trangThai=AppointmentStatus.Parse(a.Status)};
}

public static class AppointmentWriter
{
    public static KetQuaCapNhatLich Save(IClinicData d,LichHen model,int account,string type,KhungGio previous,string reason)
    {
        d.Query("UpdateAppointment",("status",model.trangThai.ToText()),("slot",model.maKhungGio),("id",model.maLichHen));
        return new(model.maLichHen,AppointmentHistory.Save(d,model,account,type,previous,string.IsNullOrWhiteSpace(reason)?null:reason),model.trangThai.ToText());
    }

    internal static void StopReminders(IClinicData d,int appointment,int? beforeEvent=null)
    {
        foreach (DataRow row in d.Query("PendingReminders",("id",appointment),("beforeEvent",beforeEvent)).Rows)
        {
            var reminder=new LichNhac {maSuKien=row.Field<int>("MaSuKien"),trangThaiNhac=row.Field<string>("TrangThaiNhac")!};
            reminder.ngungNhac();
            d.Query("ReminderState",("event",reminder.maSuKien),("status",reminder.trangThaiNhac));
        }
    }
}
