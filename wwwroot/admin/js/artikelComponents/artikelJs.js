const url = "/admin/artikel/api/list";
const tbody = document.getElementById("table-artikel");

const COLUMN_COUNT = 9;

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
  new Date(iso).toLocaleDateString("en-GB", {
    day: "numeric",
    month: "short",
    year: "numeric",
  });

// Gambar: sementara " - ".
// NANTI tinggal ganti isi fungsi ini dengan baris yang di-comment di bawah.
const renderPicture = (pictureUrl) => {
  // return `<img src="${escapeHtml(pictureUrl)}" alt="" class="avatar-sm rounded" />`;
  return "-";
};

const renderEdited = (isEdited) =>
  isEdited
    ? `<span class="badge bg-warning-subtle text-warning fs-12 p-1">Edited</span>`
    : `<span class="text-muted">-</span>`;

const showEmpty = () => {
  tbody.innerHTML = `<tr><td colspan="${COLUMN_COUNT}" class="text-center">Data Kosong</td></tr>`;
};

// ---------- tampilkan data ----------
const loadArtikel = async () => {
  try {
    const response = await fetch(url);
    if (!response.ok) {
      throw new Error(`HTTP ${response.status}`);
    }

    const artikels = await response.json();

    if (artikels.length === 0) {
      showEmpty();
      return;
    }

    tbody.innerHTML = artikels
      .map(
        (a) => `
        <tr>
          <td class="ps-3"><span class="fw-semibold">${escapeHtml(a.id)}.</span></td>
          <td class="ps-3"><span class="fw-semibold">${escapeHtml(a.title)}</span></td>
          <td class="text-truncate" style="max-width: 250px">${escapeHtml(a.isi_article)}</td>
          <td>${escapeHtml(a.category)}</td>
          <td><span class="text-muted">${formatDate(a.date)}</span></td>
          <td>${renderPicture(a.pictureUrl)}</td>
          <td class="text-truncate" style="max-width: 250px">${escapeHtml(a.description)}</td>
          <td>${escapeHtml(a.publishedBy ?? "-")}</td>
          <td>${renderEdited(a.isEdited)}</td>
          <td class="pe-3">
            <div class="hstack gap-1 justify-content-end">
              <a href="/admin/artikel/detail/${a.id}"
                 class="btn btn-soft-primary btn-icon btn-sm rounded-circle">
                <i class="ti ti-eye"></i>
              </a>
              <a href="/admin/artikel/edit/${a.id}"
                 class="btn btn-soft-success btn-icon btn-sm rounded-circle">
                <i class="ti ti-edit fs-16"></i>
              </a>
              <a href="javascript:void(0);"
                 class="btn btn-soft-danger btn-icon btn-sm rounded-circle delete-btn"
                 data-artikel-id="${a.id}"
                 data-artikel-title="${escapeHtml(a.title)}">
                <i class="ti ti-trash"></i>
              </a>
            </div>
          </td>
        </tr>`,
      )
      .join("");
  } catch (err) {
    console.error(err);
    showEmpty();
  }
};

document.addEventListener("DOMContentLoaded", loadArtikel);
