document.addEventListener("DOMContentLoaded", function () {
  renderMember();
});

const url = "/api/admin/member";

const deleteButton = document.querySelectorAll(".delete-btn");

deleteButton.forEach((btn) => {
  btn.addEventListener("click", () => {
    console.log("delete button Active");
  });
});
