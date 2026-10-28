const url = "/admin/member/api/list";
const tbody = document.getElementById("table-member");
const modalEl = document.getElementById("danger-header-modal");
const deleteNameEl = document.getElementById("delete-member-name");
const createMember = document.getElementById("create-member-link");

// ------------ Delete Member ---------------
const confirmDeleteBtn = document.getElementById("confirm-delete");
let deleteId = null;

const COLUMN_COUNT = 8;

// ---------- helper ----------
const escapeHtml = (text) =>
  String(text ?? "").replace(
    /[&<>"']/g,
    (c) =>
      ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[
        c
      ],
  );

const formatDate = (iso) =>
  new Date(iso).toLocaleDateString("en-US", {
    year: "numeric",
    month: "long",
    day: "numeric",
  });

const formatNumber = (value) => Number(value).toLocaleString("id-ID");

const showEmpty = () => {
  tbody.innerHTML = `<tr><td colspan="${COLUMN_COUNT}" class="text-center">Data Kosong</td></tr>`;
};

// ---------- tampilkan data ----------
const loadMember = async () => {
  try {
    const response = await fetch(url);
    if (!response.ok) {
      throw new Error(`HTTP ${response.status}`);
    }

    const members = await response.json();

    if (members.length === 0) {
      showEmpty();
      return;
    }

    tbody.innerHTML = members
      .map(
        (m) => `
        <tr>
          <td>${m.id}.</td>
          <td>${escapeHtml(m.firstName)}</td>
          <td>${escapeHtml(m.lastName)}</td>
          <td>${escapeHtml(m.email)}</td>
          <td>${formatDate(m.hireDate)}</td>
          <td>${formatNumber(m.salary)}</td>
          <td>${escapeHtml(m.departement)}</td>
          <td>${escapeHtml(m.status)}</td>
          <td class="text-muted text-center">
            <a href="/admin/member/detail" class="link-reset fs-20 p-1">
              <i class="ti ti-pencil"></i>
            </a>
            <a href="javascript: void(0);" class="link-reset fs-20 p-1"
               data-bs-toggle="modal"
               data-bs-target="#danger-header-modal"
               data-member-id="${m.id}"
               data-member-name="${escapeHtml(m.firstName)}">
              <i class="ti ti-trash"></i>
            </a>
          </td>
        </tr>`,
      )
      .join("");
  } catch (err) {
    console.error(err);
    showEmpty();
  }
};

// ---------- modal hapus: isi nama member dari tombol yang diklik ----------
modalEl.addEventListener("show.bs.modal", (e) => {
  const { memberId, memberName } = e.relatedTarget.dataset;
  deleteId = memberId;
  deleteNameEl.textContent = memberName;
});

confirmDeleteBtn.addEventListener("click", async () => {
  confirmDeleteBtn.disabled = true;

  try {
    const response = await fetch(`/admin/member/api/delete/${deleteId}`, {
      method: "DELETE",
    });
    if (!response.ok) throw new Error(`HTTP ${response.status}`);

    bootstrap.Modal.getInstance(modalEl).hide();
    await loadMember();
  } catch (err) {
    console.error(err);
    alert("Gagal menghapus member.");
  } finally {
    confirmDeleteBtn.disabled = false;
  }
});

// createMember.addEventListener(() => {});
document.addEventListener("DOMContentLoaded", loadMember);
