using AnTam;
using System.Security.Cryptography;

try
{
    string name = "AnTam_Test_" + Guid.NewGuid().ToString("N");
    var db = new Database(name);
    db.Initialize();
    var app = new PhongKham(db);
    var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
    app.TaoDuLieuDemo(password);
    void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); Console.WriteLine("PASS " + message); }
    DesignChecks.Run(Require);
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
    Require(profile.MaTaiKhoan == patient.MaTaiKhoan && profile.NgaySinh == new DateOnly(1995, 5, 10)
        && patient.PhamVi.MaTaiKhoan == profile.MaTaiKhoan && patient.PhamVi.MaBenhNhan == profile.MaBenhNhan
        && patient.HetHan > patient.BatDau,
        "Hồ sơ bệnh nhân và phiên đăng nhập có đúng dữ liệu định danh");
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
    var details = app.LichHenCuaToi(patient, id: id).Single();
    Require(details.LichSuThayDoi.Select(ev => ev.DuLieu.Loai).SequenceEqual(new[] { "DAT", "DOI", "HUY" }) &&
        details.LichSuNhac.Count == 2 && details.NhacLichHienTai == null,
        "Entity lịch hẹn trả đúng lịch sử thay đổi và các lần nhắc đã ngừng");
    var cancellation = app.HopThu(patient).Single(item => item.LoaiThongBao == "HUY");
    Require(app.DocThongBao(patient, cancellation.MaThongBao).MaThayDoi == details.LichSuThayDoi[^1].MaThayDoi,
        "Thông báo hủy liên kết đúng sự kiện");
    Reject(() => app.DocThongBao(other, cancellation.MaThongBao), "Chặn đọc chi tiết thông báo của tài khoản khác");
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

    var keptSlot = new PhamViCa(slots[4].Ca, slots[4].Ma, false, "Đã đóng trước khi bổ sung lịch mẫu");
    app.DoiTrangThaiCa(admin, keptSlot, Guid.NewGuid(), true);
    var existing = app.LichNgay(admin, "BS01", date);
    Require(!app.TaoDuLieuDemo(password, capNhatLichMau: true) &&
        existing.SequenceEqual(app.LichNgay(admin, "BS01", date)), "Bổ sung lịch mẫu vào database cũ giữ lịch và khung đã đóng");

    var demoDays = Enumerable.Range(0, 3)
        .SelectMany(offset => new[] { "BS01", "BS02" }.Select(doctor => (Doctor: doctor, Day: date.AddDays(offset))))
        .ToArray();
    var demoSlots = demoDays.Select(day => app.LichNgay(admin, day.Doctor, day.Day)).ToArray();
    Require(demoSlots.All(day => day.Count == 12 && day.Select(slot => slot.Ca).Distinct().Count() == 1 &&
        GioKham.DiaPhuong(day[0].BatDau).Hour == 7 && GioKham.DiaPhuong(day[^1].KetThuc).Hour == 11 &&
        day.All(slot => slot.KetThuc - slot.BatDau == TimeSpan.FromMinutes(20))) &&
        app.LichNgay(admin, "BS01", date.AddDays(-1)).Count == 0 &&
        app.LichNgay(admin, "BS01", date.AddDays(3)).Count == 0, "Lịch mẫu chỉ có trong ba ngày tới, 12 khung mỗi bác sĩ mỗi ngày");
    app.TaoDuLieuDemo(password, capNhatLichMau: true);
    Require(demoDays.Select((day, index) => demoSlots[index].SequenceEqual(app.LichNgay(admin, day.Doctor, day.Day))).All(kept => kept),
        "Chạy lại tạo lịch mẫu giữ nguyên mã và trạng thái khung");

    Console.WriteLine("Database kiểm thử: " + name);
    return 0;
}
catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
