using AnTam;
using System.Security.Cryptography;

if (args is not (["init"] or ["init-docker"] or ["remind"]))
{
    Console.Error.WriteLine("Dùng init hoặc init-docker để tạo demo, hoặc remind để xử lý nhắc đến hạn.");
    return 2;
}
try
{
    if (args[0] == "remind") { new PhongKham(new Database()).XuLyNhacDenHan(); return 0; }
    var db = new Database();
    db.Initialize();
    if (args[0] == "init-docker") DockerLogin.Provision();
    var app = new PhongKham(db);
    var password = Environment.GetEnvironmentVariable("ANTAM_DEMO_PASSWORD") ?? Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
    bool seeded = app.TaoDuLieuDemo(password, capNhatLichMau: true);
    Console.WriteLine(seeded ? $"Đã tạo {Database.Demo}. Tài khoản quantri, benhnhan, nhanvien, bacsi. Mật khẩu demo: {password}" : $"{Database.Demo} đã sẵn sàng.");
    return 0;
}
catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
