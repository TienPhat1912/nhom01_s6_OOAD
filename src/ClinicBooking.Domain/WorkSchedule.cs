using System.Data;

namespace ClinicBooking.Domain;

public enum ScheduleMode { Supplement, Recurring, ReplaceRule, Extend, Move, Reopen, Close }
public sealed record DuLieuLapLich(string Doctor,ScheduleMode Mode,DateOnly Start,DateOnly End,
    string Shift,int Weekdays,int RuleId,int ShiftId,int? SlotId,string Reason,Guid RequestId, bool BothShifts=false);
public sealed record PlannedShift(DateOnly Day,string Shift,DateTime Start,DateTime End);
public sealed record QuyTacVaCa(DataTable Rules,DataTable Slots,string EmptyText);
public sealed record DuLieuSuaDinhKy(DuLieuLapLich Request);
public sealed record DuLieuSuaCa(DuLieuLapLich Request);
public sealed record PhamViMoLai(DuLieuLapLich Request);
public sealed record KetQuaApDungLich(int Id,DuLieuLapLich Request,int? MaQuyTac,IReadOnlyList<CaVaKhung> CacCa,IReadOnlyList<int> CaDaBo)
{
    public void KiemTraYeuCau(DuLieuLapLich request)
    {
        if (Request!=request) throw new InvalidOperationException("Mã yêu cầu đã dùng cho nội dung khác.");
    }
}
public sealed record TinhTrangKhungGio(KhungGio? Khung,int? MaCa,bool CaMo,bool KhaDung,string? TenBacSi);
public sealed record CaVaKhung(CaTheoNgay Ca,IReadOnlyList<KhungGio> Khung)
{
    internal static List<CaVaKhung> Read(IEnumerable<DataRow> rows,string doctor) =>
        rows.GroupBy(r=>(int)r["MaCaNgay"]).Select(group =>
        {
            var r=group.First();
            var shift=new CaTheoNgay {maCaNgay=group.Key,maBacSi=doctor,ngayLamViec=DateOnly.FromDateTime((DateTime)r["NgayLamViec"]),
                maCa=(string)r["MaCa"],maQuyTacNguon=r.Field<int?>("MaQuyTacNguon"),daChinhRieng=(bool)r["DaChinhRieng"],
                batDau=(DateTime)r["CaBatDau"],ketThuc=(DateTime)r["CaKetThuc"],dangMo=(bool)r["CaMo"]};
            var slots=group.Select(slot=>new KhungGio {maCaNgay=group.Key,maKhungGio=(int)slot["MaKhungGio"],
                batDau=(DateTime)slot["BatDau"],ketThuc=(DateTime)slot["KetThuc"],dangMo=(bool)slot["DangMo"]}).ToArray();
            return new CaVaKhung(shift,slots);
        }).ToList();
}
public sealed class PhamViDong(DuLieuLapLich request)
{
    public DuLieuLapLich Request {get;}=request;
    public PhuongAnLich? Plan {get; internal set;}
    public PhamViDong(PhuongAnLich plan) : this(plan.Request) { Plan=plan; }
}

public sealed record PhuongAnLich(DuLieuLapLich Request,string Stamp,string Description,int? PreviousResult=null)
{
    internal DataTable Affected {get;init;}=new();
    internal KetQuaThaoTac Validation {get;init;}=new("Chưa kiểm tra",LyDo:"Cần lập phương án trước khi kiểm tra.");
    public IReadOnlyList<PlannedShift> Additions {get;init;}=[];
    public void CheckHistory(EntityRows<LichHen> affected)
    {
        var statuses=affected.Table.AsEnumerable().Select(r=>r.Field<string>("TrangThai")).ToHashSet();
        if (statuses.Contains("Đã tiếp nhận")) throw new InvalidOperationException("Phạm vi có lịch đã tiếp nhận.");
        if (statuses.Contains("Đã xác nhận")) throw new InvalidOperationException("Cần nhân viên đổi hoặc hủy lịch đã xác nhận trước.");
        if (Request.Mode!=ScheduleMode.Close && statuses.Count>0) throw new InvalidOperationException("Khung giờ có tham chiếu lịch sử.");
    }
}

public static class RequestJournal
{
    internal static KetQuaApDungLich? FindSchedule(IClinicData data,int account,Guid key)
    {
        if (key==Guid.Empty) throw new InvalidOperationException("Thiếu mã yêu cầu.");
        var row=data.Query("Replay",("account",account),("op","LICHLAMVIEC"),("request",key.ToString("D"))).First();
        if (row==null) return null;
        using var json=System.Text.Json.JsonDocument.Parse((string)row["ChiTiet"]);
        var root=json.RootElement;
        if (root.TryGetProperty("CacCa",out _))
            return System.Text.Json.JsonSerializer.Deserialize<KetQuaApDungLich>(root)!;
        // Earlier versions stored the applied ID and request, without a snapshot of its shifts.
        var original=System.Text.Json.JsonSerializer.Deserialize<DuLieuLapLich>(root)!;
        return new(int.Parse((string)row["MaDoiTuong"]),original,null,[],[]);
    }

    public static int? Find(IClinicData data,int account,string op,Guid key,string? payload=null)
    {
        if (key==Guid.Empty) throw new InvalidOperationException("Thiếu mã yêu cầu.");
        var row=data.Query("Replay",("account",account),("op",op),("request",key.ToString("D"))).First();
        if (row==null) return null;
        var log=new NhatKyThaoTac {maYeuCau=row.Field<string>("MaYeuCau"),chiTiet=row.Field<string>("ChiTiet")};
        if (!log.khopYeuCau(key.ToString("D")) || payload!=null && log.chiTiet!=payload) throw new InvalidOperationException("Mã yêu cầu đã dùng cho nội dung khác.");
        return int.Parse(row.Field<string>("MaDoiTuong")!);
    }
    public static void Save(IClinicData data,int account,string op,string kind,int result,Guid key,string payload) =>
        data.Query("LogWrite",("account",account),("op",op),("now",data.UtcNow),("kind",kind),("result",result.ToString()),
            ("payload",payload),("request",key.ToString("D")));
}
