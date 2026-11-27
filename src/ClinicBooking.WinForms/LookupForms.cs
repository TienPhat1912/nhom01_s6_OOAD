using System.Data;
using ClinicBooking.Application;

namespace ClinicBooking.WinForms;

internal sealed class ManHinhChuyenKhoa : ClinicPage
{
    internal ManHinhChuyenKhoa(ClinicContext context,SlotSelection? selection=null) : base("Tra cứu chuyên khoa")
    {
        var controller=new DieuKhienChuyenKhoa(context);
        var term=Field("Tên hoặc mã",new TextBox {Name="term"});
        async Task LoadRows(bool initial)
        {
            var search=term.Text;
            ShowRows(await Task.Run(()=>initial ? controller.moTraCuu() : controller.traCuu(search)),"Không có chuyên khoa phù hợp. Hãy đổi tiêu chí.");
        }
        Shown+=async (_,_)=>await Run(()=>LoadRows(true));
        Action("search","Tìm chuyên khoa",()=>LoadRows(false));
        Action("select","Chọn chuyên khoa",async ()=>
        {
            var id=Selected().Field<string>("MaChuyenKhoa")!;
            string selected;
            try { selected=await Task.Run(()=>controller.chonChuyenKhoa(id)); }
            catch (InvalidOperationException) { await LoadRows(false); throw; }
            using var form=new ManHinhTraCuuBacSi(context,selected,selection);
            form.ShowDialog(this);
            if (selection?.Slot!=null) Close();
        });
    }
}

internal sealed class ManHinhTraCuuBacSi : ClinicPage
{
    internal ManHinhTraCuuBacSi(ClinicContext context,string initial="",SlotSelection? selection=null) : base("Tra cứu bác sĩ")
    {
        var controller=new DieuKhienTraCuuBacSi(context);
        var specialty=Field("Chuyên khoa",new ComboBox {Name="specialty",DropDownStyle=ComboBoxStyle.DropDownList,Width=180});
        var term=Field("Tên hoặc mã",new TextBox {Name="term"});
        async Task Search()
        {
            var key=Convert.ToString(specialty.SelectedValue)??"";
            var search=term.Text;
            ShowRows(await Task.Run(()=>controller.timBacSi(key,search)),"Không có bác sĩ phù hợp. Hãy đổi chuyên khoa hoặc tên.");
        }
        Shown+=async (_,_)=>await Run(async ()=>
        {
            var result=await Task.Run(controller.moTraCuu);
            var all=result.Specialties.NewRow();
            all["MaChuyenKhoa"]=""; all["TenChuyenKhoa"]="Tất cả";
            result.Specialties.Rows.InsertAt(all,0);
            specialty.DisplayMember="TenChuyenKhoa"; specialty.ValueMember="MaChuyenKhoa"; specialty.DataSource=result.Specialties;
            specialty.SelectedValue=initial;
            if (initial.Length==0) ShowRows(result.Doctors,"Chưa có bác sĩ đang hoạt động."); else await Search();
        });
        Action("search","Tìm bác sĩ",Search);
        Action("details","Xem bác sĩ",async ()=>
        {
            var id=Selected().Field<string>("MaBacSi")!;
            string doctor;
            try { doctor=await Task.Run(()=>controller.chonBacSi(id)); }
            catch (InvalidOperationException) { await Search(); throw; }
            using var form=new ManHinhThongTinBacSi(context,doctor,selection);
            form.ShowDialog(this);
            if (selection?.Slot!=null) Close();
        });
    }
}

internal sealed class ManHinhThongTinBacSi : ClinicPage
{
    internal ManHinhThongTinBacSi(ClinicContext context,string doctor,SlotSelection? selection=null) : base("Thông tin bác sĩ")
    {
        Grid.Visible=false;
        var description=new Label { Dock=DockStyle.Fill,Padding=new Padding(24),Font=new Font(Font.FontFamily,14) };
        Controls.Add(description);
        description.BringToFront();
        var controller=new DieuKhienTraCuuBacSi(context);
        var slots=Action("slots","Xem khung giờ",()=>
        {
            using var form=new ManHinhKhungGio(context,doctor,selection);
            form.ShowDialog(this);
            if (selection?.Slot!=null) Close();
            return Task.CompletedTask;
        });
        slots.Enabled=false;
        Shown+=async (_,_)=>await Run(async ()=>
        {
            description.Text=await Task.Run(()=>controller.xemThongTinBacSi(doctor));
            slots.Enabled=true;
        });
    }
}

internal sealed partial class ManHinhKhungGio : ClinicPage
{
    internal ManHinhKhungGio(ClinicContext context,string doctor,SlotSelection? selection=null) : base($"Khung giờ trống · {doctor}")
    {
        var controller=new DieuKhienKhungGio(context);
        var date=Field("Ngày khám",new DateTimePicker { Name="day",Format=DateTimePickerFormat.Short,Value=DateTime.UtcNow.AddHours(7).Date.AddDays(2) });
        async Task Search()
        {
            var day=DateOnly.FromDateTime(date.Value);
            ShowRows(await Task.Run(()=>controller.xemKhungGio(doctor,day)),"Không có khung trống. Hãy chọn ngày hoặc bác sĩ khác.");
        }
        Action("refresh","Xem giờ trống",Search);
        if (selection!=null) Action("chooseSlot","Chọn giờ này",()=>
        {
            selection.Slot=Selected().Field<int>("MaKhungGio");
            Close();
            return Task.CompletedTask;
        });
        Shown+=async (_,_)=>await Run(Search);
    }
}

internal sealed class SlotSelection
{
    internal int? Slot;
}
