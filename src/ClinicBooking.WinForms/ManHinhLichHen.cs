using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;

namespace ClinicBooking.WinForms;

internal class ManHinhLichHen : ClinicPage
{
    internal ManHinhLichHen(ClinicContext context,string role,bool reception=false) : base(reception?"Tra cứu lịch hẹn":"Lịch hẹn")
    {
        var controller=new DieuKhienLichHen(context);
        var today=DateTime.UtcNow.AddHours(7).Date;
        var from=Field("Từ",new DateTimePicker {Name="start",Format=DateTimePickerFormat.Short,Value=today.AddDays(-7),Width=105});
        var until=Field("Đến",new DateTimePicker {Name="end",Format=DateTimePickerFormat.Short,Value=today.AddMonths(2),Width=105});
        var status=Field("Trạng thái",new ComboBox {Name="filter",DropDownStyle=ComboBoxStyle.DropDownList});
        status.Items.AddRange(["Tất cả","Đã xác nhận","Đã hủy","Đã tiếp nhận","Không đến"]); status.SelectedIndex=0;
        var term=reception?Field("Mã lịch, tên, điện thoại",new TextBox {Name="term"}):null;
        var reason=role=="BS"?null:Field("Lý do",new TextBox {Name="reason"});
        async Task LoadRows()
        {
            var start=DateOnly.FromDateTime(from.Value); var end=DateOnly.FromDateTime(until.Value);
            var filter=status.SelectedIndex==0?"":status.Text;
            var keyword=term?.Text??"";
            var rows=await Task.Run(()=>reception?controller.traCuuLichHen(start,end,keyword):controller.xemDanhSachLichHen(start,end,filter));
            if (reception && filter!="") rows=rows.AsEnumerable().Where(r=>r.Field<string>("TrangThai")==filter).Aggregate(rows.Clone(),(t,r)=>{t.ImportRow(r);return t;});
            foreach (DataRow row in rows.Rows)
            {
                row["BatDau"]=row.Field<DateTime>("BatDau").AddHours(7);
                row["KetThuc"]=row.Field<DateTime>("KetThuc").AddHours(7);
            }
            ShowRows(rows,"Không tìm thấy lịch phù hợp.");
        }
        Shown+=async (_,_)=>await Run(LoadRows);
        Action("refresh","Tra cứu",LoadRows);
        Action("details","Chi tiết",async ()=>
        {
            int id=Selected().Field<int>("MaLichHen");
            var a=await Task.Run(()=>reception?controller.xemLichDaChon(id):controller.xemChiTiet(id));
            Status.Text=$"#{id} · {a.PatientName} · {a.Doctor} · {a.Slot.batDau.AddHours(7):dd/MM HH:mm} · {a.Status} · {(a.CanChange?"Có thể đổi/hủy":"Chỉ xem")}";
        });
        if (role=="BS") return;
        if (reception)
        {
            async Task Receive(bool absent)
            {
                using var visit=new ManHinhTiepNhan(context,Selected().Field<int>("MaLichHen"),absent);
                visit.ShowDialog(this);
                await LoadRows();
            }
            Action("arrive","Tiếp nhận",()=>Receive(false));
            Action("absent","Không đến",()=>Receive(true));
        }

        async Task Change(bool cancel)
        {
            int id=Selected().Field<int>("MaLichHen");
            var a=await Task.Run(()=>cancel?controller.moHuyLich(id):controller.moDoiLich(id));
            if (cancel && a.Status=="Đã hủy") {Status.Text=$"Lịch #{id} đã hủy."; return;}
            var note=reason!.Text;
            var key=Guid.NewGuid();
            ChangeChoice choice;
            if (cancel) choice=await Task.Run(()=>controller.deXuatHuyLich(id,note,key));
            else
            {
                var picked=new SlotSelection();
                using var search=new ManHinhTraCuuBacSi(context,selection:picked);
                search.ShowDialog(this);
                if (picked.Slot is not int slot) return;
                choice=await Task.Run(()=>controller.deXuatDoiLich(id,slot,note,key));
            }
            a=choice.Original;
            var original=$"Lịch #{id} · {a.PatientName} · {a.Doctor} · {a.Slot.batDau.AddHours(7):dd/MM/yyyy HH:mm}";
            using var dialog=new ScheduleConfirmation(original+Environment.NewLine+(cancel?"Hủy lịch hẹn":$"Giờ mới {choice.NewStart?.AddHours(7):dd/MM/yyyy HH:mm}")+Environment.NewLine+note);
            dialog.Text=cancel?"Xác nhận hủy lịch":"Xác nhận đổi lịch";
            if (dialog.ShowDialog(this)!=DialogResult.OK) return;
            try
            {
                await Task.Run(()=>cancel?controller.xacNhanHuyLich(choice):controller.xacNhanDoiLich(choice));
                await LoadRows();
                Status.Text=cancel?$"Đã hủy lịch #{id}.":$"Đã đổi lịch #{id}.";
            }
            catch (InvalidOperationException) {await LoadRows();throw;}
        }
        var move=Action("move","Đổi lịch",()=>Change(false));
        var cancel=Action("cancel","Hủy lịch",()=>Change(true));
        void UpdateActions()
        {
            bool allowed=false;
            if (Grid.SelectedRows.Count==1 && Grid.SelectedRows[0].DataBoundItem is DataRowView row)
            {
                var slot=new KhungGio {batDau=row.Row.Field<DateTime>("BatDau").AddHours(-7)};
                var visit=new LichHen(slot) {trangThai=AppointmentStatus.Parse(row.Row.Field<string>("TrangThai")!)};
                allowed=visit.coTheDoiHuy(DateTime.UtcNow,role=="NV");
            }
            move.Enabled=cancel.Enabled=allowed;
        }
        Grid.SelectionChanged+=(_,_)=>UpdateActions();
        UpdateActions();
    }
}

internal sealed class ManHinhTraCuuLichHen(ClinicContext context) : ManHinhLichHen(context,"NV",true);
