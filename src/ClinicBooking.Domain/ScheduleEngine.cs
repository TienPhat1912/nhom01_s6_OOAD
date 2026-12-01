using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ClinicBooking.Domain;

public sealed class ScheduleEngine
{
    private readonly DuLieuLapLich request;
    private readonly QuyTacVaCa view;
    private readonly List<PlannedShift> additions=[];
    private readonly List<int> removals=[];
    private readonly List<int> relink=[];
    private readonly List<DataRow> targets=[];
    private readonly List<string> preserved=[];
    private readonly List<MauLapTuan> patterns=[];
    private readonly QuyTacLich? oldRule;
    private readonly List<DataRow> sourceRule=[];
    private readonly DateOnly rangeStart;
    private readonly DateOnly rangeEnd;
    private PlannedShift? movement;
    private readonly IClinicData data;

    private ScheduleEngine(IClinicData data,DuLieuLapLich request)
    {
        this.request=request;
        this.data=data;
        if (string.IsNullOrWhiteSpace(request.Doctor)) throw new InvalidOperationException("Cần chọn bác sĩ.");
        rangeStart=request.Start; rangeEnd=request.End;
        if (request.Mode is ScheduleMode.ReplaceRule or ScheduleMode.Extend)
        {
            var rules=data.Query("ScheduleRules",("doctor",request.Doctor));
            var matches=rules.AsEnumerable().Where(r=>r.Field<int>("MaQuyTac")==request.RuleId).ToList();
            sourceRule.AddRange(matches);
            var rule=matches.FirstOrDefault() ?? throw new InvalidOperationException("Không tìm thấy quy tắc của bác sĩ.");
            oldRule=new QuyTacLich {maQuyTac=request.RuleId,tuNgay=DateOnly.FromDateTime(rule.Field<DateTime>("TuNgay")),
                denNgay=DateOnly.FromDateTime(rule.Field<DateTime>("DenNgay")),dangApDung=rule.Field<bool>("DangApDung")};
            if (!oldRule.dangApDung) throw new InvalidOperationException("Quy tắc đã ngừng áp dụng.");
            if (request.Mode==ScheduleMode.Extend)
            {
                rangeStart=oldRule.denNgay.AddDays(1);
                patterns.AddRange(matches.Select(r=>new MauLapTuan { maQuyTac=request.RuleId,thuTrongTuan=r.Field<int>("ThuTrongTuan"),maCa=r.Field<string>("MaCa")! }));
            }
            else
            {
                if (!oldRule.khopNgay(request.Start)) throw new InvalidOperationException("Ngày hiệu lực phải thuộc quy tắc cũ.");
                if (oldRule.denNgay>rangeEnd) rangeEnd=oldRule.denNgay;
            }
        }
        if (request.Mode is ScheduleMode.Close or ScheduleMode.Reopen or ScheduleMode.Move or ScheduleMode.Supplement)
            rangeEnd=rangeStart;
        if (rangeEnd<rangeStart) throw new InvalidOperationException("Ngày kết thúc không hợp lệ.");
        view=new LichLamViec(data).layQuyTacVaCaTheoNgay(new BacSi {maBacSi=request.Doctor}, rangeStart, rangeEnd);
    }

    public static List<PlannedShift> Expand(DuLieuLapLich r)
    {
        var last=r.Mode==ScheduleMode.Supplement?r.Start:r.End;
        if (last<r.Start || r.Shift is not ("SANG" or "CHIEU")) throw new InvalidOperationException("Khoảng ngày hoặc mã ca không hợp lệ.");
        var result=new List<PlannedShift>();
        for (int number=r.Start.DayNumber;number<=last.DayNumber;number++)
        {
            var day=DateOnly.FromDayNumber(number);
            int iso=((int)day.DayOfWeek+6)%7;
            if (r.Mode!=ScheduleMode.Supplement && (r.Weekdays & (1<<iso))==0) continue;
            if (r.BothShifts && r.Mode!=ScheduleMode.Supplement) result.Add(Shift(day,r.Shift=="SANG"?"CHIEU":"SANG"));
            result.Add(Shift(day,r.Shift));
        }
        return result;
    }

    private static PlannedShift Shift(DateOnly day,string code)
    {
        if (code is not ("SANG" or "CHIEU")) throw new InvalidOperationException("Mã ca không hợp lệ.");
        var start=day.ToDateTime(new TimeOnly(code=="SANG"?0:6,0),DateTimeKind.Utc);
        return new(day,code,start,start.AddHours(4));
    }

    public static ScheduleEngine Create(IClinicData data,DuLieuLapLich request,List<PlannedShift> shifts)
    {
        var plan=new ScheduleEngine(data,request);
        plan.Populate(shifts);
        return plan;
    }

    public static ScheduleEngine Adjust(IClinicData data,DuLieuLapLich r,DateTime? at=null)
    {
        var plan=new ScheduleEngine(data,r);
        switch (r.Mode)
        {
            case ScheduleMode.Extend:
                if (r.End<=plan.oldRule!.denNgay) throw new InvalidOperationException("Ngày gia hạn phải sau ngày kết thúc cũ.");
                var extra=new List<PlannedShift>();
                for (int n=plan.rangeStart.DayNumber;n<=r.End.DayNumber;n++)
                {
                    var day=DateOnly.FromDayNumber(n);
                    int iso=((int)day.DayOfWeek+6)%7+1;
                    foreach (var pattern in plan.patterns.Where(p=>p.khop(iso,p.maCa)))
                        extra.Add(Shift(day,pattern.maCa));
                }
                plan.Populate(extra);
                break;
            case ScheduleMode.ReplaceRule:
                plan.Populate(Expand(r));
                break;
            case ScheduleMode.Move:
            case ScheduleMode.Reopen:
            case ScheduleMode.Close:
                plan.SelectTarget(at ?? data.UtcNow);
                break;
            default: throw new InvalidOperationException("Thao tác lịch không phù hợp.");
        }
        return plan;
    }

    private void Populate(List<PlannedShift> shifts)
    {
        if (shifts.Count==0 && request.Mode!=ScheduleMode.Extend) throw new InvalidOperationException("Không có ngày khớp thứ đã chọn.");
        if (rangeStart<DateOnly.FromDateTime(data.UtcNow.AddHours(7))) throw new InvalidOperationException("Ngày bắt đầu đã qua.");
        var existing=view.Slots.AsEnumerable().GroupBy(r=>r.Field<int>("MaCaNgay")).Select(g=>g.First()).ToList();
        var replaceable=new HashSet<int>();
        if (request.Mode==ScheduleMode.ReplaceRule)
        {
            foreach (var row in existing)
            {
                int id=row.Field<int>("MaCaNgay");
                if (row.Field<int?>("MaQuyTacNguon")==request.RuleId && row.Field<bool>("CaMo") && !row.Field<bool>("DaChinhRieng"))
                    replaceable.Add(id);
                else preserved.Add($"Giữ ca #{id} ngày {row.Field<DateTime>("NgayLamViec"):dd/MM}.");
            }
        }
        foreach (var shift in shifts)
        {
            var same=existing.FirstOrDefault(r=>DateOnly.FromDateTime(r.Field<DateTime>("NgayLamViec"))==shift.Day && r.Field<string>("MaCa")==shift.Shift);
            if (same!=null && request.Mode is ScheduleMode.Extend or ScheduleMode.ReplaceRule)
            {
                var id=same.Field<int>("MaCaNgay");
                if (replaceable.Remove(id)) relink.Add(id);
                else if (request.Mode==ScheduleMode.Extend) preserved.Add($"Giữ ca #{id} đã có.");
                else throw new InvalidOperationException($"Trùng ca được giữ nguyên #{id} ngày {shift.Day:dd/MM}.");
                continue;
            }
            if (same!=null)
                throw new InvalidOperationException(same.Field<bool>("CaMo")?$"Trùng ca {shift.Shift} ngày {shift.Day:dd/MM}.":"Ca đã đóng. Dùng chức năng mở lại.");
            if (shift.Start<=data.UtcNow) throw new InvalidOperationException("Ca dự kiến đã bắt đầu.");
            additions.Add(shift);
        }
        removals.AddRange(replaceable);
        targets.AddRange(view.Slots.AsEnumerable().Where(r=>removals.Contains(r.Field<int>("MaCaNgay"))));
        if (targets.Any(r=>r.Field<DateTime>("CaBatDau")<=data.UtcNow)) throw new InvalidOperationException("Ca cần thay đổi đã bắt đầu.");
        if (request.Mode==ScheduleMode.ReplaceRule && oldRule!.denNgay==request.End && additions.Count+removals.Count==0 &&
            view.Rules.AsEnumerable().Where(r=>r.Field<int>("MaQuyTac")==request.RuleId)
                .Select(r=>(r.Field<int>("ThuTrongTuan"),r.Field<string>("MaCa")!)).ToHashSet().SetEquals(NewPatterns()))
            throw new InvalidOperationException("Phương án không tạo thay đổi.");
    }

    private IEnumerable<(int,string)> NewPatterns()
    {
        for (int i=0;i<7;i++) if ((request.Weekdays & (1<<i))!=0)
        {
            yield return (i+1,request.Shift);
            if (request.BothShifts) yield return (i+1,request.Shift=="SANG"?"CHIEU":"SANG");
        }
    }

    private void SelectTarget(DateTime at)
    {
        targets.AddRange(view.Slots.AsEnumerable().Where(r=>r.Field<int>("MaCaNgay")==request.ShiftId &&
            (request.SlotId==null || r.Field<int>("MaKhungGio")==request.SlotId)));
        if (targets.Count==0) throw new InvalidOperationException("Không tìm thấy ca/khung trong phạm vi.");
        var first=targets[0];
        if (first.Field<DateTime>("CaBatDau")<=at) throw new InvalidOperationException("Ca đã bắt đầu.");
        if (request.Mode==ScheduleMode.Move)
        {
            if (request.SlotId!=null) throw new InvalidOperationException("Chọn toàn ca để chuyển ca.");
            movement=Shift(request.Start,request.Shift);
            if (movement.Start==first.Field<DateTime>("CaBatDau")) throw new InvalidOperationException("Phương án không tạo thay đổi.");
            return;
        }
        if (string.IsNullOrWhiteSpace(request.Reason)) throw new InvalidOperationException("Cần nhập lý do đóng hoặc mở lại.");
        bool open=first.Field<bool>("CaMo");
        if (request.Mode==ScheduleMode.Close && (!open || targets.Any(r=>!r.Field<bool>("DangMo"))))
            throw new InvalidOperationException("Phạm vi có ca hoặc khung đã đóng.");
        if (request.Mode==ScheduleMode.Reopen)
        {
            if (request.SlotId!=null && !open) throw new InvalidOperationException("Cần mở lại ca trước.");
            if (open && targets.All(r=>r.Field<bool>("DangMo"))) throw new InvalidOperationException("Phạm vi đã mở.");
        }
    }

    internal void ValidateSchedule()
    {
        if (!new BacSi(data).kiemTraBacSiVaChuyenKhoaHoatDong(new BacSi {maBacSi=request.Doctor})) throw new InvalidOperationException("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.");
        var retained=view.Slots.AsEnumerable().Where(row=>!removals.Contains(row.Field<int>("MaCaNgay")) &&
            (movement==null || row.Field<int>("MaCaNgay")!=request.ShiftId)).DistinctBy(row=>row.Field<int>("MaCaNgay")).ToList();
        foreach (var shift in movement==null ? additions.AsEnumerable() : additions.Append(movement))
        {
            if (shift.Start<=data.UtcNow) throw new InvalidOperationException("Ca dự kiến đã bắt đầu.");
            if (retained.Any(row=>row.Field<DateTime>("CaBatDau")<shift.End && shift.Start<row.Field<DateTime>("CaKetThuc") ||
                DateOnly.FromDateTime(row.Field<DateTime>("NgayLamViec"))==shift.Day && row.Field<string>("MaCa")==shift.Shift))
                throw new InvalidOperationException($"Chồng lấn ca ngày {shift.Day:dd/MM}.");
        }
    }

    internal DataTable AffectedAppointments(bool occupiedOnly)
    {
        if (targets.Count==0 || request.Mode==ScheduleMode.Reopen) return new DataTable();
        var ids=targets.Select(row=>row.Field<int>("MaKhungGio")).ToHashSet();
        var history=new LichHen(storage:data).layLichHenLienQuan(new BacSi {maBacSi=request.Doctor},rangeStart,rangeEnd).Table;
        var result=history.Clone();
        foreach (DataRow row in history.Rows)
            if (ids.Contains(row.Field<int>("MaKhungGio")) && (!occupiedOnly || row.Field<string>("TrangThai") is "Đã xác nhận" or "Đã tiếp nhận"))
                result.ImportRow(row);
        return result;
    }

    public PhuongAnLich Preview()
    {
        var description=new List<string>();
        description.AddRange(additions.Select(s=>$"Thêm {s.Day:dd/MM/yyyy} · {s.Shift}, 12 khung"));
        description.AddRange(removals.Select(id=>$"Bỏ ca #{id} chưa được tham chiếu"));
        description.AddRange(relink.Select(id=>$"Giữ giờ ca #{id}, liên kết quy tắc kế tiếp"));
        description.AddRange(preserved);
        if (request.Mode==ScheduleMode.Extend) description.Add($"Gia hạn đến {request.End:dd/MM/yyyy}");
        if (request.Mode is ScheduleMode.Close or ScheduleMode.Reopen or ScheduleMode.Move)
            description.Add($"{request.Mode switch {ScheduleMode.Close=>"Đóng",ScheduleMode.Reopen=>"Mở lại",_=>"Chuyển ca"}} · ca #{request.ShiftId}, {targets.Count} khung · {request.Reason}");
        var relevantRules=view.Rules.AsEnumerable().Where(r=>r.Field<int>("MaQuyTac")!=request.RuleId).Concat(sourceRule);
        var bytes=JsonSerializer.SerializeToUtf8Bytes(new {request, rows=view.Slots.AsEnumerable().Select(r=>r.ItemArray), rules=relevantRules.Select(r=>r.ItemArray),description});
        return new(request,Convert.ToHexString(SHA256.HashData(bytes)),string.Join(Environment.NewLine,description)) {
            Additions=additions.ToArray(), Affected=AffectedAppointments(request.Mode==ScheduleMode.Close),
            Validation=request.Mode==ScheduleMode.Close ? new("Hợp lệ") : KetQuaThaoTac.Validate(ValidateSchedule)
        };
    }

    internal static KetQuaApDungLich Commit(IClinicData data,int account,PhuongAnLich preview,params ScheduleMode[] allowed)
    {
        var r=preview.Request;
        if (!allowed.Contains(r.Mode)) throw new InvalidOperationException("Phương án không thuộc thao tác đang xác nhận.");
        var replay=new LichLamViec(data).timKetQuaYeuCau(new TaiKhoan {maTaiKhoan=account}, r.RequestId.ToString("D"));
        if (replay!=null) { replay.KiemTraYeuCau(r); return replay; }
        var plan=r.Mode is ScheduleMode.Recurring or ScheduleMode.Supplement ? Create(data,r,Expand(r)) : Adjust(data,r);
        var current=plan.Preview();
        if (r.Mode==ScheduleMode.Close) current.CheckHistory(LichHen.layLichDangChiemTrongPhamVi(new(current)));
        else
        {
            LichLamViec.kiemTraPhamViTrangThaiVaChongLan(current).KiemTra();
            current.CheckHistory(LichHen.xacDinhLichBiAnhHuong(current));
        }
        if (current.Stamp!=preview.Stamp) throw new InvalidOperationException("Lịch đã thay đổi. Vui lòng lập lại phương án.");
        var result=plan.Apply();
        RequestJournal.Save(data,account,"LICHLAMVIEC","LichLamViec",result.Id,r.RequestId,JsonSerializer.Serialize(result));
        return result;
    }

    private KetQuaApDungLich Apply()
    {
        int? rule=null;
        if (request.Mode==ScheduleMode.Extend)
        {
            oldRule!.giaHan(request.End);
            SaveRule(oldRule);
            rule=oldRule.maQuyTac;
        }
        if (request.Mode is ScheduleMode.Recurring or ScheduleMode.ReplaceRule)
        {
            if (oldRule!=null)
            {
                if (oldRule.tuNgay==request.Start) oldRule.ngungApDung(); else oldRule.denNgay=request.Start.AddDays(-1);
                SaveRule(oldRule);
            }
            rule=data.Query("AddRule",("doctor",request.Doctor),("start",request.Start),("end",request.End)).Rows[0].Field<int>("MaQuyTac");
            var model=new QuyTacLich {maQuyTac=rule.Value};
            foreach (var (iso,code) in NewPatterns())
            {
                var pattern=new MauLapTuan {thuTrongTuan=iso,maCa=code};
                model.themMauLap(pattern);
                data.Query("AddPattern",("rule",pattern.maQuyTac),("weekday",iso),("shift",code));
            }
        }
        var modified=relink.ToHashSet();
        if (request.ShiftId!=0 && request.Mode is ScheduleMode.Close or ScheduleMode.Reopen or ScheduleMode.Move) modified.Add(request.ShiftId);
        int result=rule??request.ShiftId;
        foreach (int id in removals) data.Query("RemoveShift",("shiftId",id));
        foreach (int id in relink) data.Query("RelinkShift",("shiftId",id),("rule",rule));
        foreach (var add in additions)
        {
            int id=data.Query("AddShift",("doctor",request.Doctor),("day",add.Day),("shift",add.Shift),("from",add.Start),("until",add.End),("rule",rule)).Rows[0].Field<int>("MaCaNgay");
            modified.Add(id);
            if (result==0) result=id;
            var shift=new CaTheoNgay {maCaNgay=id,batDau=add.Start,ketThuc=add.End};
            for (var t=add.Start;t<add.End;t=t.AddMinutes(20))
            {
                var slot=new KhungGio {batDau=t,ketThuc=t.AddMinutes(20),dangMo=true};
                shift.themKhungGio(slot);
                data.Query("AddSlot",("shiftId",slot.maCaNgay),("from",slot.batDau),("until",slot.ketThuc),("open",slot.dangMo));
            }
        }
        if (movement!=null)
            data.Query("MoveShift",("shiftId",request.ShiftId),("shift",movement.Shift),("from",movement.Start),("until",movement.End),
                ("minutes",(int)(movement.Start-targets[0].Field<DateTime>("CaBatDau")).TotalMinutes));
        if (request.Mode is ScheduleMode.Close or ScheduleMode.Reopen)
        {
            bool opening=request.Mode==ScheduleMode.Reopen;
            var shift=new CaTheoNgay {maCaNgay=request.ShiftId,dangMo=targets[0].Field<bool>("CaMo")};
            shift.danhDauChinhRieng();
            if (request.SlotId==null) { if (opening) shift.moLai(); else shift.dong(); }
            data.Query("ShiftState",("shiftId",shift.maCaNgay),("open",shift.dangMo),("edited",shift.daChinhRieng));
            foreach (var row in targets)
            {
                var slot=new KhungGio {maKhungGio=row.Field<int>("MaKhungGio")};
                if (opening) slot.moLai(); else slot.dong();
                data.Query("SlotState",("slot",slot.maKhungGio),("open",slot.dangMo));
            }
        }
        var rows=data.Query("ScheduleRows",("doctor",request.Doctor),("start",rangeStart),("end",rangeEnd));
        var saved=CaVaKhung.Read(rows.AsEnumerable().Where(row=>modified.Contains((int)row["MaCaNgay"])),request.Doctor);
        return new(result,request,rule,saved,removals.ToArray());
    }

    private void SaveRule(QuyTacLich rule) => data.Query("EndRule",("rule",rule.maQuyTac),("end",rule.denNgay),("active",rule.dangApDung));
}
