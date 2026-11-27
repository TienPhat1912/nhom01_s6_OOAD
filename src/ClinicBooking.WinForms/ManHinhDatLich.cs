using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;

namespace ClinicBooking.WinForms;

internal sealed class ManHinhDatLich : ClinicPage
{
    internal ManHinhDatLich(ClinicContext context,bool staff) : base("Đặt lịch khám")
    {
        var controller=new DieuKhienDatLich(context);
        BookingChoice? choice=null;
        int? patient=null;
        var search=Field("Tên, mã hoặc điện thoại",new TextBox {Name="patientSearch",Visible=staff});
        var identity=new Label {Name="patient",AutoSize=true,Margin=new Padding(8)};
        Toolbar.Controls.Add(identity);
        async Task SetPatient(int id)
        {
            var row=await Task.Run(()=>controller.kiemTraBenhNhanDatLich(id));
            patient=id; choice=null;
            identity.Text=$"Bệnh nhân #{id} · {row["HoTen"]}";
            Status.Text="Chọn chuyên khoa, bác sĩ và khung giờ khám.";
        }
        if (staff)
        {
            Action("findPatient","Tra bệnh nhân",async ()=>
            {
                patient=null; choice=null; identity.Text="";
                var term=search.Text;
                ShowRows(await Task.Run(()=>controller.xacDinhBenhNhan(term)),"Không tìm thấy hồ sơ. Hãy kiểm tra lại thông tin.");
            });
            Action("choosePatient","Chọn hồ sơ",()=>SetPatient(Selected().Field<int>("MaBenhNhan")));
        }
        else Shown+=async (_,_)=>await Run(async ()=>
        {
            var row=await Task.Run(controller.layHoSoBenhNhanDangNhap);
            await SetPatient(row.Field<int>("MaBenhNhan"));
        });
        Action("searchSlot","Chọn giờ khám",async ()=>
        {
            if (patient==null) throw new InvalidOperationException("Vui lòng tra cứu và chọn hồ sơ bệnh nhân trước.");
            choice=null;
            var selected=new SlotSelection();
            using var form=new ManHinhChuyenKhoa(context,selected);
            form.ShowDialog(this);
            if (selected.Slot is not int slot) return;
            choice=await Task.Run(()=>controller.xemTomTatDatLich(patient.Value,slot,Guid.NewGuid()));
            Status.Text=$"{choice.PatientName} · BS {choice.Doctor} · {choice.Start.AddHours(7):dd/MM/yyyy HH:mm} – {choice.End.AddHours(7):HH:mm}";
        });
        Action("book","Xác nhận đặt lịch",async ()=>
        {
            if (choice==null) throw new InvalidOperationException("Vui lòng chọn giờ khám trước khi xác nhận.");
            try
            {
                var id=await Task.Run(()=>controller.xacNhanDatLich(choice));
                Status.Text=$"Đã xác nhận lịch #{id} · {choice.PatientName} · BS {choice.Doctor} · {choice.Start.AddHours(7):dd/MM/yyyy HH:mm}";
                choice=null;
            }
            catch (InvalidOperationException) {choice=null; throw;}
        });
    }
}
