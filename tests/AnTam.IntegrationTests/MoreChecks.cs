using AnTam;

internal static class MoreChecks
{
    internal static void Run(PhongKham app, PhienDangNhap admin, PhienDangNhap patient, DateOnly date, string password,
        Action<bool, string> require, Action<Action, string> reject)
    {
        var own = app.DanhBa(patient, true).Single();
        app.LuuTaiKhoan(patient, own, own with { Email = "minhanh@example.test" }, null, true);
        require(app.DanhBa(patient, true).Single().Email == "minhanh@example.test", "Cập nhật email cá nhân");
        reject(() => app.LuuTaiKhoan(patient, own, own with { Ten = "Tên khác" }, null, true), "Từ chối ghi đè hồ sơ cũ");
        app.DoiMatKhau(patient, password, password + "x");
        reject(() => app.DangNhap(own.Login, password), "Mật khẩu cũ đã mất hiệu lực");
        require(app.DangNhap(own.Login, password + "x").TaiKhoan.Ma == own.Ma, "Đăng nhập bằng mật khẩu mới");
        var qtv = app.DanhBa(admin).Single(x => x.Login == "quantri");
        reject(() => app.LuuTaiKhoan(admin, qtv, qtv with { HoatDong = false }, null), "Giữ quản trị viên cuối cùng");
        var khoa = new MucDanhMuc("TEST", "Khoa kiểm thử", "", true, null);
        app.LuuDanhMuc(admin, false, null, khoa, true);
        var bs = new MucDanhMuc("BS_TEST", "Bác sĩ kiểm thử", "", true, "TEST");
        app.LuuDanhMuc(admin, true, null, bs, true);
        reject(() => app.LuuDanhMuc(admin, true, null, bs, true), "Mã bác sĩ duy nhất");
        var user = new ThongTinTaiKhoan(0, "bstest", "Bác sĩ kiểm thử", "", "", "BS", true, bs.Ma);
        var userId = app.LuuTaiKhoan(admin, null, user, password);
        var doctor = app.DangNhap(user.Login, password);
        require(doctor.PhamVi.MaBacSi == bs.Ma && app.DanhSachBacSi(doctor, null).Single().Ma == bs.Ma,
            "Phiên bác sĩ lưu đúng liên kết hồ sơ và chỉ xem lịch mình");
        reject(() => app.LichNgay(doctor, "BS01", date), "Chặn bác sĩ đọc lịch khác");
        var account = app.DanhBa(admin).Single(x => x.Ma == userId);
        app.LuuTaiKhoan(admin, account, account with { VaiTro = "NV", BacSi = null }, null);
        reject(() => app.DanhSachBacSi(doctor, null), "Thu hồi quyền của phiên sau phân quyền");
        var periodic = new QuyTacLich(bs.Ma, date, date, [((int)date.DayOfWeek + 6) % 7 + 1], ["SANG"], true);
        app.TaoLich(admin, periodic, Guid.NewGuid());
        var rule = app.QuyTac(admin, bs.Ma).Single();
        var edit = new SuaQuyTac(rule, date, date.AddDays(7), [], [], true);
        var key = Guid.NewGuid(); var preview = app.SuaLichTuan(admin, edit, key);
        app.SuaLichTuan(admin, edit, key, preview);
        require(app.LichNgay(admin, bs.Ma, date.AddDays(7)).Count == 12, "Gia hạn sinh đúng ca tuần sau");
        rule = app.QuyTac(admin, bs.Ma).Single();
        edit = new(rule, date.AddDays(7), date.AddDays(7), periodic.Thu, ["CHIEU"], false); key = Guid.NewGuid();
        preview = app.SuaLichTuan(admin, edit, key); app.SuaLichTuan(admin, edit, key, preview);
        require(GioKham.DiaPhuong(app.LichNgay(admin, bs.Ma, date.AddDays(7))[0].BatDau).Hour == 13, "Sửa định kỳ từ mốc hiệu lực");
        var splitRules = app.QuyTac(admin, bs.Ma);
        require(splitRules.Count == 2 && splitRules.Any(item => item.Ma == rule.Ma && item.Den == date.AddDays(6) && item.Mau.EndsWith("/SANG")) &&
            splitRules.Any(item => item.Ma != rule.Ma && item.Tu == date.AddDays(7) && item.Mau.EndsWith("/CHIEU")),
            "Đổi định kỳ giữ quy tắc cũ trước mốc và tạo quy tắc mới");
        var currentRule = splitRules.Single(item => item.Ma != rule.Ma);
        var later = app.LichNgay(admin, bs.Ma, currentRule.Tu)[0];
        app.DoiTrangThaiCa(admin, new(later.Ca, later.Ma, false, "Giữ lịch riêng"), Guid.NewGuid(), true);
        var preserved = app.XemLichLamViec(admin, bs.Ma, currentRule.Tu, currentRule.Tu).CaTheoNgay.Single();
        edit = new(currentRule, currentRule.Tu, currentRule.Den, periodic.Thu, ["CHIEU"], false);
        key = Guid.NewGuid();
        preview = app.SuaLichTuan(admin, edit, key);
        app.SuaLichTuan(admin, edit, key, preview);
        var successor = app.QuyTac(admin, bs.Ma).Single(item => item.Tu == currentRule.Tu);
        edit = edit with { BanCu = successor };
        key = Guid.NewGuid();
        preview = app.SuaLichTuan(admin, edit, key);
        app.SuaLichTuan(admin, edit, key, preview);
        var afterRuleChanges = app.XemLichLamViec(admin, bs.Ma, currentRule.Tu, currentRule.Tu).CaTheoNgay.Single();
        require(afterRuleChanges.MaCaNgay == preserved.MaCaNgay && afterRuleChanges.MaQuyTacNguon == currentRule.Ma &&
            afterRuleChanges.DaChinhRieng && afterRuleChanges.KhungGio.SequenceEqual(preserved.KhungGio),
            "Sửa quy tắc kế tiếp giữ ca chỉnh riêng với quy tắc nguồn cũ");
        var slot = app.LichNgay(admin, bs.Ma, date)[0];
        key = Guid.NewGuid(); preview = app.SuaGioCa(admin, slot.Ca, new(8, 0), new(10, 0), key);
        app.SuaGioCa(admin, slot.Ca, new(8, 0), new(10, 0), key, preview);
        var changed = app.LichNgay(admin, bs.Ma, date);
        require(changed.Count == 6 && GioKham.DiaPhuong(changed[0].BatDau).Hour == 8, "Sửa riêng một ca sinh đúng khung");
        slot = changed[0];
        var close = new PhamViCa(slot.Ca, slot.Ma, false, "Bảo trì");
        app.DoiTrangThaiCa(admin, close, Guid.NewGuid(), true);
        require(!app.LichNgay(patient, bs.Ma, date)[0].DangMo, "Đóng riêng một khung");
        app.DoiTrangThaiCa(admin, close with { Mo = true }, Guid.NewGuid(), true);
        var wholeShift = close with { MaKhung = null };
        app.DoiTrangThaiCa(admin, wholeShift, Guid.NewGuid(), true);
        var closedShift = app.LichNgay(admin, bs.Ma, date).Where(item => item.Ca == slot.Ca).ToArray();
        require(closedShift.Length == changed.Count && closedShift.All(item => !item.CaMo && !item.DangMo),
            "Đóng cả ca cập nhật trạng thái của ca và mọi khung");
        app.DoiTrangThaiCa(admin, wholeShift with { Mo = true }, Guid.NewGuid(), true);
        var reopenedShift = app.LichNgay(admin, bs.Ma, date).Where(item => item.Ca == slot.Ca).ToArray();
        require(reopenedShift.SequenceEqual(changed), "Mở lại cả ca giữ mã, thời gian và mở toàn bộ khung");
        var patientId = app.BenhNhanDuocChon(patient).Single().Ma;
        app.DatLich(patient, patientId, slot.Ma, Guid.NewGuid());
        reject(() => app.DoiTrangThaiCa(admin, close, Guid.NewGuid(), true), "Từ chối đóng khung có lịch");
        reject(() => app.LuuDanhMuc(admin, true, bs, bs with { HoatDong = false }, true), "Từ chối ngừng bác sĩ có lịch bị ảnh hưởng");
        app.LuuDanhMuc(admin, false, khoa, khoa with { MoTa = "Đã cập nhật" }, true);
        require(app.DanhMuc(admin, false).Single(x => x.Ma == khoa.Ma).MoTa == "Đã cập nhật", "Lưu mô tả chuyên khoa");
    }
}
