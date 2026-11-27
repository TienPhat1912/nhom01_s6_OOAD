using System.Data;

namespace ClinicBooking.Domain;

public enum ScheduleMode { Supplement, Recurring, ReplaceRule, Extend, Move, Reopen, Close }
public sealed record ScheduleRequest(string Doctor,ScheduleMode Mode,DateOnly Start,DateOnly End,
    string Shift,int Weekdays,int RuleId,int ShiftId,int? SlotId,string Reason,Guid RequestId, bool BothShifts=false);
public sealed record PlannedShift(DateOnly Day,string Shift,DateTime Start,DateTime End);
public sealed record ScheduleView(DataTable Rules,DataTable Slots,string EmptyText);
public sealed record SchedulePreview(ScheduleRequest Request,string Stamp,string Description,int? PreviousResult=null);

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
