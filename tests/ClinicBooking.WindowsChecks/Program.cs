using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using ClinicBooking.Domain;
using Microsoft.Data.SqlClient;

namespace ClinicBooking.WindowsChecks;

internal static partial class Program
{
    private static int result=1;
    private static string scenario="";
    [STAThread]
    static int Main(string[] args)
    {
        Prepare(args.FirstOrDefault()??"M1");
        if (scenario=="load") return Performance.Run().GetAwaiter().GetResult();
        var app=Assembly.Load("ClinicBooking.WinForms");
        app.EntryPoint!.Invoke(null,null);
        return result;
    }

    internal static void Prepare(string selected)
    {
        var cs=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CLINICBOOKING_SQLSERVER"));
        if (!cs.InitialCatalog.StartsWith("ClinicBookingTest",StringComparison.Ordinal))
            throw new InvalidOperationException("Chỉ chạy với database test riêng.");
        scenario=selected;
        System.Windows.Forms.Application.Idle+=Start;
    }

    private static async void Start(object? sender,EventArgs args)
    {
        System.Windows.Forms.Application.Idle-=Start;
        try
        {
            if (scenario=="M1") await M1();
            else if (scenario=="T07") await Profile();
            else if (scenario=="T08") await Catalog();
            else if (scenario=="T09") await Accounts();
            else if (scenario=="T10") await Reception();
            else if (scenario=="T11") await Notices();
            else if (scenario=="Peer") await ObserveAppointment();
            else throw new ArgumentException("Kịch bản không hợp lệ.");
            result=0;
        }
        catch (Exception ex){Console.Error.WriteLine(ex);}
        finally {Environment.Exit(result);}
    }

    private static async Task<T> Wait<T>(Func<T?> find,string label) where T:class
    {
        for(int i=0;i<200;i++)
        {
            if (find() is T value) return value;
            await Task.Delay(50);
        }
        var states=System.Windows.Forms.Application.OpenForms.Cast<Form>().Select(f=>$"{f.Text} {f.Controls.Find("status",true).FirstOrDefault()?.Text}");
        throw new TimeoutException(label+" · "+string.Join(" | ",states));
    }
    private static Task<Form> Page(string name) => Wait(()=>System.Windows.Forms.Application.OpenForms.Cast<Form>()
        .LastOrDefault(f=>f.Visible && f.Enabled && f.GetType().Name==name),name);
    private static T Field<T>(Form f,string name) where T:Control => (T)f.Controls.Find(name,true).Single();
    private static async Task Click(Form f,string id)
    {
        var b=await Wait(()=>Field<Button>(f,id) is {Enabled:true} button?button:null,id);
        if (Environment.GetEnvironmentVariable("CLINICBOOKING_UI_EVIDENCE") is string folder)
        {
            var file=Path.Combine(folder,scenario+"-"+f.GetType().Name+"-"+id+".png");
            using var screenshot=new Bitmap(f.Width,f.Height);
            f.DrawToBitmap(screenshot,new Rectangle(Point.Empty,f.Size));
            screenshot.Save(file,System.Drawing.Imaging.ImageFormat.Png);
        }
        f.BeginInvoke(b.PerformClick);
        await Task.Delay(120);
    }
    private static async Task<string> Status(Form f,string part) => await Wait(()=>
    {
        var text=Field<Label>(f,"status").Text;
        return text.Contains(part)?text:null;
    },part);

    private static async Task Select(Form f,Func<DataRow,bool> predicate,string grid="results")
    {
        var table=Field<DataGridView>(f,grid);
        var row=await Wait(()=>table.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>r.DataBoundItem is DataRowView v && predicate(v.Row)),f.Text+" chọn dòng");
        table.CurrentCell=row.Cells[0];
        table.ClearSelection(); row.Selected=true;
    }
    private static async Task<Form> Login(string user)
    {
        var f=await Page("ManHinhDangNhap");
        Field<TextBox>(f,"username").Text=user;
        Field<TextBox>(f,"password").Text=Environment.GetEnvironmentVariable("CLINICBOOKING_DEMO_PASSWORD");
        await Click(f,"submit");
        return await Page("MainForm");
    }
    private static async Task Logout(Form child,Form main)
    {
        child.Close(); await Click(main,"logout"); await Page("ManHinhDangNhap");
    }
    private static async Task Confirm()
    {
        var f=await Page("ScheduleConfirmation");
        await Click(f,"confirm");
    }

    private static async Task<int> Book(string user,string doctor,int offset,int slot)
    {
        var main=await Login(user);
        await Click(main,"booking");
        var book=await Page("ManHinhDatLich");
        if (user=="nhanvien")
        {
            Field<TextBox>(book,"patientSearch").Text="Bình";
            await Click(book,"findPatient"); await Select(book,_=>true); await Click(book,"choosePatient");
        }
        await Status(book,"Chọn chuyên khoa");
        await Click(book,"searchSlot");
        var specialties=await Page("ManHinhChuyenKhoa");
        await Select(specialties,r=>(string)r["MaChuyenKhoa"]=="NOI"); await Click(specialties,"select");
        await PickSlot(doctor,offset,slot);
        await Status(book,"BS "); await Click(book,"book");
        var text=await Status(book,"Đã xác nhận lịch #");
        int id=int.Parse(Regex.Match(text,@"#(\d+)").Groups[1].Value);
        await Logout(book,main);
        return id;
    }
    private static async Task PickSlot(string doctor,int offset,int index)
    {
        var doctors=await Page("ManHinhTraCuuBacSi");
        await Select(doctors,r=>(string)r["MaBacSi"]==doctor); await Click(doctors,"details");
        var info=await Page("ManHinhThongTinBacSi"); await Click(info,"slots");
        var hours=await Page("ManHinhKhungGio");
        Field<DateTimePicker>(hours,"day").Value=DateTime.UtcNow.AddHours(7).Date.AddDays(offset);
        await Click(hours,"refresh"); await Page("ManHinhKhungGio");
        await Select(hours,r=>r.Field<DateTime>("BatDau").TimeOfDay==TimeSpan.FromHours(7)+TimeSpan.FromMinutes(20*index));
        await Click(hours,"chooseSlot");
    }
    private static async Task M1()
    {
        var admin=await Login("admin"); await Click(admin,"schedule");
        var calendar=await Page("ManHinhLichLamViec");
        var future=DateTime.UtcNow.AddHours(7).Date.AddDays(3);
        await Wait(()=>Field<DataGridView>(calendar,"results").DataSource as DataTable,"Tải lịch ban đầu");
        await Click(calendar,"preview"); await Confirm(); await Status(calendar,"Đã lưu");
        var list=Field<DataGridView>(calendar,"results");
        if(list.Rows.Count!=24) throw new InvalidOperationException("Thiếu 24 khung.");
        var mode=Field<ComboBox>(calendar,"mode");
        var whole=Field<CheckBox>(calendar,"whole"); whole.Checked=false;
        Field<TextBox>(calendar,"reason").Text="Kiểm thử đóng/mở";
        await Select(calendar,_=>true);
        mode.SelectedValue=ScheduleMode.Close; await Click(calendar,"preview"); await Confirm(); await Status(calendar,"Đã lưu");
        await Select(calendar,r=>!r.Field<bool>("DangMo"));
        mode.SelectedValue=ScheduleMode.Reopen; await Click(calendar,"preview"); await Confirm(); await Status(calendar,"Đã lưu");
        Console.WriteLine("Windows UC09/10/11/12: tạo 2 ca, đóng và mở lại một khung.");
        await Logout(calendar,admin);

        int id=await Book("benhnhan1","BS-DEMO-B",3,0);
        int other=await Book("nhanvien","BS-DEMO-A",2,2);
        Console.WriteLine($"Windows UC13/14: tự đặt #{id}, nhân viên đặt hộ #{other}.");
        admin=await Login("admin"); await Click(admin,"schedule"); calendar=await Page("ManHinhLichLamViec");
        Field<ComboBox>(calendar,"mode").SelectedValue=ScheduleMode.Close; Field<CheckBox>(calendar,"whole").Checked=false;
        Field<TextBox>(calendar,"reason").Text="Thử xung đột";
        await Select(calendar,r=>r.Field<DateTime>("BatDau")==future.AddHours(7));
        await Click(calendar,"preview"); await Status(calendar,"lịch đã xác nhận"); await Logout(calendar,admin);

        var staff=await Login("nhanvien"); await Click(staff,"reception"); var visits=await Page("ManHinhTraCuuLichHen");
        Field<TextBox>(visits,"term").Text=id.ToString();await Click(visits,"refresh");await Select(visits,r=>(int)r["MaLichHen"]==id);
        await Click(visits,"details"); await Status(visits,"Có thể đổi/hủy");
        Field<TextBox>(visits,"reason").Text="Bệnh nhân đề nghị"; await Click(visits,"move");
        await PickSlot("BS-DEMO-A",2,3); await Confirm(); await Status(visits,"Đã đổi lịch");
        await Select(visits,r=>(int)r["MaLichHen"]==id); await Click(visits,"cancel"); await Confirm(); await Status(visits,"Đã hủy lịch");
        await Logout(visits,staff);
        var patient=await Login("benhnhan1");await Click(patient,"appointments");
        var mine=await Page("ManHinhLichHen");
        await Select(mine,r=>(int)r["MaLichHen"]==id && (string)r["TrangThai"]=="Đã hủy");await Logout(mine,patient);
        admin=await Login("admin");await Click(admin,"schedule");calendar=await Page("ManHinhLichLamViec");
        Field<ComboBox>(calendar,"mode").SelectedValue=ScheduleMode.Close;Field<CheckBox>(calendar,"whole").Checked=false;
        Field<TextBox>(calendar,"reason").Text="Đã xử lý lịch bị ảnh hưởng";
        await Select(calendar,r=>r.Field<DateTime>("BatDau")==future.AddHours(7));await Click(calendar,"preview");await Confirm();await Status(calendar,"Đã lưu");
        Console.WriteLine("Windows UC15/16/17/18: chặn đóng, đổi rồi hủy, đọc lại lịch, đóng được khung đã giải phóng.");
    }
}
