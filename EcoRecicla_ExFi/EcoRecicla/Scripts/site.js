function confirmDelete(message) {
    return window.confirm(message);
}

document.addEventListener("DOMContentLoaded", function () {
    var body = document.body;
    var sidebarToggle = document.getElementById("sidebarToggle");
    var sidebarClose = document.getElementById("sidebarClose");
    var sidebarOverlay = document.getElementById("sidebarOverlay");

    function openSidebar() {
        body.classList.add("nav-open");
    }

    function closeSidebar() {
        body.classList.remove("nav-open");
    }

    if (sidebarToggle) sidebarToggle.addEventListener("click", openSidebar);
    if (sidebarClose) sidebarClose.addEventListener("click", closeSidebar);
    if (sidebarOverlay) sidebarOverlay.addEventListener("click", closeSidebar);

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") closeSidebar();
    });

    var currentPage = window.location.pathname.split("/").pop() || "Default.aspx";
    document.querySelectorAll(".side-nav a[data-page]").forEach(function (link) {
        if (link.getAttribute("data-page").toLowerCase() === currentPage.toLowerCase()) {
            link.classList.add("active");
            link.setAttribute("aria-current", "page");
        }
        link.addEventListener("click", closeSidebar);
    });

    document.querySelectorAll(".stat-value").forEach(function (item) {
        var raw = item.textContent.trim().replace(/,/g, "");
        var target = parseFloat(raw);
        if (isNaN(target)) return;

        var decimals = raw.indexOf(".") >= 0 ? 2 : 0;
        var duration = 800;
        var start = performance.now();

        function tick(now) {
            var progress = Math.min((now - start) / duration, 1);
            var value = target * progress;
            item.textContent = value.toLocaleString("en-US", {
                minimumFractionDigits: decimals,
                maximumFractionDigits: decimals
            });
            if (progress < 1) {
                requestAnimationFrame(tick);
            } else {
                item.textContent = Number(target).toLocaleString("en-US", {
                    minimumFractionDigits: decimals,
                    maximumFractionDigits: decimals
                });
            }
        }
        requestAnimationFrame(tick);
    });

    document.querySelectorAll(".bar-fill").forEach(function (bar) {
        var finalWidth = bar.style.width || "0%";
        bar.style.width = "0%";
        setTimeout(function () { bar.style.width = finalWidth; }, 160);
    });

    if ("IntersectionObserver" in window) {
        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) entry.target.classList.add("is-visible");
            });
        }, { threshold: 0.08 });

        document.querySelectorAll(".hero, .impact-banner, .panel, .stat-card, .feature-card").forEach(function (item) {
            item.classList.add("fade-card");
            observer.observe(item);
        });
    }
});
