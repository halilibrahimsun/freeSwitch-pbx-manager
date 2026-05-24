const tokenKey = "pbx_token";
let activeCallsCache = [];
let selectedCallUuid = null;

function getToken() {
  return localStorage.getItem(tokenKey);
}

function setApiState(ok) {
  const state = document.getElementById("apiState");
  if (!state) return;
  state.className = ok ? "state-badge ok" : "state-badge warning";
  state.innerText = ok ? "API bagli" : "API bekleniyor";
}

function setPhoneState(text, mode = "idle") {
  const state = document.getElementById("phoneState");
  if (!state) return;
  state.className = `phone-state ${mode}`;
  state.innerText = text;
}

function authHeaders() {
  const token = getToken();
  return token ? { "Authorization": `Bearer ${token}`, "Content-Type": "application/json" } : { "Content-Type": "application/json" };
}

async function api(path, options = {}) {
  const response = await fetch(`${window.pbxApiBaseUrl}${path}`, {
    ...options,
    headers: { ...authHeaders(), ...(options.headers || {}) }
  });
  setApiState(response.status !== 0);
  if (!response.ok) throw new Error(`API ${response.status}`);
  if (response.status === 204 || response.status === 202) return null;
  return response.json();
}

function showDashboard() {
  document.getElementById("loginPanel")?.classList.add("d-none");
  document.getElementById("dashboard")?.classList.remove("d-none");
  loadAll();
}

async function login(username, password) {
  const data = await api("/api/auth/login", {
    method: "POST",
    body: JSON.stringify({ username, password })
  });
  localStorage.setItem(tokenKey, data.accessToken);
  showDashboard();
}

function getAgentExtension() {
  return document.getElementById("agentExtension")?.value || "1000";
}

async function startCall() {
  const target = document.getElementById("dialNumber").value.trim();
  if (!target) return;
  setPhoneState("Araniyor", "ringing");
  document.getElementById("currentCallText").innerText = `${getAgentExtension()} -> ${target}`;
  await api("/api/calls/originate", {
    method: "POST",
    body: JSON.stringify({ caller: getAgentExtension(), callee: target })
  });
  await loadAll();
}

async function answerCall(uuid) {
  selectedCallUuid = uuid;
  setPhoneState("Cagri cevaplandi", "active");
  await api(`/api/calls/${uuid}/answer`, { method: "POST" });
  await loadAll();
}

async function hangupCall(uuid = selectedCallUuid) {
  if (!uuid) {
    const first = activeCallsCache[0];
    uuid = first?.uuid;
  }
  if (!uuid) return;
  await api(`/api/calls/${uuid}/hangup`, { method: "POST" });
  selectedCallUuid = null;
  setPhoneState("Hazir", "idle");
  document.getElementById("currentCallText").innerText = "Aktif cagri yok";
  await loadAll();
}

async function transferCall() {
  const target = document.getElementById("transferTarget").value.trim();
  if (!selectedCallUuid || !target) return;
  await api(`/api/calls/${selectedCallUuid}/transfer`, {
    method: "POST",
    body: JSON.stringify({ destination: target })
  });
  await loadAll();
}

async function loadDashboard() {
  const data = await api("/api/dashboard");
  document.getElementById("activeCalls").innerText = data.activeCalls ?? 0;
  document.getElementById("dailyCalls").innerText = data.dailyCalls ?? 0;
  document.getElementById("successfulCalls").innerText = data.successfulCalls ?? 0;
  document.getElementById("activeQueues").innerText = data.activeQueues ?? 0;
}

function renderIncoming(calls) {
  const list = document.getElementById("incomingCalls");
  const count = document.getElementById("incomingCount");
  if (!list) return;
  const agent = getAgentExtension();
  const incoming = calls.filter(call => call.callee === agent || call.status?.toLowerCase() === "ringing");
  if (count) count.innerText = incoming.length;
  list.innerHTML = incoming.length
    ? incoming.map(call => `
      <div class="incoming-card">
        <div>
          <strong>${call.caller}</strong>
          <span>${call.callee} aranıyor</span>
        </div>
        <button class="btn btn-success" type="button" onclick="answerCall('${call.uuid}')">Cevapla</button>
      </div>`).join("")
    : `<div class="empty-state">Gelen cagri yok.</div>`;
}

async function loadActiveCalls() {
  const rows = document.getElementById("activeCallRows");
  if (!rows) return;
  const calls = await api("/api/calls/active");
  activeCallsCache = calls;
  renderIncoming(calls);
  rows.innerHTML = calls.length
    ? calls.map(call => `
      <tr>
        <td class="uuid-cell">${call.uuid}</td>
        <td>${call.caller}</td>
        <td>${call.callee}</td>
        <td>${new Date(call.startedAt).toLocaleString()}</td>
        <td><span class="badge text-bg-primary">${call.status}</span></td>
        <td class="table-actions">
          <button class="btn btn-sm btn-outline-success" type="button" onclick="answerCall('${call.uuid}')">Al</button>
          <button class="btn btn-sm btn-outline-danger" type="button" onclick="hangupCall('${call.uuid}')">Kapat</button>
        </td>
      </tr>`).join("")
    : `<tr><td colspan="6" class="text-muted">Aktif cagri yok.</td></tr>`;
}

async function loadExtensions() {
  const list = document.getElementById("extensionList");
  const select = document.getElementById("agentExtension");
  if (!list) return;
  const extensions = await api("/api/extensions");
  if (select && extensions.length) {
    const current = select.value;
    select.innerHTML = extensions.map(ext => `<option value="${ext.extensionNumber}">${ext.extensionNumber} - ${ext.displayName}</option>`).join("");
    if ([...select.options].some(option => option.value === current)) select.value = current;
  }
  list.innerHTML = extensions.length
    ? extensions.slice(0, 8).map(ext => `
      <div class="mini-row">
        <div><strong>${ext.extensionNumber}</strong><span>${ext.displayName}</span></div>
        <button class="btn btn-sm btn-outline-primary" type="button" onclick="dial('${ext.extensionNumber}')">Ara</button>
      </div>`).join("")
    : `<div class="mini-row"><span>Dahili kaydi yok.</span></div>`;
}

async function loadCdr() {
  const list = document.getElementById("cdrList");
  if (!list) return;
  const records = await api("/api/cdr");
  list.innerHTML = records.length
    ? records.slice(0, 8).map(cdr => `<div class="mini-row"><div><strong>${cdr.caller} -> ${cdr.callee}</strong><span>${cdr.callStatus} / ${cdr.duration}s</span></div><span>${new Date(cdr.startTime).toLocaleDateString()}</span></div>`).join("")
    : `<div class="mini-row"><span>CDR kaydi yok.</span></div>`;
}

async function loadRecordings() {}
async function loadQueues() {}

async function loadAll() {
  try {
    await Promise.all([loadDashboard(), loadActiveCalls(), loadExtensions(), loadCdr()]);
  } catch {
    setApiState(false);
  }
}

function dial(value) {
  const input = document.getElementById("dialNumber");
  input.value = value;
  input.focus();
}

document.addEventListener("DOMContentLoaded", () => {
  document.getElementById("loginForm")?.addEventListener("submit", async event => {
    event.preventDefault();
    const message = document.getElementById("loginMessage");
    try {
      await login(document.getElementById("username").value, document.getElementById("password").value);
      if (message) message.innerText = "";
    } catch {
      if (message) message.innerText = "Giris basarisiz. API acik mi ve veritabani hazir mi?";
    }
  });

  document.querySelectorAll(".dialpad button").forEach(button => {
    button.addEventListener("click", () => {
      const input = document.getElementById("dialNumber");
      input.value += button.dataset.key;
    });
  });

  document.getElementById("callButton")?.addEventListener("click", () => startCall().catch(() => setPhoneState("Arama baslatilamadi", "error")));
  document.getElementById("hangupButton")?.addEventListener("click", () => hangupCall().catch(() => setPhoneState("Kapatilamadi", "error")));
  document.getElementById("transferButton")?.addEventListener("click", () => transferCall().catch(() => setPhoneState("Transfer basarisiz", "error")));

  document.getElementById("extensionForm")?.addEventListener("submit", async event => {
    event.preventDefault();
    await api("/api/extensions", {
      method: "POST",
      body: JSON.stringify({
        extensionNumber: document.getElementById("extensionNumber").value,
        displayName: document.getElementById("displayName").value,
        password: document.getElementById("sipPassword").value,
        userId: null
      })
    });
    event.target.reset();
    await loadExtensions();
  });

  document.getElementById("logoutButton")?.addEventListener("click", () => {
    localStorage.removeItem(tokenKey);
    window.location.reload();
  });

  if (getToken()) showDashboard();
  setInterval(() => getToken() && loadAll(), 3000);
});
