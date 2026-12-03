"use strict";

const TODAY = "2026-12-03";
const NOW = new Date(`${TODAY}T08:30:00+07:00`).getTime();
const MINUTE = 60000;
const CONFIRMED = "Đã xác nhận";
const RECEIVED = "Đã tiếp nhận";
const CANCELED = "Đã hủy";
const NO_SHOW = "Không đến";
const people = [
  { id: "BN-2048", name: "Nguyễn Minh Anh", birth: "16/08/1994", phone: "0903 481 625" },
  { id: "BN-3150", name: "Trần Hoàng Long", birth: "04/12/1988", phone: "0908 614 235" },
  { id: "BN-3281", name: "Trần Hoàng Long", birth: "12/03/1997", phone: "0917 283 524" },
  { id: "BN-2193", name: "Phạm Ngọc Linh", birth: "21/09/1998", phone: "0982 631 407" }
];
const doctors = [
  { id: "ngoc", name: "Trần Bảo Ngọc", short: "BN", specialty: "Nội tổng quát", bio: "Khám và theo dõi các bệnh lý nội khoa thường gặp." },
  { id: "quan", name: "Lê Minh Quân", short: "MQ", specialty: "Nội tổng quát", bio: "Khám nội khoa và tư vấn theo dõi sức khỏe định kỳ." },
  { id: "huong", name: "Vũ Thu Hương", short: "TH", specialty: "Da liễu", bio: "Khám các bệnh lý da, tóc và móng." }
];
const visits = [
  { id: "AT-10479", person: "BN-2048", doctor: "huong", day: "2026-12-05", time: "14:00", status: CONFIRMED },
  { id: "AT-10482", person: "BN-2193", doctor: "ngoc", day: "2026-12-04", time: "09:00", status: CONFIRMED },
  { id: "AT-10461", person: "BN-2193", doctor: "ngoc", day: TODAY, time: "07:40", status: CONFIRMED },
  { id: "AT-10465", person: "BN-3150", doctor: "ngoc", day: TODAY, time: "08:20", status: CONFIRMED },
  { id: "AT-10467", person: "BN-3281", doctor: "ngoc", day: TODAY, time: "09:00", status: CONFIRMED },
  { id: "AT-10470", person: "BN-2048", doctor: "quan", day: TODAY, time: "07:00", status: RECEIVED }
];
const notices = [
  { id: "AT-10479", title: "Lịch khám Da liễu đã xác nhận", body: "Lịch AT-10479 với BS. Vũ Thu Hương đã xác nhận lúc 14:00 ngày 05/12/2026.", type: "Xác nhận" }
];
const profiles = {
  patient: { name: people[0].name, email: "minhanh@example.test", phone: people[0].phone },
  staff: { name: "Lê Thu Hà", email: "ha@example.test", phone: "0900 000 102" },
  doctor: { name: doctors[0].name, email: "baongoc@example.test", phone: "0900 000 103" },
  admin: { name: "Nguyễn Hải Nam", email: "hainam@example.test", phone: "0900 000 104" }
};
const nav = {
  patient: [["booking", "Đặt lịch khám", "＋"], ["visits", "Lịch hẹn của tôi", "▦"], ["notices", "Thông báo", "◇"], ["profile", "Hồ sơ cá nhân", "○"]],
  staff: [["queue", "Tiếp nhận hôm nay", "▤"], ["booking", "Đặt lịch hộ", "＋"], ["visits", "Tra cứu lịch hẹn", "⌕"], ["profile", "Hồ sơ cá nhân", "○"]],
  doctor: [["schedule", "Lịch làm việc", "▦"], ["visits", "Lịch khám của tôi", "▤"], ["profile", "Hồ sơ cá nhân", "○"]],
  admin: [["schedule", "Lịch làm việc", "▦"], ["profile", "Hồ sơ cá nhân", "○"]]
};
const roleLabels = { patient: "Bệnh nhân", staff: "Nhân viên tiếp nhận", doctor: "Bác sĩ", admin: "Quản trị viên" };
const extraSlots = new Set();
const closed = new Set(["ngoc|2026-12-04|07:00", "ngoc|2026-12-04|10:00"]);
const state = {
  role: "patient", page: "booking",
  booking: { doctor: "ngoc", day: "2026-12-04", time: null, step: 1, patient: null, move: null, result: null, reason: "", patientSearch: "" },
  visits: { selected: null, filter: "all", query: "", checked: false },
  schedule: { doctor: "ngoc", day: "2026-12-04", time: null, scope: "slot", mode: "close", preview: null, reason: "" },
  notice: 0, feedback: null
};
let nextVisit = 10483;
let dialogAction;

const screen = document.querySelector("#content");
const dialog = document.querySelector("#dialog");
const role = document.querySelector("#role");
const getDoctor = id => doctors.find(doctor => doctor.id === id);
const getPerson = id => people.find(person => person.id === id);
const getVisit = id => visits.find(visit => visit.id === id);
const key = (doctor, day, time) => `${doctor}|${day}|${time}`;
const start = (day, time) => new Date(`${day}T${time}:00+07:00`).getTime();
const occupier = status => [CONFIRMED, RECEIVED].includes(status);
const initials = name => name.split(" ").slice(-2).map(part => part[0]).join("");
const timeText = time => time ? time.replace(":", "h") : "Chưa chọn giờ";
const shortDay = day => day.split("-").slice(1).reverse().join("/");
const fullDay = day => day.split("-").reverse().join("/");
const normalize = text => text.toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "").replace(/đ/g, "d");
const escapeText = text => String(text ?? "").replace(/[&<>"']/g, symbol => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[symbol]));
const hours = (hour, length = 12) => Array.from({ length }, (_, index) => `${String(hour + Math.floor(index / 3)).padStart(2, "0")}:${["00", "20", "40"][index % 3]}`);
const mornings = hours(7);
const afternoons = hours(13);
const dates = [["Thứ Năm", TODAY], ["Thứ Sáu", "2026-12-04"], ["Thứ Bảy", "2026-12-05"], ["Chủ nhật", "2026-12-06"], ["Thứ Hai", "2026-12-07"]];

function appointmentStatus(status) {
  const tone = ({ [RECEIVED]: "received", [CANCELED]: "canceled", [NO_SHOW]: "late" })[status] || "";
  return `<span class="status ${tone}">${status}</span>`;
}

function hasShift(doctor, day, time) {
  if (extraSlots.has(key(doctor, day, time))) return true;
  return day !== "2026-12-06" && !(day === "2026-12-05" && doctor === "ngoc" && afternoons.includes(time));
}

function slotState(doctor, day, time, exclude = null) {
  if (!hasShift(doctor, day, time) || closed.has(key(doctor, day, time))) return "closed";
  if (visits.some(v => v.id !== exclude && v.doctor === doctor && v.day === day && v.time === time && occupier(v.status))) return "busy";
  return start(day, time) > NOW ? "open" : "past";
}

function selectedPerson() {
  return state.role === "staff" ? getPerson(state.booking.patient) : people[0];
}

function listSearch(person, search, extra = "") {
  const term = normalize(search).trim();
  if (!term) return true;
  return normalize(`${person.name} ${person.id} ${person.phone} ${extra}`).includes(term)
    || (/^\d[\d\s]*$/.test(term) && person.phone.replace(/\s/g, "").includes(term.replace(/\s/g, "")));
}

function announce(message) {
  document.querySelector("#announcement").textContent = message;
}

function feedbackText() {
  return state.feedback
    ? `<p class="banner ${state.feedback.tone}" role="${state.feedback.tone === "error" ? "alert" : "status"}">${escapeText(state.feedback.message)}</p>`
    : "";
}

function pageHeader(title, subtitle, context = "") {
  return `<div class="page-header">${context ? `<div class="context-line">${context}</div>` : ""}<h1>${title}</h1>${subtitle ? `<p>${subtitle}</p>` : ""}</div>`;
}

function datesGrid(action, selected, kind) {
  return `<div class="date-grid" aria-label="Chọn ngày khám">${dates.map(([weekday, day]) =>
    `<button type="button" class="date" data-action="${action}" data-id="${day}" aria-label="${weekday}, ${fullDay(day)}" aria-pressed="${day === selected}"><span>${day === TODAY && kind !== "booking" ? "Hôm nay" : weekday}</span><strong>${shortDay(day)}</strong></button>`
  ).join("")}</div>`;
}

function doctorFields(doctor, kind) {
  const selected = getDoctor(doctor);
  const filter = kind === "booking" ? doctors.filter(candidate => candidate.specialty === selected.specialty) : doctors;
  return `<div class="fields">
    ${kind === "booking" ? `<label class="field">Chuyên khoa<select id="specialty">${[...new Set(doctors.map(d => d.specialty))].map(name => `<option ${name === selected.specialty ? "selected" : ""}>${name}</option>`).join("")}</select></label>` : ""}
    <label class="field">Bác sĩ<select id="${kind}-doctor" ${state.role === "doctor" ? "disabled" : ""}>${filter.map(d => `<option value="${d.id}" ${d.id === doctor ? "selected" : ""}>BS. ${d.name}</option>`).join("")}</select></label>
  </div>`;
}

function personCard(person) {
  return `<div class="person"><span class="avatar" aria-hidden="true">${initials(person.name)}</span><div><strong>${escapeText(person.name)}</strong><small>${person.id}</small></div></div>`;
}

function bookingPatient() {
  if (state.role !== "staff") return "";
  const picked = selectedPerson();
  const matches = people.filter(p => listSearch(p, state.booking.patientSearch));
  return `<section class="panel">
    <div class="panel-heading"><h2>Hồ sơ bệnh nhân</h2>${picked ? `<button class="btn" type="button" data-action="clear-patient">Chọn lại</button>` : ""}</div>
    ${picked ? `${personCard(picked)}<p class="hint">Ngày sinh ${picked.birth} · ${picked.phone}</p>` : `
      <label class="search-field">Tên, mã hồ sơ hoặc số điện thoại <input id="patient-search" type="search" value="${escapeText(state.booking.patientSearch)}" autocomplete="off"></label>
      <div class="list">${matches.map(p => `<button class="list-button" type="button" data-action="choose-patient" data-id="${p.id}"><span><strong>${p.name}</strong><small>${p.id} · ${p.birth} · ${p.phone}</small></span><span class="status">Chọn</span></button>`).join("") || `<p class="empty">Không tìm thấy hồ sơ phù hợp.</p>`}</div>`}
  </section>`;
}

function bookingSlots() {
  const b = state.booking;
  return `<section class="panel"><div class="panel-heading"><h2>Chọn giờ khám</h2><small>20 phút mỗi lượt</small></div>
    ${[["Buổi sáng", mornings], ["Buổi chiều", afternoons]].map(([label, times]) => {
      const open = times.filter(time => slotState(b.doctor, b.day, time, b.move) === "open").length;
      return `<div class="slot-group"><div class="slot-heading"><h3>${label}</h3><small>${open ? `${open} giờ trống` : "Không còn giờ trống"}</small></div><div class="slots">
      ${times.map(time => {
        const available = slotState(b.doctor, b.day, time, b.move) === "open";
        return `<button type="button" class="slot" data-action="booking-time" data-id="${time}" aria-label="${time}${available ? "" : ", không khả dụng"}" aria-pressed="${b.time === time}" ${available ? "" : "disabled"}>${time}</button>`;
      }).join("")}</div></div>`;
    }).join("")}
  </section>`;
}

function bookingSummary(review) {
  const b = state.booking;
  const doctor = getDoctor(b.doctor);
  const patient = selectedPerson();
  return `<aside class="panel summary" aria-label="Lịch đang chọn">
    <h2>${review ? "Thông tin xác nhận" : "Lịch đang chọn"}</h2>
    <div class="person"><span class="avatar" aria-hidden="true">${doctor.short}</span><div><strong>BS. ${doctor.name}</strong><small>${doctor.specialty}</small></div></div>
    <dl><div><dt>Người khám</dt><dd>${patient ? escapeText(patient.name) : "Chưa chọn hồ sơ"}</dd></div><div><dt>Ngày khám</dt><dd>${fullDay(b.day)}</dd></div><div><dt>Giờ khám</dt><dd>${b.time || "Chưa chọn giờ"}</dd></div></dl>
    <button class="btn btn-primary" type="button" data-action="${review ? "confirm-booking" : "review-booking"}" ${!b.time || !patient ? "disabled" : ""}>${review ? b.move ? "Xác nhận đổi lịch" : "Xác nhận đặt lịch" : "Xem lại lịch hẹn"}</button>
    <p class="hint">Giờ khám được kiểm tra lại khi xác nhận.</p>
  </aside>`;
}

function bookingPage() {
  const b = state.booking;
  const doctor = getDoctor(b.doctor);
  const currentVisit = b.move ? getVisit(b.move) : null;
  const title = b.move ? "Đổi lịch hẹn" : state.role === "staff" ? "Đặt lịch hộ" : "Đặt lịch khám";
  const stepper = `<ol class="steps" aria-label="Tiến độ đặt lịch">${["Chọn lịch", "Xác nhận", "Hoàn tất"].map((step, index) =>
    `<li ${b.step === index + 1 ? 'aria-current="step"' : ""}><b aria-hidden="true">${index + 1}</b>${step}</li>`).join("")}</ol>`;
  if (b.step === 3) {
    const visit = getVisit(b.result);
    return `${pageHeader(title, "")}${stepper}<section class="panel summary profile-form">
      <p class="status">Đã xác nhận</p><h2 class="spaced">${b.move ? "Đã đổi lịch hẹn" : "Đã đặt lịch hẹn"}</h2>
      <dl><div><dt>Mã lịch</dt><dd>${visit.id}</dd></div><div><dt>Giờ khám</dt><dd>${visit.time} · ${fullDay(visit.day)}</dd></div><div><dt>Bác sĩ</dt><dd>BS. ${doctor.name}</dd></div></dl>
      <button class="btn btn-primary" data-action="open-visit" data-id="${visit.id}" type="button">Xem chi tiết lịch</button>
    </section>`;
  }
  return `${pageHeader(title, b.step === 1 ? "Chọn bác sĩ, ngày và giờ phù hợp." : "Kiểm tra người khám, bác sĩ và giờ trước khi xác nhận.")}${stepper}
    <div class="workspace"><div class="column">${feedbackText()}
      ${b.step === 1 ? `${bookingPatient()}<section class="panel">
        <div class="panel-heading"><h2>Bác sĩ và ngày khám</h2></div>${doctorFields(b.doctor, "booking")}
        <p class="doctor-info">${doctor.bio}</p><h3 class="date-title">Ngày khám</h3>${datesGrid("booking-day", b.day, "booking")}
        </section>${bookingSlots()}`
      : `<section class="panel"><h2>Người khám</h2><div class="spaced">${personCard(selectedPerson())}</div>
        ${currentVisit ? `<dl class="compact-dl"><div><dt>Lịch hiện tại</dt><dd>${fullDay(currentVisit.day)} · ${currentVisit.time} · BS. ${getDoctor(currentVisit.doctor).name}</dd></div><div><dt>Giờ đề xuất</dt><dd>${fullDay(b.day)} · ${b.time} · BS. ${doctor.name}</dd></div></dl>` : ""}
        ${b.move && state.role === "staff" ? `<label class="field spaced">Lý do hỗ trợ đổi lịch <textarea id="booking-reason" rows="3" required>${escapeText(b.reason)}</textarea></label>` : ""}
        <div class="button-row"><button class="btn" type="button" data-action="back-booking">Quay lại chọn giờ</button></div></section>`}
    </div>${bookingSummary(b.step === 2)}</div>`;
}

function visitRows(queue) {
  const vState = state.visits;
  const allowed = visits.filter(visit => {
    if (queue && visit.day !== TODAY) return false;
    if (state.role === "patient" && visit.person !== people[0].id) return false;
    if (state.role === "doctor" && visit.doctor !== doctors[0].id) return false;
    if (vState.filter === "waiting" && (visit.status !== CONFIRMED || NOW >= start(visit.day, visit.time) + 20 * MINUTE)) return false;
    if (vState.filter === "late" && (visit.status !== CONFIRMED || NOW < start(visit.day, visit.time) + 20 * MINUTE)) return false;
    return listSearch(getPerson(visit.person), vState.query, visit.id);
  });
  return allowed.sort((a, b) => queue ? start(a.day, a.time) - start(b.day, b.time) : start(b.day, b.time) - start(a.day, a.time));
}

function canChange(visit) {
  const lead = start(visit.day, visit.time) - NOW;
  return visit.status === CONFIRMED && (state.role === "patient" && lead >= 120 * MINUTE || state.role === "staff" && lead > 0);
}

function visitPanel(visit, queue) {
  if (!visit) return `<aside class="panel summary"><h2>Chi tiết lịch hẹn</h2><p class="empty">Chọn một lịch để xem chi tiết.</p></aside>`;
  const person = getPerson(visit.person);
  const isLate = start(visit.day, visit.time) + 20 * MINUTE <= NOW;
  const open = visit.status === CONFIRMED;
  return `<aside class="panel summary"><div class="panel-heading"><h2>${visit.id}</h2>${appointmentStatus(visit.status)}</div>
    ${personCard(person)}
    <dl><div><dt>Ngày sinh</dt><dd>${person.birth}</dd></div><div><dt>Ngày, giờ</dt><dd>${fullDay(visit.day)} · ${visit.time}</dd></div><div><dt>Bác sĩ</dt><dd>BS. ${getDoctor(visit.doctor).name}</dd></div></dl>
    ${queue && open ? `
      ${isLate ? '<p class="banner warning">Lịch đã qua giờ kết thúc.</p>' : ""}
      <label class="checkline"><input type="checkbox" id="patient-checked" ${state.visits.checked ? "checked" : ""}><span>Đã đối chiếu đúng người và đúng lịch</span></label>
      <button type="button" class="btn ${isLate ? "btn-danger" : "btn-primary"}" data-action="${isLate ? "no-show" : "receive"}" data-id="${visit.id}" ${state.visits.checked ? "" : "disabled"}>${isLate ? "Ghi nhận không đến" : "Tiếp nhận"}</button>`
    : !queue && canChange(visit) ? `<div class="button-row"><button class="btn btn-primary" data-action="move-visit" data-id="${visit.id}" type="button">Đổi lịch</button><button class="btn" data-action="cancel-visit" data-id="${visit.id}" type="button">Hủy lịch</button></div>` : ""}
  </aside>`;
}

function visitPage(queue) {
  const rows = visitRows(queue);
  const selected = rows.find(visit => visit.id === state.visits.selected);
  const title = queue ? "Tiếp nhận hôm nay" : nav[state.role].find(([id]) => id === "visits")?.[1] || "Lịch hẹn";
  return `${pageHeader(title, queue ? "Đối chiếu hồ sơ và giờ khám trước khi cập nhật." : "", queue ? `${fullDay(TODAY)} · 08:30` : "")}
    <div class="workspace"><div class="column">${feedbackText()}<section class="panel">
      <div class="panel-heading"><h2>Danh sách lịch</h2><small>${rows.length} lịch</small></div>
      ${state.role === "staff" ? `<label class="search-field">Tìm theo tên, số điện thoại hoặc mã lịch<input id="visit-search" type="search" value="${escapeText(state.visits.query)}" autocomplete="off"></label>` : ""}
      ${queue ? `<div class="filter-row" aria-label="Lọc lịch">${[["all","Tất cả"],["waiting","Chờ tiếp nhận"],["late","Đã quá giờ"]].map(([id,label]) =>
        `<button type="button" class="btn" data-action="visit-filter" data-id="${id}" aria-pressed="${state.visits.filter === id}">${label}</button>`
      ).join("")}</div>` : ""}
      <div class="list">${rows.map(visit => `<button type="button" class="list-button" data-action="select-visit" data-id="${visit.id}" aria-pressed="${visit.id === selected?.id}">
        <span><strong>${visit.time} · ${escapeText(getPerson(visit.person).name)}</strong><small>${visit.id} · ${fullDay(visit.day)} · BS. ${getDoctor(visit.doctor).name}</small></span>${appointmentStatus(visit.status)}
      </button>`).join("") || '<p class="empty">Không có lịch phù hợp với bộ lọc.</p>'}</div>
    </section></div>${visitPanel(selected, queue)}</div>`;
}

function affectedSchedule() {
  const s = state.schedule;
  const times = s.scope === "morning" ? mornings : s.scope === "afternoon" ? afternoons : s.time ? [s.time] : [];
  const existing = times.filter(time => hasShift(s.doctor, s.day, time));
  const changed = s.mode === "add" ? times : existing.filter(time => (s.mode === "open") === closed.has(key(s.doctor, s.day, time)));
  const occupied = visits.filter(visit => visit.doctor === s.doctor && visit.day === s.day && times.includes(visit.time) && occupier(visit.status));
  let issue = "";
  if (!times.length) issue = "Chọn một khung hoặc cả buổi.";
  else if (times.some(time => start(s.day, time) <= NOW)) issue = "Phạm vi có giờ đã bắt đầu.";
  else if (s.mode === "add" && (s.scope === "slot" || existing.length)) issue = "Chọn cả buổi chưa có ca để bổ sung.";
  else if (s.mode !== "add" && !existing.length) issue = "Phạm vi chưa có ca làm việc.";
  else if (s.mode === "close" && occupied.length) issue = "Phạm vi có lịch hẹn đang chiếm chỗ.";
  else if (!changed.length) issue = s.mode === "open" ? "Các khung trong phạm vi đã mở." : "Các khung trong phạm vi đã đóng.";
  return { times: changed, occupied, issue };
}

function schedulePage() {
  const s = state.schedule;
  const admin = state.role === "admin";
  const options = [["close", "Đóng giờ"], ["open", "Mở lại"], ["add", "Bổ sung ca"]];
  const preview = s.preview;
  const scope = s.scope === "morning" ? "Cả buổi sáng" : s.scope === "afternoon" ? "Cả buổi chiều" : s.time || "Chưa chọn giờ";
  const statusLabel = { open: "Còn trống", busy: "Có lịch", closed: "Đã đóng hoặc chưa có ca", past: "Đã qua giờ" };
  const statusShort = { open: "Trống", busy: "Có lịch", closed: "Đã đóng", past: "Đã qua" };
  return `${pageHeader("Lịch làm việc", admin ? "Chọn bác sĩ, ngày và phạm vi cần điều chỉnh." : "Xem ca làm việc và tình trạng các khung giờ.")}${admin ? "" : feedbackText()}
    <div class="workspace"><div class="column">${admin ? feedbackText() : ""}<section class="panel">
      <div class="panel-heading"><h2>Ca theo ngày</h2></div>${doctorFields(s.doctor, "schedule")}
      <h3 class="date-title">Ngày làm việc</h3>${datesGrid("schedule-day", s.day, "schedule")}
    </section><section class="panel"><div class="panel-heading"><h2>Khung giờ · ${shortDay(s.day)}</h2><small>20 phút mỗi lượt</small></div>
      ${[["Sáng", mornings], ["Chiều", afternoons]].map(([label, times]) => `<div class="slot-group">
        <div class="slot-heading"><h3>${label}</h3>${admin ? `<button class="btn" type="button" data-action="schedule-scope" data-id="${label === "Sáng" ? "morning" : "afternoon"}">Chọn cả buổi</button>` : ""}</div>
        <div class="slots">${times.map(time => {
          const status = slotState(s.doctor, s.day, time);
          const className = `slot schedule-label state-${status}`;
          const shortStatus = hasShift(s.doctor, s.day, time) ? statusShort[status] : "Chưa có ca";
          const highlighted = s.time === time || s.scope === "morning" && mornings.includes(time) || s.scope === "afternoon" && afternoons.includes(time);
          return admin
            ? `<button class="${className}" type="button" data-action="schedule-slot" data-id="${time}" aria-label="${time}, ${statusLabel[status]}" aria-pressed="${highlighted}">${time}<small>${shortStatus}</small></button>`
            : `<span class="${className}">${time}<small>${shortStatus}</small></span>`;
        }).join("")}</div></div>`).join("")}
      <div class="filter-row spaced" aria-label="Trạng thái khung giờ"><span class="status">Còn trống</span> <span class="status late">Có lịch</span> <span class="status closed">Đã đóng hoặc chưa có ca</span></div>
    </section></div>
    ${admin ? `<aside class="panel summary"><h2>Phương án thay đổi</h2>
      <div class="filter-row">${options.map(([id,label]) => `<button class="btn" type="button" data-action="schedule-mode" data-id="${id}" aria-pressed="${s.mode === id}">${label}</button>`).join("")}</div>
      <dl><div><dt>Bác sĩ</dt><dd>BS. ${getDoctor(s.doctor).name}</dd></div><div><dt>Ngày</dt><dd>${fullDay(s.day)}</dd></div><div><dt>Phạm vi</dt><dd>${scope}</dd></div></dl>
      ${s.mode !== "add" ? `<label class="field">Lý do <textarea id="schedule-reason" rows="2" required>${escapeText(s.reason)}</textarea></label>` : ""}
      <div class="button-row"><button class="btn ${preview ? "" : "btn-primary"}" data-action="preview-schedule" type="button">Xem ảnh hưởng</button></div>
      ${preview ? `<div class="spaced"><p class="banner ${preview.issue ? "warning" : ""}" role="status">${preview.issue || `${preview.times.length} khung trong phương án. Không có lịch bị chặn.`}</p>
        ${preview.occupied.length && s.mode === "close" ? `<ul>${preview.occupied.map(visit => `<li>${visit.id} · ${visit.time} · ${visit.status}</li>`).join("")}</ul>` : ""}
        ${preview.issue ? "" : '<div class="button-row"><button class="btn btn-primary" data-action="apply-schedule" type="button">Xác nhận áp dụng</button></div>'}
      </div>` : ""}
    </aside>` : ""}</div>`;
}

function noticesPage() {
  const notice = notices[state.notice];
  return `${pageHeader("Thông báo", "Xem nội dung và mở lịch liên quan.")}<div class="workspace">
    <section class="panel"><div class="panel-heading"><h2>Hộp thư</h2></div><div class="list notice-list">${notices.map((n, index) =>
      `<button type="button" class="list-button" data-action="open-notice" data-id="${index}" aria-pressed="${index === state.notice}"><span class="avatar" aria-hidden="true">◇</span><span><strong>${n.title}</strong><small>${n.id} · ${n.type}</small></span></button>`
    ).join("")}</div></section>
    <aside class="panel summary"><h2>${notice.title}</h2><p class="spaced">${notice.body}</p><div class="button-row"><button class="btn btn-primary" type="button" data-action="open-visit" data-id="${notice.id}">Xem lịch liên quan</button></div></aside></div>`;
}

function profilePage() {
  const profile = profiles[state.role];
  return `${pageHeader("Hồ sơ cá nhân", "")}<div class="column profile-form">${feedbackText()}<form class="panel" id="profile-form">
    <div class="panel-heading"><h2>Thông tin liên hệ</h2></div><div class="fields">
    <label class="field wide">Tên hiển thị<input name="name" value="${escapeText(profile.name)}" required maxlength="120"></label>
    <label class="field">Email<input name="email" type="email" value="${escapeText(profile.email)}" maxlength="254"></label>
    <label class="field">Số điện thoại<input name="phone" type="tel" value="${escapeText(profile.phone)}" maxlength="20"></label>
    </div><div class="button-row"><button class="btn btn-primary" type="submit">Lưu thông tin</button></div>
  </form></div>`;
}

function render() {
  document.querySelector("#navigation").innerHTML = nav[state.role].map(([id,label,glyph]) =>
    `<button type="button" class="nav-button" data-action="page" data-id="${id}" ${id === state.page ? 'aria-current="page"' : ""}><span class="nav-glyph" aria-hidden="true">${glyph}</span><span>${label}</span></button>`
  ).join("");
  const profile = profiles[state.role];
  document.querySelector("#identity").innerHTML = `<span class="avatar" aria-hidden="true">${initials(profile.name)}</span><div><strong>${escapeText(profile.name)}</strong><small>${roleLabels[state.role]}</small></div>`;
  const pages = { booking: bookingPage, queue: () => visitPage(true), visits: () => visitPage(false), schedule: schedulePage, notices: noticesPage, profile: profilePage };
  screen.innerHTML = `<div class="page">${pages[state.page]()}</div>`;
}

function fail(message) {
  state.feedback = { tone: "error", message };
}

function success(message) {
  state.feedback = { tone: "", message };
  announce(message);
}

function navigate(page) {
  state.page = page;
  state.feedback = null;
  state.visits = { selected: null, filter: "all", query: "", checked: false };
  if (page === "booking" && state.booking.step === 3) {
    Object.assign(state.booking, { step: 1, time: null, move: null, result: null });
  }
  render();
  screen.focus();
}

function changeRole() {
  const previous = state.role;
  state.role = role.value;
  if (previous === "staff" || state.role === "staff") {
    Object.assign(state.booking, { patient: null, patientSearch: "", move: null, reason: "", step: 1, time: null });
  }
  if (state.role === "doctor") state.schedule.doctor = doctors[0].id;
  state.schedule.preview = null;
  navigate(nav[state.role][0][0]);
}

function book() {
  const b = state.booking;
  const person = selectedPerson();
  const previous = b.move ? getVisit(b.move) : null;
  const pickedStart = start(b.day, b.time);
  if (!person || !b.time) return;
  if (previous && !canChange(previous)) {
    fail("Lịch hiện tại đã qua hạn đổi hoặc vừa đổi trạng thái.");
    return;
  }
  if (previous && state.role === "staff" && !b.reason.trim()) {
    fail("Nhập lý do hỗ trợ đổi lịch.");
    return;
  }
  if (previous && key(previous.doctor, previous.day, previous.time) === key(b.doctor, b.day, b.time)) {
    state.feedback = { tone: "", message: "Bạn đã chọn giờ hiện tại. Lịch hẹn được giữ nguyên." };
    return;
  }
  if (slotState(b.doctor, b.day, b.time, b.move) !== "open") {
    b.step = 1;
    b.time = null;
    fail("Giờ vừa chọn đã hết chỗ hoặc không còn mở. Hãy chọn một giờ khác.");
    return;
  }
  const overlapping = visits.some(v => v.id !== b.move && v.person === person.id && occupier(v.status)
    && start(v.day, v.time) < pickedStart + 20 * MINUTE && pickedStart < start(v.day, v.time) + 20 * MINUTE);
  if (overlapping) {
    b.step = 1;
    b.time = null;
    fail("Người khám đã có lịch giao với giờ vừa chọn. Hãy chọn giờ khác.");
    return;
  }
  const visit = previous || { id: `AT-${nextVisit++}`, person: person.id, status: CONFIRMED };
  Object.assign(visit, { doctor: b.doctor, day: b.day, time: b.time });
  if (!previous) visits.push(visit);
  if (person.id === people[0].id) {
    notices.unshift({ id: visit.id, title: previous ? "Lịch khám đã được đổi" : "Lịch khám đã xác nhận", type: previous ? "Đổi lịch" : "Xác nhận",
      body: `Lịch ${visit.id} với BS. ${getDoctor(visit.doctor).name} vào ${visit.time} ngày ${fullDay(visit.day)}.` });
    state.notice = 0;
  }
  b.result = visit.id;
  b.step = 3;
  announce(previous ? "Đã đổi lịch hẹn." : "Đã đặt lịch hẹn.");
}

function openDialog(title, message, actionLabel, action, requireReason = false) {
  dialogAction = action;
  dialog.innerHTML = `<form id="dialog-form"><h2 id="dialog-title">${title}</h2><p>${escapeText(message)}</p>
    ${requireReason ? '<label class="field">Lý do hỗ trợ<textarea name="reason" required rows="3"></textarea></label>' : ""}
    <div class="button-row"><button class="btn" type="button" data-action="dismiss-dialog">Quay lại</button>
      <button class="btn ${actionLabel === "Tiếp nhận" ? "btn-primary" : "btn-danger"}" type="submit">${actionLabel}</button></div></form>`;
  dialog.showModal();
  dialog.querySelector("button").focus();
}

function adjustVisit(action, id) {
  const visit = getVisit(id);
  const person = getPerson(visit.person);
  if (action !== "cancel-visit" && !state.visits.checked) return;
  const label = action === "receive" ? "Tiếp nhận" : action === "no-show" ? "Ghi nhận không đến" : "Hủy lịch";
  const requireReason = action === "cancel-visit" && state.role === "staff";
  openDialog(label, `${person.name} · ${visit.id} · ${visit.time} ngày ${fullDay(visit.day)}`, label, () => {
    if (action === "cancel-visit" && !canChange(visit)) {
      fail("Lịch đã qua hạn hủy hoặc vừa đổi trạng thái.");
      return;
    }
    if (action !== "cancel-visit" && (visit.status !== CONFIRMED || visit.day !== TODAY
        || (action === "receive") !== (NOW < start(visit.day, visit.time) + 20 * MINUTE))) {
      fail("Trạng thái hoặc thời điểm của lịch không còn phù hợp.");
      return;
    }
    visit.status = action === "receive" ? RECEIVED : action === "no-show" ? NO_SHOW : CANCELED;
    if (visit.status === CANCELED && person.id === people[0].id) {
      notices.unshift({ id, title: "Lịch khám đã hủy", type: "Hủy lịch", body: `Lịch ${id} lúc ${visit.time} ngày ${fullDay(visit.day)} đã hủy.` });
      state.notice = 0;
    }
    state.visits.checked = false;
    success(`${visit.status} · ${id}.`);
  }, requireReason);
}

function applySchedule() {
  const s = state.schedule;
  const preview = s.preview;
  const now = affectedSchedule();
  if (!preview || now.issue || now.times.join() !== preview.times.join()) {
    s.preview = now;
    fail(now.issue || "Phạm vi đã thay đổi. Xem lại phương án trước khi áp dụng.");
    return;
  }
  if (s.mode !== "add" && !s.reason.trim()) {
    fail("Nhập lý do điều chỉnh.");
    return;
  }
  for (const time of now.times) {
    const slot = key(s.doctor, s.day, time);
    if (s.mode === "close") closed.add(slot);
    if (s.mode === "open") closed.delete(slot);
    if (s.mode === "add") extraSlots.add(slot);
  }
  s.preview = null;
  s.reason = "";
  success(`${s.mode === "close" ? "Đã đóng" : s.mode === "open" ? "Đã mở" : "Đã bổ sung"} phạm vi đã xác nhận ngày ${fullDay(s.day)}.`);
}

function selectAppointment(id) {
  navigate("visits");
  state.visits.selected = id;
  render();
}

const actions = {
  page: id => { navigate(id); return false; },
  "booking-day": id => { Object.assign(state.booking, { day: id, time: null }); },
  "booking-time": id => { state.booking.time = id; },
  "choose-patient": id => { Object.assign(state.booking, { patient: id, patientSearch: "" }); },
  "clear-patient": () => { state.booking.patient = null; },
  "review-booking": () => { state.booking.step = 2; },
  "back-booking": () => { state.booking.step = 1; },
  "confirm-booking": book,
  "open-visit": selectAppointment,
  "select-visit": id => { Object.assign(state.visits, { selected: id, checked: false }); },
  "visit-filter": id => { Object.assign(state.visits, { filter: id, selected: null, checked: false }); },
  "move-visit": id => {
    const visit = getVisit(id);
    if (!canChange(visit)) return;
    Object.assign(state.booking, { move: id, doctor: visit.doctor, day: visit.day, time: null, reason: "", patient: visit.person, step: 1 });
    state.page = "booking";
  },
  "cancel-visit": id => { adjustVisit("cancel-visit", id); return false; },
  "receive": id => { adjustVisit("receive", id); return false; },
  "no-show": id => { adjustVisit("no-show", id); return false; },
  "dismiss-dialog": () => { dialog.close(); return false; },
  "open-notice": id => { state.notice = Number(id); },
  "schedule-day": id => { Object.assign(state.schedule, { day: id, time: null, preview: null }); },
  "schedule-slot": id => { Object.assign(state.schedule, { time: id, scope: "slot", preview: null }); },
  "schedule-scope": id => { Object.assign(state.schedule, { scope: id, time: null, preview: null }); },
  "schedule-mode": id => { Object.assign(state.schedule, { mode: id, preview: null }); },
  "preview-schedule": () => { state.schedule.preview = affectedSchedule(); },
  "apply-schedule": applySchedule
};

document.addEventListener("click", event => {
  const target = event.target.closest("button[data-action]");
  if (!target || target.disabled) return;
  const action = target.dataset.action;
  if (!Object.hasOwn(actions, action)) return;
  const scope = state.page;
  const stage = state.booking.step;
  state.feedback = null;
  if (actions[action](target.dataset.id) === false) return;
  render();
  if (scope !== state.page || stage !== state.booking.step || action === "open-visit") {
    screen.focus();
  } else {
    const controls = Array.from(screen.querySelectorAll("button[data-action]"));
    const replacement = controls.find(button => !button.disabled && button.dataset.action === action && button.dataset.id === target.dataset.id);
    if (replacement) replacement.focus();
    else screen.focus();
  }
});

function renderWithFocus(id) {
  const previous = document.getElementById(id);
  const caret = previous?.selectionStart;
  render();
  const next = document.getElementById(id);
  next?.focus();
  if (typeof caret === "number") next?.setSelectionRange(caret, caret);
}

document.addEventListener("change", event => {
  const input = event.target;
  if (input === role) return changeRole();
  if (input.id === "specialty") state.booking.doctor = doctors.find(d => d.specialty === input.value).id;
  else if (input.id === "booking-doctor") state.booking.doctor = input.value;
  else if (input.id === "schedule-doctor") Object.assign(state.schedule, { doctor: input.value, time: null, preview: null });
  else if (input.id === "patient-checked") state.visits.checked = input.checked;
  else return;
  if (input.id === "specialty" || input.id === "booking-doctor") state.booking.time = null;
  state.feedback = null;
  renderWithFocus(input.id);
});

document.addEventListener("input", event => {
  const input = event.target;
  switch (input.id) {
    case "patient-search":
      state.booking.patientSearch = input.value;
      renderWithFocus(input.id);
      break;
    case "visit-search":
      Object.assign(state.visits, { query: input.value, selected: null, checked: false });
      renderWithFocus(input.id);
      break;
    case "booking-reason":
      state.booking.reason = input.value;
      break;
    case "schedule-reason":
      state.schedule.reason = input.value;
      break;
  }
});

document.addEventListener("submit", event => {
  const form = event.target;
  if (form.id !== "dialog-form" && form.id !== "profile-form") return;
  event.preventDefault();
  const data = new FormData(form);
  if (form.id === "dialog-form") {
    const reason = data.get("reason");
    if (reason !== null && !String(reason).trim()) {
      const input = form.elements.reason;
      input.setCustomValidity("Nhập lý do hỗ trợ.");
      input.reportValidity();
      input.addEventListener("input", () => input.setCustomValidity(""), { once: true });
      return;
    }
    dialog.close();
    dialogAction?.();
    dialogAction = null;
  } else {
    const name = String(data.get("name")).trim();
    if (name) {
      Object.assign(profiles[state.role], { name, email: data.get("email"), phone: data.get("phone") });
      success("Đã lưu thông tin cá nhân.");
    } else {
      fail("Nhập tên hiển thị.");
    }
  }
  render();
  screen.focus();
});

render();
