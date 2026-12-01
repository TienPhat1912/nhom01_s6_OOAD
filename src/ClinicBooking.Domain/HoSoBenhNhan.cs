using System.Data;

namespace ClinicBooking.Domain;

public sealed class HoSoBenhNhan(IClinicData data)
{
    public BenhNhan taoHoSoBenhNhan(TaiKhoan taiKhoan, ThongTinBenhNhan thongTinBenhNhan)
    {
        var patient=new BenhNhan {maTaiKhoan=taiKhoan.maTaiKhoan,hoTen=thongTinBenhNhan.Name.Trim(),ngaySinh=thongTinBenhNhan.Birth};
        patient.maBenhNhan=data.Query("AddPatient",("account",patient.maTaiKhoan),("name",patient.hoTen),("birth",patient.ngaySinh))
            .Rows[0].Field<int>("MaBenhNhan");
        return patient;
    }

}
