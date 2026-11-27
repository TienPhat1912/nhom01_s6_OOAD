using ClinicBooking.Application;
using ClinicBooking.Domain;

namespace ClinicBooking.WinForms;

internal sealed class ManHinhTiepNhan : EntryForm
{
    internal ManHinhTiepNhan(ClinicContext context,int id,bool absent) : base(absent?"Ghi nhận Không đến":"Tiếp nhận bệnh nhân")
    {
        var controller=new DieuKhienTiepNhan(context);
        var summary=Add("Thông tin lịch","summary",new Label {AutoSize=true});
        var matched=Add("Đã đối chiếu đúng bệnh nhân và lịch","matched",new CheckBox());
        AppointmentDetails? current=null;
        async Task RefreshVisit()
        {
            current=await Task.Run(()=>absent?controller.xemLichQuaGio(id):controller.xemLichTiepNhan(id));
            var a=current;
            summary.Text=$"Lịch #{id} · BN #{a.Patient} {a.PatientName}\n{a.Doctor}\n{a.Slot.batDau.AddHours(7):dd/MM/yyyy HH:mm} – {a.Slot.ketThuc.AddHours(7):HH:mm}\n{a.Status}";
        }
        Shown+=async (_,_)=>await Execute(RefreshVisit);
        Command(absent?"Xác nhận Không đến":"Xác nhận đến khám","apply",async ()=>
        {
            var a=current??throw new InvalidOperationException("Chưa tải được lịch.");
            bool ok=matched.Checked;
            if (absent && (!ok || !Confirm(summary.Text+"\nGhi nhận bệnh nhân không đến?"))) return;
            try {Feedback.Text=await Task.Run(()=>absent?controller.ghiNhanKhongDen(a):controller.xacNhanDenKham(a,ok));}
            finally {await RefreshVisit();}
        });
    }
}
