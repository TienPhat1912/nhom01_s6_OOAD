using System.Data;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed partial class DieuKhienChuyenKhoa(ClinicContext context)
{
    public DataTable moTraCuu() => context.Read((data,_)=>ChuyenKhoa.layChuyenKhoaHoatDong(data),"BN","NV");
    public DataTable traCuu(string term) => context.Read((data,_)=>ChuyenKhoa.timChuyenKhoaHoatDong(data,term),"BN","NV");
    public string chonChuyenKhoa(string id) => context.Read((data,_) =>
    {
        if (!ChuyenKhoa.kiemTraTrangThaiHienTai(data,id))
            throw new InvalidOperationException("Chuyên khoa vừa ngừng hoạt động. Hãy tải lại danh sách.");
        return ghiNhanLuaChonChuyenKhoa(id);
    },"BN","NV");

    private static string ghiNhanLuaChonChuyenKhoa(string id) => id;
}

public sealed class DieuKhienTraCuuBacSi(ClinicContext context)
{
    public (DataTable Specialties, DataTable Doctors) moTraCuu() => context.Read((data,_)=>
        (ChuyenKhoa.layChuyenKhoaHoatDong(data),BacSi.layBacSiHoatDong(data)),"BN","NV");
    public DataTable timBacSi(string specialty,string term) =>
        context.Read((data,_)=>BacSi.timBacSiTheoChuyenKhoa(data,specialty,term),"BN","NV");
    public string chonBacSi(string id) => context.Read((data,_)=>
    {
        var row=BacSi.layTrangThaiHienTai(data,id);
        if (row==null || !row.Field<bool>("DangHoatDong") || !ChuyenKhoa.kiemTraHoatDong(data,row.Field<string>("MaChuyenKhoa")!))
            throw new InvalidOperationException("Bác sĩ hoặc chuyên khoa vừa ngừng hoạt động. Hãy chọn lại.");
        return ghiNhanLuaChonBacSi(row);
    },"BN","NV");
    private static string ghiNhanLuaChonBacSi(DataRow row) => row.Field<string>("MaBacSi")!;

    public string xemThongTinBacSi(string id) => context.Read((data,_)=>
    {
        var doctor=BacSi.layThongTinCongKhai(data,id);
        if (doctor==null || !doctor.Field<bool>("DangHoatDong")) throw new InvalidOperationException("Bác sĩ không còn khả dụng.");
        var specialty=ChuyenKhoa.layThongTinChuyenKhoa(data,doctor.Field<string>("MaChuyenKhoa")!);
        if (specialty==null || !specialty.Field<bool>("DangHoatDong")) throw new InvalidOperationException("Chuyên khoa không còn khả dụng.");
        var name=doctor.Field<string>("HoTen")!;
        var department=specialty.Field<string>("TenChuyenKhoa")!;
        var introduction=doctor.Field<string>("GioiThieu");
        return string.IsNullOrWhiteSpace(introduction) ? chiLayThongTinDaCongBo(name,department) : tongHopThongTinCongKhai(name,department,introduction);
    },"BN","NV");
    private static string chiLayThongTinDaCongBo(string name,string department) => $"{name} · {department}";
    private static string tongHopThongTinCongKhai(string name,string department,string text) => $"{name} · {department}\n{text}";
}

public sealed class DieuKhienKhungGio(ClinicContext context)
{
    public DataTable xemKhungGio(string doctor,DateOnly day) => context.Read((data,_)=>
    {
        var slots=LichLamViec.layCaVaTrangThaiTheoNgay(data,doctor,day);
        var occupied=LichHen.layLichHenConHieuLuc(data,doctor,day);
        return locKhungTrongDangMoChuaBatDau(slots,occupied,data.UtcNow);
    },"BN","NV");

    private static DataTable locKhungTrongDangMoChuaBatDau(DataTable slots,HashSet<int> occupied,DateTime now)
    {
        var result=new DataTable();
        result.Columns.Add("MaKhungGio",typeof(int));
        result.Columns.Add("Ca",typeof(string));
        result.Columns.Add("BatDau",typeof(DateTime));
        result.Columns.Add("KetThuc",typeof(DateTime));
        foreach (DataRow row in slots.Rows)
        {
            var slot=new KhungGio { maKhungGio=row.Field<int>("MaKhungGio"),batDau=row.Field<DateTime>("BatDau"),ketThuc=row.Field<DateTime>("KetThuc") };
            if (slot.chuaBatDau(now) && row.Field<bool>("DangMo") && row.Field<bool>("CaMo") &&
                row.Field<bool>("BacSiMo") && row.Field<bool>("KhoaMo") && !occupied.Contains(slot.maKhungGio) &&
                slot.batDau>=row.Field<DateTime>("CaBatDau") && slot.ketThuc<=row.Field<DateTime>("CaKetThuc"))
                result.Rows.Add(slot.maKhungGio,row["MaCa"],slot.batDau.AddHours(7),slot.ketThuc.AddHours(7));
        }
        return result;
    }
}
