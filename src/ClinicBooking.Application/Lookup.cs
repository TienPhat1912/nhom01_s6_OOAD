using System.Data;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed partial class DieuKhienChuyenKhoa(ClinicContext context)
{
    public DataTable moTraCuu() => context.Read((data,_)=>new ChuyenKhoa(data).layChuyenKhoaHoatDong().Table,"BN","NV");
    public DataTable traCuu(string term) => context.Read((data,_)=>new ChuyenKhoa(data).timChuyenKhoaHoatDong(term).Table,"BN","NV");
    public string chonChuyenKhoa(string id) => context.Read((data,_) =>
    {
        if (!new ChuyenKhoa(data).kiemTraTrangThaiHienTai(new ChuyenKhoa {maChuyenKhoa=id}))
            throw new InvalidOperationException("Chuyên khoa vừa ngừng hoạt động. Hãy tải lại danh sách.");
        return ghiNhanLuaChonChuyenKhoa(id);
    },"BN","NV");

    private static string ghiNhanLuaChonChuyenKhoa(string id) => id;
}

public sealed class DieuKhienTraCuuBacSi(ClinicContext context)
{
    public (DataTable Specialties, DataTable Doctors) moTraCuu() => context.Read((data,_)=>
        (new ChuyenKhoa(data).layChuyenKhoaHoatDong().Table,new BacSi(data).layBacSiHoatDong().Table),"BN","NV");
    public DataTable timBacSi(string specialty,string term) =>
        context.Read((data,_)=>new BacSi(data).timBacSiTheoChuyenKhoa(new ChuyenKhoa {maChuyenKhoa=specialty}, term).Table,"BN","NV");
    public string chonBacSi(string id) => context.Read((data,_)=>
    {
        var profile = new BacSi {maBacSi=id};
        var doctors = new BacSi(data);
        var row = doctors.layThongTinCongKhai(profile);
        if (row==null || !doctors.layTrangThaiHienTai(profile) || !new ChuyenKhoa(data).kiemTraHoatDong(new ChuyenKhoa {maChuyenKhoa=row.MaChuyenKhoa}))
            throw new InvalidOperationException("Bác sĩ hoặc chuyên khoa vừa ngừng hoạt động. Hãy chọn lại.");
        return ghiNhanLuaChonBacSi(row);
    },"BN","NV");
    private static string ghiNhanLuaChonBacSi(ThongTinCongKhaiBacSi row) => row.MaBacSi;

    public string xemThongTinBacSi(string id) => context.Read((data,_)=>
    {
        var doctor=new BacSi(data).layThongTinCongKhai(new BacSi {maBacSi=id});
        if (doctor==null || !doctor.DangHoatDong) throw new InvalidOperationException("Bác sĩ không còn khả dụng.");
        var specialty=new ChuyenKhoa(data).layThongTinChuyenKhoa(new ChuyenKhoa {maChuyenKhoa=doctor.MaChuyenKhoa});
        if (specialty==null || !specialty.dangHoatDong) throw new InvalidOperationException("Chuyên khoa không còn khả dụng.");
        var name=doctor.HoTen;
        var department=specialty.tenChuyenKhoa;
        var introduction=doctor.GioiThieu;
        return string.IsNullOrWhiteSpace(introduction) ? chiLayThongTinDaCongBo(name,department) : tongHopThongTinCongKhai(name,department,introduction);
    },"BN","NV");
    private static string chiLayThongTinDaCongBo(string name,string department) => $"{name} · {department}";
    private static string tongHopThongTinCongKhai(string name,string department,string text) => $"{name} · {department}\n{text}";
}

public sealed class DieuKhienKhungGio(ClinicContext context)
{
    public DataTable xemKhungGio(string doctor,DateOnly day) => context.Read((data,_)=>
    {
        var slots=new LichLamViec(data).layCaVaTrangThaiTheoNgay(new BacSi {maBacSi=doctor}, day).Table;
        var occupied=new LichHen(storage:data).layLichHenConHieuLuc(new BacSi {maBacSi=doctor}, day);
        return locKhungTrongDangMoChuaBatDau(slots,occupied.Select(a=>a.maKhungGio).ToHashSet(),data.UtcNow);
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
            var slot=BookingAvailability.AvailableSlot(row,now);
            if (slot!=null && row.Field<bool>("BacSiMo") && row.Field<bool>("KhoaMo") && !occupied.Contains(slot.maKhungGio))
                result.Rows.Add(slot.maKhungGio,row["MaCa"],slot.batDau.AddHours(7),slot.ketThuc.AddHours(7));
        }
        return result;
    }
}
