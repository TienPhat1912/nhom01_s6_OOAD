using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;

namespace ClinicBooking.WinForms;

internal sealed class ManHinhLichLamViec : ClinicPage
{
    internal ManHinhLichLamViec(ClinicContext context,bool admin) : base("Quản lý lịch làm việc của bác sĩ")
    {
        var controller=new DieuKhienLichLamViec(context);
        var doctor=Field("Mã bác sĩ",new TextBox {Name="doctor",Text=admin?"BS-DEMO-B":"",ReadOnly=!admin});
        var start=Field("Từ ngày",Calendar("start",3));
        var end=Field("Đến ngày",Calendar("end",10));
        var rules=new DataGridView {Name="rules",Dock=DockStyle.Bottom,Height=105,ReadOnly=true,AllowUserToAddRows=false};
        Controls.Add(rules);
        rules.BringToFront();
        Grid.BringToFront();

        async Task RefreshSchedule()
        {
            var id=doctor.Text.Trim();
            var from=DateOnly.FromDateTime(start.Value);
            var until=DateOnly.FromDateTime(end.Value);
            var schedule=await Task.Run(()=>controller.xemLichLamViec(id,from,until));
            rules.DataSource=schedule.Rules;
            Display(schedule);
        }
        void Display(ScheduleView schedule)
        {
            var rows=schedule.Slots.Copy();
            foreach (DataRow row in rows.Rows)
            foreach (var col in new[]{"BatDau","KetThuc","CaBatDau","CaKetThuc"}) row[col]=row.Field<DateTime>(col).AddHours(7);
            ShowRows(rows,schedule.EmptyText);
        }
        Action("refresh","Xem lịch",RefreshSchedule);
        Shown+=async (_,_)=>await Run(RefreshSchedule);
        if (!admin) return;

        var modes=new Dictionary<ScheduleMode,string>
        {
            [ScheduleMode.Recurring]="Tạo định kỳ",[ScheduleMode.Supplement]="Bổ sung ca",
            [ScheduleMode.ReplaceRule]="Sửa định kỳ",[ScheduleMode.Extend]="Gia hạn",
            [ScheduleMode.Move]="Chuyển ca một ngày",[ScheduleMode.Reopen]="Mở lại",[ScheduleMode.Close]="Đóng"
        };
        var mode=Field("Thao tác",new ComboBox {Name="mode",DropDownStyle=ComboBoxStyle.DropDownList,
            DataSource=modes.ToList(),DisplayMember="Value",ValueMember="Key"});
        var shift=Field("Ca mới",new ComboBox { Name="shift",DropDownStyle=ComboBoxStyle.DropDownList });
        shift.Items.AddRange(["SANG","CHIEU","Cả hai"]); shift.SelectedIndex=0;
        var days=Field("Thứ áp dụng",new CheckedListBox {Name="weekdays",Height=57,Width=88,CheckOnClick=true});
        days.Items.AddRange(["Thứ hai","Thứ ba","Thứ tư","Thứ năm","Thứ sáu","Thứ bảy","Chủ nhật"]);
        days.SetItemChecked(((int)start.Value.DayOfWeek+6)%7,true);
        var rule=Field("Mã quy tắc",new NumericUpDown {Name="rule",Maximum=int.MaxValue,Width=60});
        rules.CellClick+=(_,e)=> { if(e.RowIndex>=0) rule.Value=Convert.ToInt32(rules.Rows[e.RowIndex].Cells["MaQuyTac"].Value); };
        var whole=new CheckBox {Name="whole",Text="Toàn ca",Checked=true,AutoSize=true};
        Toolbar.Controls.Add(whole);
        var reason=Field("Lý do",new TextBox {Name="reason",Width=175});
        Action("preview","Xem phương án",async ()=>
        {
            var type=(ScheduleMode)mode.SelectedValue!;
            var mask=days.CheckedIndices.Cast<int>().Aggregate(0,(m,i)=>m | (1<<i));
            var selected=type is ScheduleMode.Move or ScheduleMode.Reopen or ScheduleMode.Close ? Selected() : null;
            var from=selected==null ? DateOnly.FromDateTime(start.Value) : DateOnly.FromDateTime(selected.Field<DateTime>("NgayLamViec"));
            var r=new ScheduleRequest(doctor.Text.Trim(),type,from,DateOnly.FromDateTime(end.Value),shift.SelectedIndex==1?"CHIEU":"SANG",
                mask,(int)rule.Value,selected?.Field<int>("MaCaNgay")??0,whole.Checked?null:selected?.Field<int>("MaKhungGio"),
                reason.Text.Trim(),Guid.NewGuid(),shift.SelectedIndex==2);
            var proposal=await Task.Run(()=>
            {
                if (type is ScheduleMode.Recurring or ScheduleMode.Supplement) return controller.deXuatTaoLich(r);
                if (type==ScheduleMode.Close)
                {
                    controller.xemCaVaKhungGioTheoNgay(r.Doctor,from);
                    return controller.deNghiDong(r);
                }
                controller.xemLichCanDieuChinh(r.Doctor,from,r.End<from?from:r.End);
                return controller.deXuatDieuChinh(r);
            });
            using var confirm=new ScheduleConfirmation(proposal.Description);
            if (confirm.ShowDialog(this)!=DialogResult.OK) { Status.Text="Đã dừng. Lịch hiện tại được giữ nguyên."; return; }
            try
            {
                var id=await Task.Run(()=>type switch
                {
                    ScheduleMode.Recurring or ScheduleMode.Supplement=>controller.xacNhanTaoLich(proposal),
                    ScheduleMode.Close=>controller.xacNhanDongKhungGio(proposal),
                    _=>controller.xacNhanDieuChinh(proposal)
                });
                await RefreshSchedule();
                Status.Text=$"Đã lưu phương án · mã {id}.";
            }
            catch (InvalidOperationException) { await RefreshSchedule(); throw; }
        });
        static DateTimePicker Calendar(string name,int days) => new() {Name=name,Format=DateTimePickerFormat.Custom,
            CustomFormat="dd/MM/yyyy",Width=115,Value=DateTime.UtcNow.AddHours(7).Date.AddDays(days)};
    }
}

internal sealed class ScheduleConfirmation : Form
{
    internal ScheduleConfirmation(string description)
    {
        Text="Xác nhận phương án lịch làm việc"; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(600,400);
        var details=new TextBox {Name="proposal",Text=description,Dock=DockStyle.Fill,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical};
        var bar=new FlowLayoutPanel {Dock=DockStyle.Bottom,AutoSize=true};
        var cancel=new Button {Text="Quay lại",DialogResult=DialogResult.Cancel,AutoSize=true};
        var save=new Button {Name="confirm",Text="Xác nhận lưu",DialogResult=DialogResult.OK,AutoSize=true};
        bar.Controls.AddRange([cancel,save]); Controls.Add(details); Controls.Add(bar); CancelButton=cancel;
    }
}
