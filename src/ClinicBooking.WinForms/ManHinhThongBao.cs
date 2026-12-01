using System.Data;
using ClinicBooking.Application;

namespace ClinicBooking.WinForms;

internal sealed class ManHinhThongBao : ClinicPage
{
    internal ManHinhThongBao(ClinicContext context) : base("Thông báo")
    {
        var controller=new DieuKhienThongBao(context);
        var from=Field("Từ ngày",new DateTimePicker {Name="from",Format=DateTimePickerFormat.Short,ShowCheckBox=true,Checked=false,Width=120});
        var until=Field("Đến ngày",new DateTimePicker {Name="until",Format=DateTimePickerFormat.Short,ShowCheckBox=true,Checked=false,Width=120});
        async Task LoadNotices()
        {
            DateOnly? start=from.Checked ? DateOnly.FromDateTime(from.Value) : null;
            DateOnly? end=until.Checked ? DateOnly.FromDateTime(until.Value) : null;
            var rows=await Task.Run(()=>controller.xemDanhSachThongBao(start,end));
            foreach(DataRow r in rows.Rows) r["ThoiDiemTao"]=r.Field<DateTime>("ThoiDiemTao").AddHours(7);
            ShowRows(rows,"Chưa có thông báo.");
        }
        Shown+=async (_,_)=>await Run(LoadNotices);
        Action("refresh","Tải lại",LoadNotices);
        async Task Open(bool related)
        {
            int id=Selected().Field<int>("MaThongBao");
            var r=await Task.Run(()=>controller.xemThongBao(id));
            Status.Text=$"{r.ThoiDiemTao.AddHours(7):dd/MM/yyyy HH:mm} · {r.NoiDung}";
            if (related)
            {
                var a=await Task.Run(()=>new DieuKhienLichHen(context).xemChiTiet(r.MaLichHen));
                Status.Text+=$" · Lịch hiện tại #{a.Id}: {a.Status}, {a.Doctor}, {a.Slot.batDau.AddHours(7):dd/MM/yyyy HH:mm}.";
            }
        }
        Action("details","Đọc thông báo",()=>Open(false));
        Action("related","Mở lịch liên quan",()=>Open(true));
    }
}
