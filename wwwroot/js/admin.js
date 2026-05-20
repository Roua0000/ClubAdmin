(function () {
    "use strict";

    function closeSidebar() {
        document.body.classList.remove("sidebar-open");
    }

    function toggleSidebar() {
        document.body.classList.toggle("sidebar-open");
    }

    function highlightActiveLinks() {
        var parts = window.location.pathname.split("/").filter(Boolean);
        var controller = (parts[0] || "Home").toLowerCase();
        var action = (parts[1] || "Index").toLowerCase();

        document.querySelectorAll("[data-nav-link]").forEach(function (link) {
            var linkController = (link.getAttribute("data-controller") || "").toLowerCase();
            var linkAction = (link.getAttribute("data-action") || "").toLowerCase();
            var isActive = linkAction
                ? linkController === controller && linkAction === action
                : linkController === controller;

            link.classList.toggle("active", isActive);
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        document.querySelectorAll("[data-sidebar-toggle]").forEach(function (button) {
            button.addEventListener("click", toggleSidebar);
        });

        document.querySelectorAll(".sidebar-link").forEach(function (link) {
            link.addEventListener("click", function () {
                if (window.innerWidth < 992) {
                    closeSidebar();
                }
            });
        });

        document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (element) {
            new bootstrap.Tooltip(element);
        });

        document.querySelectorAll(".admin-alert").forEach(function (alertElement) {
            window.setTimeout(function () {
                var alert = bootstrap.Alert.getOrCreateInstance(alertElement);
                alert.close();
            }, 5000);
        });

        highlightActiveLinks();
    });

    document.addEventListener("submit", function (event) {
        var form = event.target.closest("form[data-confirm]");
        if (!form) {
            return;
        }

        var message = form.getAttribute("data-confirm") || "Confirmer cette action ?";
        if (!window.confirm(message)) {
            event.preventDefault();
        }
    });

    document.addEventListener("click", function (event) {
        var printTrigger = event.target.closest("[data-print]");
        if (printTrigger) {
            window.print();
            return;
        }

        var trigger = event.target.closest("[data-confirm]:not(form)");
        if (!trigger) {
            return;
        }

        var message = trigger.getAttribute("data-confirm") || "Confirmer cette action ?";
        if (!window.confirm(message)) {
            event.preventDefault();
        }
    });

    window.addEventListener("resize", function () {
        if (window.innerWidth >= 992) {
            closeSidebar();
        }
    });
})();
