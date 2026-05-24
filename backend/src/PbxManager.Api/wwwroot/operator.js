const tokenKey = "pbx_token";
let activeCalls = [];
let selectedUuid = null;

function token() {
  return localStorage.getItem(tokenKey);
}

function headers() {
  const h = { "Content-Type": "application/json" };
  if (token()) h.Authorization = `Bearer ${token()}`;
  return h;
}

function setConnection(ok) {
  const state = document.getElementById("connectionState");
  const text = state.querySelector("span");
  state.classList.toggle("ok", ok);
  text.innerText = ok ? "API bagli" : "API bekleniyor";
  document.getElementById("apiHealthText").innerText = ok ? "Calisiyor" : "Bekleniyor";
}

async function api(path, options = {}) {
  const res = await fetch(path, {
    ...options,
    headers: { ...headers(), ...(options.headers || {}) }
  });
  setConnection(true);
  if (!res.ok) throw new Error(`API ${res.status}`);
  if (res.status === 202 || res.status === 204) return null;
  return res.json();
}

function setPhone(text, mode = "", detail = "Aktif cagri yok") {
  const state = document.getElementById("phoneState");
  state.className = `phone-state ${mode}`;
  state.innerText = text;
  document.getElementById("currentCallText").innerText = detail;
}

function showConsole() {
  document.getElementById("loginPanel").classList.add("hidden");
  document.getElementById("consolePanel").classList.remove("hidden");
  loadAll();
}

function showLogin() {
  document.getElementById("consolePanel").classList.add("hidden");
  document.getElementById("loginPanel").classList.remove("hidden");
}

async function login(e) {
  e.preventDefault();
  try {
    const data = await api("/api/auth/login", {
      method: "POST",
      body: JSON.stringify({
        username: document.getElementById("username").value,
        password: document.getElementById("password").value
      })
    });
    localStorage.setItem(tokenKey, data.accessToken);
    document.getElementById("loginMessage").innerText = "";
    showConsole();
  } catch {
    document.getElementById("loginMessage").innerText = "Giris basarisiz. API ve veritabani calisiyor mu?";
    setConnection(false);
  }
}

function logout() {
  localStorage.removeItem(tokenKey);
  showLogin();
}

function agent() {
  return document.getElementById("agentExtension").value || "1000";
}

async function startCall() {
  const target = document.getElementById("dialNumber").value.trim();
  if (!target) return;

  setPhone("Araniyor", "calling", `${agent()} -> ${target}`);
  await api("/api/calls/originate", {
    method: "POST",
    body: JSON.stringify({ caller: agent(), callee: target })
  });
  await loadAll();
}

async function answer(uuid) {
  selectedUuid = uuid;
  await api(`/api/calls/${uuid}/answer`, { method: "POST" });
  setPhone("Cagrida", "active", `UUID ${uuid}`);
  await loadAll();
}

async function selectCall(uuid) {
  selectedUuid = uuid;
  setPhone("Secildi", "active", `UUID ${uuid}`);
}

async function hangup(uuid = selectedUuid) {
  uuid = uuid || activeCalls[0]?.uuid;
  if (!uuid) return;
  await api(`/api/calls/${uuid}/hangup`, { method: "POST" });
  selectedUuid = null;
  setPhone("Hazir");
  await loadAll();
}

async function transfer() {
  const target = document.getElementById("transferTarget").value.trim();
  if (!selectedUuid || !target) return;
  await api(`/api/calls/${selectedUuid}/transfer`, {
    method: "POST",
    body: JSON.stringify({ destination: target })
  });
  await loadAll();
}

async function loadDashboard() {
  const d = await api("/api/dashboard");
  document.getElementById("activeCalls").innerText = d.activeCalls ?? 0;
  document.getElementById("dailyCalls").innerText = d.dailyCalls ?? 0;
  document.getElementById("successfulCalls").innerText = d.successfulCalls ?? 0;
  document.getElementById("activeQueues").innerText = d.activeQueues ?? 0;
}

function renderIncoming(calls) {
  const list = document.getElementById("incomingCalls");
  const incoming = calls.filter(c => c.callee === agent() || String(c.status).toLowerCase() === "ringing");
  document.getElementById("incomingCount").innerText = incoming.length;
  list.innerHTML = incoming.length
    ? incoming.map(c => `
      <div class="row">
        <div><strong>${c.caller}</strong><span>${c.callee} araniyor</span></div>
        <button type="button" onclick="answer('${c.uuid}')">Cevapla</button>
      </div>`).join("")
    : `<div class="empty">Gelen cagri yok.</div>`;
}

async function loadCalls() {
  const rows = document.getElementById("activeCallRows");
  activeCalls = await api("/api/calls/active");
  renderIncoming(activeCalls);
  rows.innerHTML = activeCalls.length
    ? activeCalls.map(c => `
      <tr>
        <td class="uuid">${c.uuid}</td>
        <td>${c.caller}</td>
        <td>${c.callee}</td>
        <td>${c.status}</td>
        <td class="small-actions">
          <button type="button" onclick="selectCall('${c.uuid}')">Sec</button>
          <button type="button" onclick="answer('${c.uuid}')">Al</button>
          <button type="button" onclick="hangup('${c.uuid}')">Kapat</button>
        </td>
      </tr>`).join("")
    : `<tr><td colspan="5">Aktif cagri yok.</td></tr>`;
}

async function loadExtensions() {
  const list = document.getElementById("extensionList");
  const select = document.getElementById("agentExtension");
  const exts = await api("/api/extensions");
  const current = select.value;

  if (exts.length) {
    select.innerHTML = exts.map(e => `<option value="${e.extensionNumber}">${e.extensionNumber} - ${e.displayName}</option>`).join("");
    if ([...select.options].some(o => o.value === current)) select.value = current;
  }

  list.innerHTML = exts.length
    ? exts.map(e => `
      <div class="row">
        <div><strong>${e.extensionNumber}</strong><span>${e.displayName} / ${e.isActive ? "Aktif" : "Pasif"}</span></div>
        <button type="button" onclick="dial('${e.extensionNumber}')">Ara</button>
      </div>`).join("")
    : `<div class="empty">Dahili kaydi yok.</div>`;
}

async function addExtension(e) {
  e.preventDefault();
  await api("/api/extensions", {
    method: "POST",
    body: JSON.stringify({
      extensionNumber: document.getElementById("extensionNumber").value,
      displayName: document.getElementById("displayName").value,
      password: document.getElementById("sipPassword").value,
      userId: null
    })
  });
  e.target.reset();
  document.getElementById("sipPassword").value = "123456";
  await loadExtensions();
}

async function loadQueues() {
  const list = document.getElementById("queueList");
  const queues = await api("/api/queues");
  list.innerHTML = queues.length
    ? queues.map(q => `
      <div class="row">
        <div><strong>${q.queueName}</strong><span>${q.strategy} / timeout ${q.timeout}s</span></div>
        <span>${q.isActive ? "Aktif" : "Pasif"}</span>
      </div>`).join("")
    : `<div class="empty">Queue kaydi yok.</div>`;
}

async function addQueue(e) {
  e.preventDefault();
  await api("/api/queues", {
    method: "POST",
    body: JSON.stringify({
      queueName: document.getElementById("queueName").value,
      strategy: document.getElementById("queueStrategy").value,
      timeout: 30,
      maxWaitTime: 300
    })
  });
  e.target.reset();
  await loadQueues();
  await loadDashboard();
}

async function loadCdr() {
  const list = document.getElementById("cdrList");
  const records = await api("/api/cdr");
  list.innerHTML = records.length
    ? records.slice(0, 8).map(r => `
      <div class="row">
        <div><strong>${r.caller} -> ${r.callee}</strong><span>${r.callStatus} / ${r.duration}s / ${r.hangupCause || "-"}</span></div>
        <span>${new Date(r.startTime).toLocaleString()}</span>
      </div>`).join("")
    : `<div class="empty">CDR kaydi yok.</div>`;
}

async function loadRecordings() {
  const list = document.getElementById("recordingList");
  const recordings = await api("/api/recordings");
  list.innerHTML = recordings.length
    ? recordings.slice(0, 8).map(r => `
      <div class="row">
        <div><strong>${r.fileName}</strong><span>${r.format} / ${r.duration}s / ${r.fileSize} byte</span></div>
        <button type="button" onclick="window.open('/api/recordings/${r.id}/download')">Indir</button>
      </div>`).join("")
    : `<div class="empty">Ses kaydi yok.</div>`;
}

async function loadAll() {
  try {
    await Promise.all([
      loadDashboard(),
      loadCalls(),
      loadExtensions(),
      loadQueues(),
      loadCdr(),
      loadRecordings()
    ]);
  } catch {
    setConnection(false);
  }
}

function dial(value) {
  const input = document.getElementById("dialNumber");
  input.value = value;
  input.focus();
}

document.addEventListener("DOMContentLoaded", () => {
  document.getElementById("loginForm").addEventListener("submit", login);
  document.getElementById("logoutButton").addEventListener("click", logout);
  document.getElementById("refreshButton").addEventListener("click", () => loadAll());
  document.getElementById("callButton").addEventListener("click", () => startCall().catch(() => setPhone("Arama basarisiz", "error")));
  document.getElementById("hangupButton").addEventListener("click", () => hangup().catch(() => setPhone("Kapatma basarisiz", "error")));
  document.getElementById("transferButton").addEventListener("click", () => transfer().catch(() => setPhone("Transfer basarisiz", "error")));
  document.getElementById("extensionForm").addEventListener("submit", addExtension);
  document.getElementById("queueForm").addEventListener("submit", addQueue);
  document.getElementById("agentExtension").addEventListener("change", () => renderIncoming(activeCalls));

  document.querySelectorAll(".dialpad button").forEach(button => {
    button.addEventListener("click", () => {
      document.getElementById("dialNumber").value += button.dataset.key;
    });
  });

  if (token()) {
    showConsole();
  } else {
    showLogin();
  }

  setInterval(() => token() && loadAll(), 5000);
});
