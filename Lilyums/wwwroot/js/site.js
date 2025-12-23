function toggleMenu() {
    const sidebar = document.getElementById("sidebar");
    const overlay = document.getElementById("overlay");
    const menuBtn = document.getElementById("menuBtn");

    sidebar.classList.toggle("open");
    overlay.classList.toggle("show");

    menuBtn.innerHTML = sidebar.classList.contains("open") ? "✖" : "☰";
}
