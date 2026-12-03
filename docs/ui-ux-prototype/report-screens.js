"use strict";

const params = new URLSearchParams(location.search);
const page = document.querySelector("#report-content");
const modal = document.querySelector("#report-dialog");
const weekdays = ["Thứ Hai", "Thứ Ba", "Thứ Tư", "Thứ Năm", "Thứ Sáu", "Thứ Bảy", "Chủ nhật"];
const specialties = ["Nội tổng quát", "Da liễu", "Tai Mũi Họng"];
const roles = ["Bác sĩ", "Nhân viên", "Quản trị viên"];
const scopes = ["Ca sáng · 07:00–11:00", "Ca chiều · 13:00–17:00"];
const accounts = [
  ["TK-0103", "baongoc", "Trần Bảo Ngọc", "Bác sĩ"],
  ["TK-0102", "thuha", "Lê Thu Hà", "Nhân viên"],
  ["TK-0104", "hainam", "Nguyễn Hải Nam", "Quản trị viên"]
];
const doctorRows = [
  ["BS-001", "Trần Bảo Ngọc", "Nội tổng quát"],
  ["BS-002", "Lê Minh Quân", "Nội tổng quát"],
  ["BS-003", "Vũ Thu Hương", "Da liễu"]
];
const specialtyRows = [
  ["CK-01", "Nội tổng quát", "02 bác sĩ"],
  ["CK-02", "Da liễu", "01 bác sĩ"],
  ["CK-03", "Tai Mũi Họng", "00 bác sĩ"]
];
const safe = value => String(value ?? "").replace(/[&<>"']/g, char => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[char]));
const url = id => `?view=${id}`;
const link = (id, label, accent = "") => `<a class="btn ${accent}" href="${url(id)}">${label}</a>`;
const mainHeader = (title, supporting = "", context = "") => `<div class="page-header">${context ? `<div class="context-line">${context}</div>` : ""}<h1>${title}</h1>${supporting ? `<p>${supporting}</p>` : ""}</div>`;
const input = (label, name, value = "", type = "text", required = false) => `<label class="field">${label}<input name="${name}" type="${type}" value="${safe(value)}" ${required ? "required" : ""}></label>`;
const select = (label, name, options, chosen = options[0]) => `<label class="field">${label}<select name="${name}">${options.map(option => `<option ${chosen === option ? "selected" : ""}>${safe(option)}</option>`).join("")}</select></label>`;
const textarea = (label, name, value = "", required = false) => `<label class="field">${label}<textarea name="${name}" rows="3" ${required ? "required" : ""}>${safe(value)}</textarea></label>`;
const checked = (label, name, active = false) => `<label class="checkline"><input type="checkbox" name="${name}" ${active ? "checked" : ""}>${label}</label>`;
const avatar = name => `<span class="avatar" aria-hidden="true">${name.split(" ").slice(-2).map(part => part[0]).join("")}</span>`;
const primary = label => `<button class="btn btn-primary" type="submit">${label}</button>`;
const definitions = entries => `<dl class="compact-dl">${entries.map(([label,value]) => `<div><dt>${safe(label)}</dt><dd>${safe(value)}</dd></div>`).join("")}</dl>`;
const groupNavigation = {
  admin: [["schedule-create", "Lịch làm việc"], ["accounts", "Tài khoản"], ["doctors", "Bác sĩ"], ["specialties", "Chuyên khoa"]],
  patient: [["lookup-specialty", "Chuyên khoa"], ["lookup-doctor", "Bác sĩ"], ["profile", "Hồ sơ cá nhân"]]
};

function auth(register = false) {
  const title = register ? "Đăng ký tài khoản bệnh nhân" : "Đăng nhập";
  const loginFields = `${input("Tên đăng nhập", "login", "", "text", true)}${input("Mật khẩu", "password", "", "password", true)}${register ? input("Nhập lại mật khẩu", "repeat", "", "password", true) : ""}`;
  return `<section class="panel auth-card ${register ? "wider" : ""}">${mainHeader(title, register ? "Tạo tài khoản và hồ sơ để đặt lịch khám." : "Nhập thông tin để mở không gian làm việc.")}
    <form data-auth="${register ? "register" : "login"}" class="report-form">${register ? `<fieldset><legend>Thông tin đăng nhập</legend><div class="fields">${loginFields}</div></fieldset>
      <fieldset><legend>Hồ sơ bệnh nhân</legend><div class="fields">${input("Họ và tên người khám", "name", "", "text", true)}${input("Ngày sinh", "birth", "", "date")}${input("Email", "email", "", "email")}${input("Số điện thoại", "phone", "", "tel")}</div></fieldset>` : loginFields}
      ${checked("Hiện mật khẩu", "show-password")}<p data-feedback hidden class="banner" role="status"></p><div class="button-row">${primary(register ? "Đăng ký" : "Đăng nhập")}</div>
    </form><p class="spaced">${register ? '<a href="?view=login">Quay lại đăng nhập</a>' : '<a href="?view=register">Đăng ký tài khoản bệnh nhân</a>'}</p></section>`;
}

function profile() {
  const edit = params.has("edit");
  return `<div class="page">${mainHeader("Hồ sơ cá nhân", "Xem tài khoản và thông tin liên hệ.")}
    <section class="panel profile-form"><div class="person">${avatar("Nguyễn Minh Anh")}<div><strong>Nguyễn Minh Anh</strong><small>minhanh · Bệnh nhân</small></div></div>
      ${edit ? `<form class="report-form spaced" data-save="Đã lưu thông tin cá nhân."><div class="fields">
        ${input("Tên hiển thị", "name", "Nguyễn Minh Anh", "text", true)}${input("Email", "email", "minhanh@example.test", "email")}${input("Số điện thoại", "phone", "0903 481 625", "tel")}
        </div><p data-feedback hidden class="banner spaced" role="status"></p><div class="button-row">${primary("Lưu thông tin")}${link("profile", "Bỏ qua")}</div></form>`
      : `${definitions([["Tên hiển thị","Nguyễn Minh Anh"],["Email","minhanh@example.test"],["Số điện thoại","0903 481 625"]])}
      <div class="button-row"><a class="btn btn-primary" href="?view=profile&edit=1">Sửa thông tin</a>${link("password","Đổi mật khẩu")}</div>`}
    </section></div>`;
}

function passwordDialog() {
  modal.innerHTML = `<form class="report-modal-form" data-password><h2 id="report-dialog-title">Đổi mật khẩu</h2><p>Nhập mật khẩu hiện tại để xác nhận.</p>
    ${input("Mật khẩu hiện tại", "current", "", "password", true)}${input("Mật khẩu mới", "password", "", "password", true)}${input("Nhập lại mật khẩu mới", "repeat", "", "password", true)}
    ${checked("Hiện mật khẩu", "show-password")}<p data-feedback hidden class="banner" role="status"></p>
    <div class="button-row"><button class="btn" type="button" data-close-dialog>Quay lại</button>${primary("Cập nhật mật khẩu")}</div></form>`;
  modal.showModal();
}

function lookup(kind) {
  const doctor = kind !== "lookup-specialty";
  const detail = kind === "doctor-info";
  return `<div class="page">${mainHeader(doctor ? "Tra cứu bác sĩ" : "Tra cứu chuyên khoa", doctor ? "Chọn bác sĩ để xem thông tin và lịch khám." : "Chọn chuyên khoa để xem bác sĩ phù hợp.")}
    <div class="workspace"><section class="panel"><div class="panel-heading"><h2>${doctor ? "Danh sách bác sĩ" : "Danh sách chuyên khoa"}</h2></div>
      <div class="report-toolbar">${input(doctor ? "Tên hoặc mã bác sĩ" : "Tên hoặc mã chuyên khoa", "filter", "", "search")}${doctor ? select("Chuyên khoa", "specialty-filter", ["Tất cả", ...specialties]) : ""}</div>
      <div class="list">${(doctor ? doctorRows : specialtyRows).map(([id,name,sub]) =>
        `<a class="list-button" data-filter-row data-specialty="${sub}" href="${url(doctor ? "doctor-info" : "lookup-doctor")}" ${detail && id === "BS-001" ? 'aria-pressed="true"' : ""}><span><strong>${name}</strong><small>${id} · ${sub}</small></span><span class="status">${doctor ? "Xem thông tin" : "Xem bác sĩ"}</span></a>`
      ).join("")}</div><p data-empty hidden class="empty">Không tìm thấy kết quả phù hợp.</p></section>
      <aside class="panel summary">${detail ? `<h2>Thông tin bác sĩ</h2><div class="person">${avatar("Trần Bảo Ngọc")}<div><strong>BS. Trần Bảo Ngọc</strong><small>Nội tổng quát</small></div></div>
        <p class="spaced">Khám và theo dõi các bệnh lý nội khoa thường gặp.</p><div class="button-row"><a class="btn btn-primary" href="index.html">Chọn giờ khám</a></div>`
       : `<h2>${doctor ? "Thông tin bác sĩ" : "Chuyên khoa"}</h2><p class="empty">${doctor ? "Chọn một bác sĩ để xem chi tiết." : "Chọn một chuyên khoa để xem bác sĩ đang khám."}</p>`}</aside>
    </div></div>`;
}

const manager = {
  account: { list: "accounts", title: "Tài khoản", singular: "tài khoản", rows: accounts, headers: ["Tên đăng nhập", "Họ tên", "Vai trò"], add: "account-create", edit: "account-edit", addLabel: "Cấp tài khoản" },
  doctor: { list: "doctors", title: "Bác sĩ", singular: "bác sĩ", rows: doctorRows, headers: ["Mã bác sĩ", "Họ tên", "Chuyên khoa"], add: "doctor-create", edit: "doctor-edit", addLabel: "Thêm bác sĩ" },
  specialty: { list: "specialties", title: "Chuyên khoa", singular: "chuyên khoa", rows: specialtyRows, headers: ["Mã chuyên khoa", "Tên chuyên khoa", "Quy mô"], add: "specialty-create", edit: "specialty-edit", addLabel: "Thêm chuyên khoa" }
};

function catalog(kind, mode = "") {
  const m = manager[kind];
  const chosen = m.rows.find(row => row[0] === params.get("id")) ?? m.rows[0];
  const title = mode === "create" ? m.addLabel : mode === "edit" ? `Cập nhật ${m.singular}` : mode === "permission" ? "Phân quyền tài khoản" : m.title;
  const list = `<section class="panel"><div class="panel-heading"><h2>Danh sách ${m.singular}</h2>${link(m.add,m.addLabel,"btn-primary")}</div>
    <div class="report-toolbar">${input("Tìm " + m.singular,"filter","","search")}${kind === "account" ? select("Vai trò","specialty-filter",["Tất cả",...roles]) : kind === "doctor" ? select("Chuyên khoa","specialty-filter",["Tất cả",...specialties]) : ""}${select("Trạng thái","status-filter",["Tất cả","Đang hoạt động","Đã ngừng"])}</div>
    <div class="report-table-wrap"><table class="report-table"><thead><tr>${[...m.headers,"Trạng thái"].map(label=>`<th scope="col">${label}</th>`).join("")}</tr></thead>
      <tbody>${m.rows.map((row,index) => {
        const [id,a,b,c] = row;
        const status = kind === "specialty" && index === 2 ? "Đã ngừng" : "Đang hoạt động";
        return `<tr class="${id===chosen[0] ? "selected" : ""}" data-filter-row data-status="${status}" data-specialty="${c ?? b}"><td><a href="${url(m.list)}&id=${id}">${c ? a : id}</a></td><td>${c ? b : a}</td><td>${c || b}</td><td><span class="status ${status === "Đã ngừng" ? "closed" : ""}">${status}</span></td></tr>`;
      }).join("")}</tbody>
    </table></div><p data-empty hidden class="empty">Không có kết quả phù hợp.</p></section>`;
  const detail = `<aside class="panel summary"><h2>${kind === "account" ? chosen[2] : chosen[1]}</h2>${definitions(kind === "account" ? [["Tên đăng nhập",chosen[1]],["Vai trò",chosen[3]],["Mã tài khoản",chosen[0]]] : [["Mã",chosen[0]],[m.headers[2],chosen[2]]])}<div class="button-row"><a class="btn btn-primary" href="${url(m.edit)}&id=${chosen[0]}">Sửa thông tin</a>${kind === "account" ? `<a class="btn" href="${url("account-permission")}&id=${chosen[0]}">Phân quyền</a>` : ""}</div></aside>`;
  if (!mode) return `<div class="page">${mainHeader(title,"Tìm, xem và quản lý dữ liệu theo quyền đã cấp.")}<div class="workspace">${list}${detail}</div></div>`;
  const edit = mode === "edit";
  let fields;
  if (mode === "permission") {
    fields = `<div class="fields"><div><small>Vai trò hiện tại</small><p><strong>${chosen[3]}</strong></p></div>${select("Vai trò mới","new-role",roles,"Nhân viên")}</div><div class="spaced" data-doctor-link hidden>${select("Hồ sơ bác sĩ liên kết","doctor",doctorRows.map(row=>row[1]))}</div>`;
  } else if (kind === "account") {
    fields = `<div class="fields">${input("Tên đăng nhập","login",edit?chosen[1]:"","text",true)}${input("Tên hiển thị","name",edit?chosen[2]:"","text",true)}
      ${edit ? "" : input("Mật khẩu khởi tạo","password","","password",true)}
      ${edit ? input("Email","email","baongoc@example.test","email") : select("Vai trò","new-role",roles)}
      ${input("Số điện thoại","phone",edit?"0900 000 103":"","tel")}
      </div>${edit ? checked("Đang hoạt động","active",true) : `<div class="spaced" data-doctor-link>${select("Hồ sơ bác sĩ liên kết","doctor",doctorRows.map(row=>row[1]))}</div>`}`;
  } else {
    fields = `<div class="fields">${input(kind === "doctor" ? "Mã bác sĩ" : "Mã chuyên khoa","code",edit?chosen[0]:"","text",true)}${input(kind === "doctor" ? "Họ và tên" : "Tên chuyên khoa","name",edit?chosen[1]:"","text",true)}
      ${kind === "doctor" ? select("Chuyên khoa","specialty",specialties,edit?chosen[2]:specialties[0]) : ""}</div><div class="spaced">
      ${textarea(kind === "doctor" ? "Giới thiệu" : "Mô tả","description",edit ? (kind === "doctor" ? "Khám và theo dõi các bệnh lý nội khoa thường gặp." : "Khám và theo dõi bệnh lý nội khoa.") : "")}
      ${edit ? checked("Đang hoạt động","active",true) : ""}</div>`;
  }
  return `<div class="page">${mainHeader(title, edit || mode === "permission" ? `${chosen[0]} · ${kind === "account" ? chosen[2] : chosen[1]}` : "")}
    <div class="workspace"><section class="panel"><form class="report-form" data-save="Đã xác nhận thao tác trong bản mẫu."><div class="panel-heading"><h2>Thông tin ${m.singular}</h2></div>${fields}
      <p data-feedback hidden class="banner spaced" role="status"></p><div class="button-row">${primary(edit ? "Lưu thay đổi" : mode === "permission" ? "Xác nhận phân quyền" : m.addLabel)}${link(m.list,"Bỏ qua")}</div>
    </form></section><aside class="panel summary"><h2>${edit && kind !== "account" ? "Ảnh hưởng đến lịch" : "Trước khi xác nhận"}</h2>
    <p class="spaced">${mode === "permission" ? "Đối chiếu vai trò mới và hồ sơ liên kết nếu cấp quyền bác sĩ." : edit && kind !== "account" ? "Kiểm tra lịch liên quan khi đổi chuyên khoa hoặc ngừng hoạt động." : "Kiểm tra dữ liệu và mã đang sử dụng trước khi lưu."}</p>
    ${edit && kind !== "account" ? `<div class="button-row"><button type="button" class="btn" data-impact>Xem ảnh hưởng</button></div><p class="banner warning spaced" data-impact-result hidden>04/12 · Ca sáng · 1 lịch đã xác nhận. Cần xử lý AT-10482 trước khi ngừng hoạt động.</p>` : ""}</aside></div></div>`;
}

function scheduleForm(adjust = false) {
  const mode = params.get("mode") || (adjust ? "recurring" : "new");
  const labels = adjust ? [["recurring","Sửa định kỳ"],["day","Sửa một ngày"],["extend","Gia hạn"],["reopen","Mở lại"]] : [["new","Tạo định kỳ"],["extra","Bổ sung ca"]];
  const recurrence = ["recurring","new"].includes(mode);
  const days = `<fieldset class="spaced"><legend>Ngày trong tuần</legend><div class="report-checks">${weekdays.map((day,index)=>checked(day,`day-${index}`,[0,2,4].includes(index))).join("")}</div></fieldset>`;
  const shift = select("Ca làm việc", "shift", scopes);
  const choose = adjust ? select("Quy tắc hoặc ca cần xử lý", "target", mode === "day" || mode === "reopen" ? ["04/12/2026 · Ca sáng","07/12/2026 · Ca chiều"] : ["QT-012 · Thứ Hai, Tư, Sáu", "QT-018 · Thứ Ba, Năm"]) : "";
  const dates = recurrence ? `<div class="fields">${input(adjust ? "Ngày hiệu lực" : "Từ ngày","from","2026-12-07","date",true)}${input("Đến ngày","until","2026-12-23","date",true)}</div>${days}${shift}`
    : mode === "extra" ? `<div class="fields">${input("Ngày bổ sung","from","2026-12-06","date",true)}${shift}</div>`
    : mode === "day" ? `<div class="fields">${input("Bắt đầu mới","newStart","08:00","time",true)}${input("Kết thúc mới","newEnd","12:00","time",true)}</div>`
    : mode === "extend" ? input("Ngày kết thúc mới","until","2026-12-31","date",true)
    : select("Phạm vi mở lại", "reopen-scope", ["Khung 07:00–07:20","Khung 10:00–10:20","Cả ca sáng"]);
  const title = adjust ? "Điều chỉnh lịch làm việc" : "Tạo lịch làm việc";
  const isConflict = params.has("conflict");
  return `<div class="page">${mainHeader(title,"Chọn phạm vi rồi xem phương án trước khi áp dụng.")}
    <div class="report-nav-row"><a class="btn" href="index.html">Lịch làm việc</a>${link(adjust?"schedule-create":"schedule-adjust",adjust?"Tạo lịch":"Điều chỉnh lịch")}</div>
    <div class="workspace"><section class="panel">
      <div class="report-nav-row">${labels.map(([id,label]) => `<a class="btn" href="?view=${adjust ? "schedule-adjust" : "schedule-create"}&mode=${id}" ${id===mode ? 'aria-current="page"' : ""}>${label}</a>`).join("")}</div>
      <form class="report-form" data-schedule-form><div class="fields">${select("Bác sĩ","doctor",doctorRows.map(row=>row[1]))}${choose}</div>
        <div class="spaced">${dates}</div>${adjust ? `<div class="spaced">${textarea("Lý do","reason",mode==="reopen"?"Bác sĩ đã bố trí được giờ.":"Điều phối lịch khám.",true)}</div>` : ""}
        <div class="button-row">${primary("Xem phương án")}<a class="btn" href="index.html">Bỏ qua</a></div>
      </form>
    </section><aside class="panel summary"><h2>Phương án dự kiến</h2>
      <div data-preview-empty><p class="empty">Xem phương án để kiểm tra ca, khung và lịch bị ảnh hưởng.</p></div>
      <div data-preview hidden class="result-detail">${definitions([["Bác sĩ",doctorRows[0][1]],["Thao tác",labels.find(([id])=>id===mode)?.[1] ?? title],["Phạm vi",recurrence ? "Tháng 12/2026" : "Ca đã chọn"]])}
        <p class="banner ${isConflict ? "warning" : ""}">${isConflict ? "0 ca được áp dụng · AT-10482 đang chiếm khung 09:00." : "Đã kiểm tra phạm vi dự kiến."}</p>
        ${isConflict ? "" : '<div class="button-row"><button class="btn btn-primary" type="button" data-apply-preview>Xác nhận áp dụng</button></div>'}
      </div><p data-result hidden class="banner spaced" role="status"></p>
    </aside></div></div>`;
}

const routes = {
  login: ["auth", () => auth()], register: ["auth", () => auth(true)],
  profile: ["patient", profile], password: ["patient", profile],
  "lookup-specialty": ["patient", () => lookup("lookup-specialty")], "lookup-doctor": ["patient", () => lookup("lookup-doctor")],
  "doctor-info": ["patient", () => lookup("doctor-info")],
  accounts: ["admin", () => catalog("account")], "account-create": ["admin", () => catalog("account","create")],
  "account-edit": ["admin", () => catalog("account","edit")], "account-permission": ["admin", () => catalog("account","permission")],
  doctors: ["admin", () => catalog("doctor")], "doctor-create": ["admin", () => catalog("doctor","create")], "doctor-edit": ["admin", () => catalog("doctor","edit")],
  specialties: ["admin", () => catalog("specialty")], "specialty-create": ["admin", () => catalog("specialty","create")], "specialty-edit": ["admin", () => catalog("specialty","edit")],
  "schedule-create": ["admin", () => scheduleForm()], "schedule-adjust": ["admin", () => scheduleForm(true)]
};

const requested = params.get("view");
const view = Object.hasOwn(routes, requested) ? requested : "login";
const [group, draw] = routes[view];
document.querySelector("#report-shell").classList.toggle("report-centered", group === "auth");
document.querySelector("#report-nav").innerHTML = (groupNavigation[group] || []).map(([id,label]) => {
  const related = { "schedule-create": ["schedule-adjust"], accounts: ["account-create", "account-edit", "account-permission"], doctors: ["doctor-create", "doctor-edit"], specialties: ["specialty-create", "specialty-edit"], "lookup-doctor": ["doctor-info"], profile: ["password"] };
  const active = view === id || related[id]?.includes(view);
  return `<a class="nav-button" href="${url(id)}" ${active ? 'aria-current="page"' : ""}>${label}</a>`;
}).join("");
page.innerHTML = draw();
if (view === "password") passwordDialog();

function feedback(form, content, error = false) {
  const result = form.querySelector("[data-feedback]");
  result.hidden = false;
  result.textContent = content;
  result.classList.toggle("error", error);
}
function filterRows() {
  const clean = value => (value || "").toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g,"").replace(/đ/g,"d").trim();
  const term = clean(page.querySelector("[name=filter]")?.value);
  const specialty = page.querySelector("[name=specialty-filter]")?.value || "Tất cả";
  const status = page.querySelector("[name=status-filter]")?.value || "Tất cả";
  let count = 0;
  for (const row of page.querySelectorAll("[data-filter-row]")) {
    row.hidden = !clean(row.textContent).includes(term) || (specialty !== "Tất cả" && row.dataset.specialty !== specialty) || (status !== "Tất cả" && row.dataset.status !== status);
    if (!row.hidden) count++;
  }
  page.querySelector("[data-empty]").hidden = count > 0;
}

document.addEventListener("input", event => {
  if (event.target.name === "filter") filterRows();
});
document.addEventListener("change", event => {
  const control = event.target;
  if (["specialty-filter","status-filter"].includes(control.name)) filterRows();
  if (control.name === "show-password") {
    for (const pwd of control.form.querySelectorAll("[name=password], [name=repeat], [name=current]")) pwd.type = control.checked ? "text" : "password";
  }
  if (control.name === "new-role") page.querySelector("[data-doctor-link]").hidden = control.value !== "Bác sĩ";
  if (control.form?.hasAttribute("data-schedule-form")) page.querySelector("[data-preview]").hidden = true;
});
document.addEventListener("click", event => {
  if (event.target.closest("[data-close-dialog]")) modal.close();
  if (event.target.closest("[data-impact]")) page.querySelector("[data-impact-result]").hidden = false;
  if (event.target.closest("[data-apply-preview]")) {
    const result = page.querySelector("[data-result]");
    result.hidden = false;
    result.textContent = "Đã xác nhận phương án trong bản mẫu.";
  }
});
document.addEventListener("submit", event => {
  const form = event.target;
  event.preventDefault();
  if (form.dataset.auth === "login") return location.assign("index.html");
  if (form.dataset.auth === "register" || form.hasAttribute("data-password")) {
    const data = new FormData(form);
    if (data.get("password") !== data.get("repeat")) return feedback(form,"Hai ô mật khẩu mới phải giống nhau.",true);
    return feedback(form,form.dataset.auth === "register" ? "Đã tạo hồ sơ minh họa. Bạn có thể quay lại đăng nhập." : "Đã lưu mật khẩu mới trong bản mẫu.");
  }
  if (form.dataset.save) return feedback(form,form.dataset.save);
  page.querySelector("[data-preview-empty]").hidden = true;
  page.querySelector("[data-preview]").hidden = false;
  page.querySelector("[data-result]").hidden = true;
});
