"use strict";

const API_BASE = "/api/contactos";
const HEALTH_API = "/api/health";

const state = {
  editingId: null,
  pendingDeleteContact: null,
  currentQuery: "",
  searchTimer: null
};

const els = {
  totalCount: document.getElementById("totalCount"),
  visibleCount: document.getElementById("visibleCount"),
  dbStatus: document.getElementById("dbStatus"),
  formTitle: document.getElementById("formTitle"),
  modeBadge: document.getElementById("modeBadge"),
  contactForm: document.getElementById("contactForm"),
  contactId: document.getElementById("contactId"),
  nombre: document.getElementById("nombre"),
  telefono: document.getElementById("telefono"),
  correo: document.getElementById("correo"),
  empresa: document.getElementById("empresa"),
  direccion: document.getElementById("direccion"),
  submitBtn: document.getElementById("submitBtn"),
  cancelBtn: document.getElementById("cancelBtn"),
  searchForm: document.getElementById("searchForm"),
  searchInput: document.getElementById("searchInput"),
  showAllBtn: document.getElementById("showAllBtn"),
  contactsTable: document.getElementById("contactsTable"),
  contactsBody: document.getElementById("contactsBody"),
  emptyState: document.getElementById("emptyState"),
  emptyStateText: document.getElementById("emptyStateText"),
  detailModal: document.getElementById("detailModal"),
  closeDetailBtn: document.getElementById("closeDetailBtn"),
  closeDetailFooterBtn: document.getElementById("closeDetailFooterBtn"),
  deleteModal: document.getElementById("deleteModal"),
  closeDeleteBtn: document.getElementById("closeDeleteBtn"),
  cancelDeleteBtn: document.getElementById("cancelDeleteBtn"),
  confirmDeleteBtn: document.getElementById("confirmDeleteBtn"),
  deleteTargetName: document.getElementById("deleteTargetName"),
  deleteTargetEmail: document.getElementById("deleteTargetEmail"),
  toastContainer: document.getElementById("toastContainer")
};

const FIELD_KEYS = ["nombre", "telefono", "correo", "empresa", "direccion"];

document.addEventListener("DOMContentLoaded", () => {
  bindEvents();
  checkHealth();
  loadContacts();
});

function bindEvents() {
  els.contactForm.addEventListener("submit", handleFormSubmit);
  els.cancelBtn.addEventListener("click", resetForm);

  for (const key of FIELD_KEYS) {
    els[key].addEventListener("input", () => clearFieldError(key));
  }

  els.searchForm.addEventListener("submit", (event) => {
    event.preventDefault();
    clearTimeout(state.searchTimer);
    loadContacts(els.searchInput.value);
  });

  els.searchInput.addEventListener("input", () => {
    clearTimeout(state.searchTimer);
    state.searchTimer = setTimeout(() => {
      loadContacts(els.searchInput.value);
    }, 260);
  });

  els.showAllBtn.addEventListener("click", () => {
    els.searchInput.value = "";
    loadContacts("");
  });

  els.closeDetailBtn.addEventListener("click", closeDetailModal);
  els.closeDetailFooterBtn.addEventListener("click", closeDetailModal);
  els.detailModal.addEventListener("click", (event) => {
    if (event.target === els.detailModal) closeDetailModal();
  });

  els.closeDeleteBtn.addEventListener("click", closeDeleteModal);
  els.cancelDeleteBtn.addEventListener("click", closeDeleteModal);
  els.confirmDeleteBtn.addEventListener("click", confirmDelete);
  els.deleteModal.addEventListener("click", (event) => {
    if (event.target === els.deleteModal) closeDeleteModal();
  });

  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") {
      closeDetailModal();
      closeDeleteModal();
    }
  });
}

async function checkHealth() {
  try {
    const response = await fetch(HEALTH_API);
    if (!response.ok) {
      throw new Error("Error al verificar el estado");
    }
    const data = await response.json();
    els.dbStatus.textContent = `${data.motor} Conectada`;
    els.dbStatus.className = "kpi-value status-ok";
    if (typeof data.registros === "number") {
      els.totalCount.textContent = String(data.registros);
    }
  } catch {
    els.dbStatus.textContent = "Sin conexión";
    els.dbStatus.className = "kpi-value status-error";
  }
}

async function loadContacts(query = state.currentQuery) {
  state.currentQuery = (query ?? "").trim();
  const url = state.currentQuery
    ? `${API_BASE}?q=${encodeURIComponent(state.currentQuery)}`
    : API_BASE;

  try {
    const response = await fetch(url);
    if (!response.ok) {
      throw new Error("No se pudieron consultar los contactos.");
    }

    const contactos = await response.json();
    renderContacts(contactos);
    els.visibleCount.textContent = String(contactos.length);

    if (!state.currentQuery) {
      els.totalCount.textContent = String(contactos.length);
    } else {
      refreshTotalCount();
    }
  } catch (err) {
    showToast(err.message || "Error al consultar la base de datos.", "error");
  }
}

async function refreshTotalCount() {
  try {
    const response = await fetch(HEALTH_API);
    if (!response.ok) return;
    const data = await response.json();
    if (typeof data.registros === "number") {
      els.totalCount.textContent = String(data.registros);
    }
  } catch {
    // Silencioso: no interrumpe la vista actual
  }
}

function renderContacts(contactos) {
  els.contactsBody.replaceChildren();

  if (!Array.isArray(contactos) || contactos.length === 0) {
    els.contactsTable.hidden = true;
    els.emptyState.hidden = false;
    els.emptyStateText.textContent = state.currentQuery
      ? `No se encontraron contactos que coincidan con "${state.currentQuery}".`
      : "No hay contactos registrados todavía. Usa el formulario para agregar el primero.";
    return;
  }

  els.contactsTable.hidden = false;
  els.emptyState.hidden = true;

  for (const contacto of contactos) {
    const row = document.createElement("tr");

    const idCell = createTextCell(`#${contacto.id}`, "cell-id");
    const nombreCell = createTextCell(contacto.nombre);
    const telefonoCell = createTextCell(contacto.telefono);
    const correoCell = createTextCell(contacto.correo);
    const empresaCell = createTextCell(
      contacto.empresa || "—",
      contacto.empresa ? "" : "cell-muted"
    );
    const direccionCell = createTextCell(
      contacto.direccion || "—",
      contacto.direccion ? "" : "cell-muted"
    );

    const actionsCell = document.createElement("td");
    const actionsWrap = document.createElement("div");
    actionsWrap.className = "row-actions";

    const viewBtn = createActionButton("Ver", "btn btn-sm btn-view", () => viewContact(contacto.id));
    const editBtn = createActionButton("Editar", "btn btn-sm btn-edit", () => startEdit(contacto));
    const deleteBtn = createActionButton("Borrar", "btn btn-sm btn-delete", () => openDeleteModal(contacto));

    actionsWrap.append(viewBtn, editBtn, deleteBtn);
    actionsCell.append(actionsWrap);

    row.append(
      idCell,
      nombreCell,
      telefonoCell,
      correoCell,
      empresaCell,
      direccionCell,
      actionsCell
    );
    els.contactsBody.append(row);
  }
}

function createTextCell(text, className = "") {
  const td = document.createElement("td");
  td.textContent = text;
  if (className) {
    td.className = className;
  }
  return td;
}

function createActionButton(label, className, onClick) {
  const button = document.createElement("button");
  button.type = "button";
  button.className = className;
  button.textContent = label;
  button.addEventListener("click", onClick);
  return button;
}

async function handleFormSubmit(event) {
  event.preventDefault();
  clearAllErrors();

  const payload = {
    nombre: els.nombre.value.trim(),
    telefono: els.telefono.value.trim(),
    correo: els.correo.value.trim(),
    empresa: els.empresa.value.trim(),
    direccion: els.direccion.value.trim()
  };

  const clientErrors = validateClient(payload);
  if (Object.keys(clientErrors).length > 0) {
    applyFieldErrors(clientErrors);
    showToast("Por favor revisa los campos marcados en rojo.", "error");
    return;
  }

  const isEditing = state.editingId !== null;
  const endpoint = isEditing ? `${API_BASE}/${state.editingId}` : API_BASE;
  const method = isEditing ? "PUT" : "POST";

  els.submitBtn.disabled = true;
  els.submitBtn.textContent = isEditing ? "Actualizando..." : "Guardando...";

  try {
    const response = await fetch(endpoint, {
      method,
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });

    const data = await safeParseJson(response);

    if (!response.ok) {
      if (response.status === 400 && data?.detalles) {
        applyFieldErrors(data.detalles);
      }
      if (response.status === 409) {
        applyFieldErrors({ correo: data?.error || "Este correo ya está registrado." });
      }
      throw new Error(data?.error || "No se pudo guardar el contacto.");
    }

    showToast(
      isEditing
        ? `Contacto "${data.nombre}" actualizado correctamente.`
        : `Contacto "${data.nombre}" guardado correctamente.`,
      "success"
    );

    resetForm();
    await loadContacts(state.currentQuery);
    await checkHealth();
  } catch (err) {
    showToast(err.message || "Error de comunicación con el servidor.", "error");
  } finally {
    els.submitBtn.disabled = false;
    els.submitBtn.textContent = state.editingId !== null ? "Actualizar contacto" : "Guardar contacto";
  }
}

function validateClient(payload) {
  const errores = {};

  if (!payload.nombre) {
    errores.nombre = "El nombre completo es obligatorio.";
  } else if (payload.nombre.length < 2 || payload.nombre.length > 120) {
    errores.nombre = "El nombre debe tener entre 2 y 120 caracteres.";
  }

  const phoneRegex = /^[0-9+\-()\s]{7,30}$/;
  if (!payload.telefono) {
    errores.telefono = "El teléfono es obligatorio.";
  } else if (!phoneRegex.test(payload.telefono)) {
    errores.telefono = "Ingresa un teléfono válido (7 a 30 caracteres).";
  }

  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  if (!payload.correo) {
    errores.correo = "El correo electrónico es obligatorio.";
  } else if (payload.correo.length > 150 || !emailRegex.test(payload.correo)) {
    errores.correo = "Ingresa un correo electrónico válido.";
  }

  if (payload.empresa.length > 120) {
    errores.empresa = "La empresa no puede exceder los 120 caracteres.";
  }

  if (payload.direccion.length > 200) {
    errores.direccion = "La dirección no puede exceder los 200 caracteres.";
  }

  return errores;
}

function startEdit(contacto) {
  clearAllErrors();
  state.editingId = contacto.id;
  els.contactId.value = String(contacto.id);
  els.nombre.value = contacto.nombre;
  els.telefono.value = contacto.telefono;
  els.correo.value = contacto.correo;
  els.empresa.value = contacto.empresa || "";
  els.direccion.value = contacto.direccion || "";

  els.formTitle.textContent = "Modificar Contacto";
  els.modeBadge.textContent = `Editando Contacto #${contacto.id}`;
  els.modeBadge.className = "badge badge-edit";
  els.submitBtn.textContent = "Actualizar contacto";
  els.cancelBtn.textContent = "Cancelar edición";

  els.nombre.focus();
  els.contactForm.scrollIntoView({ behavior: "smooth", block: "nearest" });
}

function resetForm() {
  clearAllErrors();
  state.editingId = null;
  els.contactForm.reset();
  els.contactId.value = "";
  els.formTitle.textContent = "Registrar Contacto";
  els.modeBadge.textContent = "Nuevo Contacto";
  els.modeBadge.className = "badge badge-create";
  els.submitBtn.textContent = "Guardar contacto";
  els.cancelBtn.textContent = "Limpiar";
}

async function viewContact(id) {
  try {
    const response = await fetch(`${API_BASE}/${id}`);
    const data = await safeParseJson(response);
    if (!response.ok) {
      throw new Error(data?.error || "No se pudo obtener el contacto.");
    }

    document.getElementById("detail-id").textContent = `#${data.id}`;
    document.getElementById("detail-nombre").textContent = data.nombre;
    document.getElementById("detail-telefono").textContent = data.telefono;
    document.getElementById("detail-correo").textContent = data.correo;
    document.getElementById("detail-empresa").textContent = data.empresa || "No especificada";
    document.getElementById("detail-direccion").textContent = data.direccion || "No especificada";
    document.getElementById("detail-creacion").textContent = formatDate(data.fechaCreacion);
    document.getElementById("detail-actualizacion").textContent = formatDate(data.fechaActualizacion);

    els.detailModal.hidden = false;
  } catch (err) {
    showToast(err.message || "Error al consultar el detalle.", "error");
  }
}

function closeDetailModal() {
  els.detailModal.hidden = true;
}

function openDeleteModal(contacto) {
  state.pendingDeleteContact = contacto;
  els.deleteTargetName.textContent = `#${contacto.id} — ${contacto.nombre}`;
  els.deleteTargetEmail.textContent = contacto.correo;
  els.deleteModal.hidden = false;
  els.confirmDeleteBtn.focus();
}

function closeDeleteModal() {
  state.pendingDeleteContact = null;
  els.deleteModal.hidden = true;
}

async function confirmDelete() {
  const target = state.pendingDeleteContact;
  if (!target) return;

  els.confirmDeleteBtn.disabled = true;
  els.confirmDeleteBtn.textContent = "Borrando...";

  try {
    const response = await fetch(`${API_BASE}/${target.id}`, {
      method: "DELETE"
    });
    const data = await safeParseJson(response);

    if (!response.ok) {
      throw new Error(data?.error || "No se pudo borrar el contacto.");
    }

    if (state.editingId === target.id) {
      resetForm();
    }

    closeDeleteModal();
    showToast(`Contacto "${target.nombre}" borrado correctamente.`, "success");
    await loadContacts(state.currentQuery);
    await checkHealth();
  } catch (err) {
    showToast(err.message || "Error al borrar el contacto.", "error");
  } finally {
    els.confirmDeleteBtn.disabled = false;
    els.confirmDeleteBtn.textContent = "Sí, borrar registro";
  }
}

function applyFieldErrors(errors) {
  for (const [key, message] of Object.entries(errors)) {
    const normalizedKey = key.toLowerCase();
    const input = els[normalizedKey];
    const errorEl = document.getElementById(`error-${normalizedKey}`);
    if (input) {
      input.classList.add("input-invalid");
    }
    if (errorEl) {
      errorEl.textContent = message;
    }
  }
}

function clearFieldError(key) {
  const input = els[key];
  const errorEl = document.getElementById(`error-${key}`);
  if (input) {
    input.classList.remove("input-invalid");
  }
  if (errorEl) {
    errorEl.textContent = "";
  }
}

function clearAllErrors() {
  for (const key of FIELD_KEYS) {
    clearFieldError(key);
  }
}

function formatDate(isoString) {
  if (!isoString) return "—";
  const date = new Date(isoString);
  if (Number.isNaN(date.getTime())) return isoString;
  return new Intl.DateTimeFormat("es-DO", {
    dateStyle: "medium",
    timeStyle: "short"
  }).format(date);
}

async function safeParseJson(response) {
  try {
    return await response.json();
  } catch {
    return null;
  }
}

function showToast(message, type = "success") {
  const toast = document.createElement("div");
  toast.className = `toast toast-${type}`;
  toast.textContent = message;
  els.toastContainer.append(toast);

  setTimeout(() => {
    toast.remove();
  }, 4000);
}
