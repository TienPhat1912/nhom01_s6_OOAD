using System.Data;

namespace ClinicBooking.Domain;

public sealed partial class ChuyenKhoa
{
    public static DataTable layChuyenKhoaHoatDong(IClinicData data) => data.Query("Specialties",("term",""));
    public static DataTable timChuyenKhoaHoatDong(IClinicData data,string term) => data.Query("Specialties",("term",term.Trim()));
    public static bool kiemTraTrangThaiHienTai(IClinicData data,string id) =>
        data.Query("Specialty",("id",id)).First()?.Field<bool>("DangHoatDong")==true;
    public static bool kiemTraHoatDong(IClinicData data,string id) => kiemTraTrangThaiHienTai(data,id);
    public static DataRow? layThongTinChuyenKhoa(IClinicData data,string id) => data.Query("Specialty",("id",id)).First();
}

public sealed partial class BacSi
{
    public static DataTable layBacSiHoatDong(IClinicData data) => data.Query("Doctors",("specialty",""),("term",""));
    public static DataTable timBacSiTheoChuyenKhoa(IClinicData data,string specialty,string term) =>
        data.Query("Doctors",("specialty",specialty),("term",term.Trim()));
    public static DataRow? layTrangThaiHienTai(IClinicData data,string id) => data.Query("Doctor",("id",id)).First();
    public static DataRow? layThongTinCongKhai(IClinicData data,string id) => data.Query("Doctor",("id",id)).First();
}

public static partial class LichLamViec
{
    public static DataTable layCaVaTrangThaiTheoNgay(IClinicData data,string doctor,DateOnly day) =>
        data.Query("DailySlots",("doctor",doctor),("day",day));
}

public sealed partial class LichHen
{
    public static HashSet<int> layLichHenConHieuLuc(IClinicData data,string doctor,DateOnly day) =>
        data.Query("OccupiedSlots",("doctor",doctor),("day",day)).AsEnumerable().Select(r=>r.Field<int>("MaKhungGio")).ToHashSet();
}

public sealed partial class KhungGio
{
    public bool chuaBatDau(DateTime luc) => batDau>luc;
}
