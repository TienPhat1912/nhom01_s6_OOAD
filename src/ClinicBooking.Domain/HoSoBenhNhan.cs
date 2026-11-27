using System.Data;

namespace ClinicBooking.Domain;

public static class HoSoBenhNhan
{
    public static int taoHoSoBenhNhan(IClinicData d, int account, PersonalInfo info) =>
        d.Query("AddPatient", ("account", account), ("name", info.Name.Trim()), ("birth", info.Birth))
            .Rows[0].Field<int>("MaBenhNhan");
}
