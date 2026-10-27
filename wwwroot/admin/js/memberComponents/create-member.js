const form = document.getElementById("member-form");
const submitBtn = document.getElementById("submit-member");

form.addEventListener("submit", async (e) => {
  e.preventDefault();
  submitBtn.disabled = true;

  try {
    const response = await fetch("/admin/member/api/create", {
      method: "POST",
      body: new FormData(form),
    });
    if (!response.ok) throw new Error(`HTTP ${response.status}`);

    window.location.href = "/admin/member/list";
  } catch (err) {
    console.error(err);
    alert("Gagal menyimpan member.");
  } finally {
    submitBtn.disabled = false;
  }
});
