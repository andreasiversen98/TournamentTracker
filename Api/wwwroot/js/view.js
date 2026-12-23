const app = document.getElementById("app");

function updateView(page) {
   app.innerHTML = page();
}

function escapeHtml(text) {
   return String(text)
      .replaceAll("&", "&amp;")
      .replaceAll("<", "&lt;")
      .replaceAll(">", "&gt;")
      .replaceAll('"', "&quot;")
      .replaceAll("'", "&#39;");
}
