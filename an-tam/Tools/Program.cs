using AnTam;
using System.Security.Cryptography;

if (args is not (["init"] or ["init-docker"] or ["test"] or ["remind"]))
{
    Console.Error.WriteLine("Dùng init để tạo demo, test để kiểm thử riêng hoặc remind để xử lý nhắc đến hạn.");
    return 2;
}
try
{
    if (args[0] == "remind") { new PhongKham(new Database()).XuLyNhacDenHan(); return 0; }
    bool testing = args[0] == "test";
    string name = testing ? "AnTam_Test_" + Guid.NewGuid().ToString("N") : Database.Demo;
    var db = new Database(name);
    db.Initialize();
    if (args[0] == "init-docker") DockerLogin.Provision();
    var app = new PhongKham(db);
    var password = Environment.GetEnvironmentVariable("ANTAM_DEMO_PASSWORD") ?? Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
    bool seeded = app.TaoDuLieuDemo(password);
    if (!testing)
    {
        Console.WriteLine(seeded ? $"Đã tạo {name}. Tài khoản quantri, benhnhan, nhanvien, bacsi. Mật khẩu demo: {password}" : $"{name} đã sẵn sàng. Giữ dữ liệu hiện có.");
        return 0;
    }
    void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); Console.WriteLine("PASS " + message); }
    void Reject(Action action, string message)
    {
        try { action(); } catch (NghiepVuException) { Console.WriteLine("PASS " + message); return; }
        throw new InvalidOperationException(message);
    }
    var admin = app.DangNhap("quantri", password);
    var patient = app.DangNhap("benhnhan", password);
    var staff = app.DangNhap("nhanvien", password);
    var date = GioKham.HomNay.AddDays(1);
    var plan = new QuyTacLich("BS01", date, date, [], ["SANG"], false);
    var key = Guid.NewGuid();
    Require(app.XemTruoc(admin, plan).Count == 1 && app.LichNgay(patient, "BS01", date).Count == 0, "Xem trước ca chưa ghi dữ liệu");
    Reject(() => app.TaoLich(patient, plan, key), "Từ chối bệnh nhân tạo ca");
    Require(app.TaoLich(admin, plan, key) == 1 && app.TaoLich(admin, plan, key) == 1, "Tạo ca bổ sung và gửi lại");
    var slots = app.LichNgay(patient, "BS01", date);
    Require(slots.Count == 12 && slots.All(k => k.KetThuc - k.BatDau == TimeSpan.FromMinutes(20)), "12 khung 20 phút");
    var profile = app.BenhNhanDuocChon(patient).Single();
    app.DangKy("benhnhan2", password, "Hồ sơ hai", null);
    var other = app.DangNhap("benhnhan2", password);
    var profile2 = app.BenhNhanDuocChon(other).Single();
    var bookingKey = Guid.NewGuid();
    int id = app.DatLich(patient, profile.Ma, slots[0].Ma, bookingKey);
    Require(app.DatLich(patient, profile.Ma, slots[0].Ma, bookingKey) == id, "Gửi lại cùng yêu cầu trả đúng mã lịch");
    Reject(() => app.DatLich(patient, profile.Ma, slots[1].Ma, bookingKey), "Chặn dùng lại mã yêu cầu với dữ liệu khác");
    Reject(() => app.DatLich(other, profile2.Ma, slots[0].Ma, Guid.NewGuid()), "Chặn khung đã có người đặt");
    Reject(() => app.DatLich(other, profile.Ma, slots[1].Ma, Guid.NewGuid()), "Chặn đặt hộ sai quyền");
    patient.DangXuat();
    Reject(() => app.LichHenCuaToi(patient), "Từ chối phiên đã đăng xuất");
    var reopened = new PhongKham(new Database(name));
    patient = reopened.DangNhap("benhnhan", password);
    Require(reopened.LichHenCuaToi(patient, id: id).Single().TrangThai == "XACNHAN" && app.LichHenCuaToi(other).Count == 0, "Đăng nhập lại thấy đúng lịch đã lưu và phạm vi");
    var second = plan with { BacSi = "BS02", DinhKy = true, Thu = [((int)date.DayOfWeek + 6) % 7 + 1] };
    app.TaoLich(admin, second, Guid.NewGuid());
    Reject(() => app.DatLich(patient, profile.Ma, app.LichNgay(patient, "BS02", date)[0].Ma, Guid.NewGuid()), "Chặn giao giờ khác bác sĩ");
    app.XuLyLich(patient, id, "DOI", slots[1].Ma, null, Guid.NewGuid(), profile.Ma);
    Require(app.LichHenCuaToi(patient, id: id).Single().Khung == slots[1].Ma, "Đổi lịch giữ mã");
    Reject(() => app.XuLyLich(staff, id, "HUY", null, null, Guid.NewGuid(), profile.Ma), "Nhân viên hủy phải có lý do");
    app.XuLyLich(patient, id, "HUY", null, null, Guid.NewGuid(), profile.Ma);
    Require(app.HopThu(patient).Count == 3 && app.LichNgay(patient, "BS01", date).All(k => !k.DaDat), "Hủy giải phóng khung và lưu ba thông báo");
    var results = await Task.WhenAll(new[] { (patient, profile), (other, profile2) }.Select(pair => Task.Run(() =>
    {
        try { app.DatLich(pair.Item1, pair.Item2.Ma, slots[2].Ma, Guid.NewGuid()); return true; }
        catch (NghiepVuException) { return false; }
    })));
    Require(results.Count(x => x) == 1, "Hai kết nối tranh cùng khung chỉ một lịch thành công");
    MoreChecks.Run(app, admin, patient, date, password, Require, Reject);
    ReceptionChecks.Run(name, app, staff, patient, Require, Reject);
    db.Initialize();
    Require(!app.TaoDuLieuDemo(password), "Khởi tạo lại bảo toàn dữ liệu");
    Console.WriteLine("Database kiểm thử: " + name);
    return 0;
}
catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
