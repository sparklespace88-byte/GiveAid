/* Give-AID front-end behaviour — vanilla JavaScript only. */
(function () {
    "use strict";

    var prefersReducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    /* Sticky header shadow */
    var header = document.querySelector(".site-header");
    if (header) {
        var onScroll = function () {
            header.classList.toggle("scrolled", window.scrollY > 8);
        };
        onScroll();
        window.addEventListener("scroll", onScroll, { passive: true });
    }

    /* Close the mobile navbar after clicking a link */
    document.querySelectorAll("#mainNav .nav-link").forEach(function (link) {
        link.addEventListener("click", function () {
            var nav = document.getElementById("mainNav");
            if (nav && nav.classList.contains("show")) {
                var collapse = bootstrap.Collapse.getInstance(nav);
                if (collapse) collapse.hide();
            }
        });
    });

    /* Scroll reveal */
    var revealItems = document.querySelectorAll(".reveal");
    if (revealItems.length) {
        if (prefersReducedMotion || !("IntersectionObserver" in window)) {
            revealItems.forEach(function (el) { el.classList.add("is-visible"); });
        } else {
            var observer = new IntersectionObserver(function (entries) {
                entries.forEach(function (entry) {
                    if (entry.isIntersecting) {
                        entry.target.classList.add("is-visible");
                        observer.unobserve(entry.target);
                    }
                });
            }, { threshold: 0.05, rootMargin: "0px 0px -8% 0px" });
            revealItems.forEach(function (el) { observer.observe(el); });
        }
    }

    /* Page entrance: every page fades its main blocks in, not only the home page.
       Blocks animate once on load and stay in place afterwards. */
    if (!prefersReducedMotion) {
        var enterTargets = document.querySelectorAll("main > section, main > article, main > .container, main.admin-content > *");
        Array.prototype.forEach.call(enterTargets, function (el, index) {
            if (el.classList.contains("page-enter")) return;
            el.classList.add("page-enter");
            el.style.animationDelay = Math.min(index * 45, 135) + "ms";
        });
    }

    /* The hero photo zooms forever. Pause that work once the hero leaves the screen so it never
       competes with scrolling further down the page. */
    var hero = document.querySelector(".hero");
    if (hero && "IntersectionObserver" in window) {
        new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                hero.classList.toggle("is-offscreen", !entry.isIntersecting);
            });
        }, { threshold: 0 }).observe(hero);
    }

    /* Animated progress bars */
    var bars = document.querySelectorAll(".progress-fill[data-progress]");
    var showBar = function (bar) {
        var value = parseFloat(bar.getAttribute("data-progress") || "0");
        bar.style.width = Math.max(0, Math.min(100, value)) + "%";
    };
    if (bars.length) {
        if (prefersReducedMotion || !("IntersectionObserver" in window)) {
            bars.forEach(showBar);
        } else {
            var barObserver = new IntersectionObserver(function (entries) {
                entries.forEach(function (entry) {
                    if (entry.isIntersecting) {
                        showBar(entry.target);
                        barObserver.unobserve(entry.target);
                    }
                });
            }, { threshold: 0.3 });
            bars.forEach(function (b) { barObserver.observe(b); });
        }
    }

    /* Count-up statistics */
    var counters = document.querySelectorAll("[data-count-to]");

    /* Group thousands with commas exactly like the server's N0 format, whatever the browser locale.
       Using toLocaleString here produced different separators (or different digits per group) than
       the number the server rendered, so the value visibly jumped at the end of the animation. */
    var formatCount = function (value, decimals) {
        var fixed = Math.abs(value).toFixed(decimals);
        var parts = fixed.split(".");
        parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",");
        return (value < 0 ? "-" : "") + parts.join(".");
    };

    var runCounter = function (el) {
        var target = parseFloat(el.getAttribute("data-count-to") || "0");
        var decimals = parseInt(el.getAttribute("data-decimals") || "0", 10);
        var prefix = el.getAttribute("data-prefix") || "";
        var suffix = el.getAttribute("data-suffix") || "";
        var finalText = prefix + formatCount(target, decimals) + suffix;

        /* The slot keeps the width of the final number for the whole animation, so the digits that
           are still missing never make the block (or the label beside it) shrink and re-wrap. */
        el.style.display = "inline-block";
        el.textContent = finalText;
        var finalWidth = el.getBoundingClientRect().width;
        if (finalWidth > 0) el.style.minWidth = finalWidth + "px";

        if (prefersReducedMotion) {
            el.style.minWidth = "";
            return;
        }

        var start = null;
        var duration = 1400;
        var step = function (timestamp) {
            if (!start) start = timestamp;
            var progress = Math.min((timestamp - start) / duration, 1);
            var eased = 1 - Math.pow(1 - progress, 3);
            el.textContent = prefix + formatCount(target * eased, decimals) + suffix;
            if (progress < 1) {
                requestAnimationFrame(step);
            } else {
                el.textContent = finalText;
                el.style.minWidth = "";
            }
        };
        requestAnimationFrame(step);
    };
    if (counters.length) {
        /* A counter that is already on screen keeps the value the server rendered,
           so reloading the page never flashes a half-counted number. */
        var viewportHeight = window.innerHeight || document.documentElement.clientHeight;
        var pendingCounters = [];
        counters.forEach(function (c) {
            if (c.getBoundingClientRect().top < viewportHeight * 0.9) return;
            pendingCounters.push(c);
        });
        if (!("IntersectionObserver" in window)) {
            pendingCounters.forEach(runCounter);
        } else {
            var countObserver = new IntersectionObserver(function (entries) {
                entries.forEach(function (entry) {
                    if (entry.isIntersecting) {
                        runCounter(entry.target);
                        countObserver.unobserve(entry.target);
                    }
                });
            }, { threshold: 0.4 });
            pendingCounters.forEach(function (c) { countObserver.observe(c); });
        }
    }

    /* A pixel width reserved for the animation would fight the responsive layout after a rotate or
       resize, so drop it whenever the viewport changes. */
    window.addEventListener("resize", function () {
        counters.forEach(function (counter) { counter.style.minWidth = ""; });
    });

    /* Admin bar chart, rendered from server-provided data attributes */
    document.querySelectorAll(".chart-bars[data-values]").forEach(function (chart) {
        var values = (chart.getAttribute("data-values") || "").split(",").map(Number);
        var labels = (chart.getAttribute("data-labels") || "").split(",");
        var max = Math.max.apply(null, values.concat([1]));
        chart.innerHTML = "";
        values.forEach(function (value, index) {
            var col = document.createElement("div");
            col.className = "chart-bar-col";

            var amount = document.createElement("span");
            amount.className = "bar-value";
            amount.textContent = value >= 1000 ? (value / 1000).toFixed(1) + "k" : String(Math.round(value));

            var bar = document.createElement("div");
            bar.className = "chart-bar";
            bar.style.height = "3px";
            bar.title = (labels[index] || "") + ": " + value.toLocaleString();
            setTimeout(function () {
                bar.style.height = Math.max(3, (value / max) * 170) + "px";
            }, prefersReducedMotion ? 0 : 120 + index * 70);

            var label = document.createElement("span");
            label.className = "bar-label";
            label.textContent = labels[index] || "";

            col.appendChild(amount);
            col.appendChild(bar);
            col.appendChild(label);
            chart.appendChild(col);
        });
    });

    /* Admin sidebar toggle */
    var sideToggle = document.querySelector(".admin-side-toggle");
    var side = document.querySelector(".admin-side");
    var backdrop = document.querySelector(".admin-side-backdrop");
    if (sideToggle && side) {
        var closeSide = function () {
            side.classList.remove("open");
            if (backdrop) backdrop.classList.remove("show");
        };
        sideToggle.addEventListener("click", function () {
            side.classList.toggle("open");
            if (backdrop) backdrop.classList.toggle("show", side.classList.contains("open"));
        });
        if (backdrop) backdrop.addEventListener("click", closeSide);
        side.querySelectorAll(".nav-link").forEach(function (link) {
            link.addEventListener("click", closeSide);
        });
    }

    /* Gallery lightbox (Bootstrap modal) */
    var lightboxEl = document.getElementById("galleryLightbox");
    if (lightboxEl) {
        var modal = new bootstrap.Modal(lightboxEl);
        document.querySelectorAll("[data-lightbox]").forEach(function (trigger) {
            trigger.addEventListener("click", function (event) {
                event.preventDefault();
                var src = trigger.getAttribute("data-lightbox");
                var title = trigger.getAttribute("data-title") || "";
                var caption = trigger.getAttribute("data-caption") || "";
                lightboxEl.querySelector("img").src = src;
                lightboxEl.querySelector(".modal-title").textContent = title;
                lightboxEl.querySelector(".lightbox-caption").textContent = caption;
                modal.show();
            });
        });
    }

    /* Confirm dialogs for destructive actions */
    document.querySelectorAll("form[data-confirm]").forEach(function (form) {
        form.addEventListener("submit", function (event) {
            var message = form.getAttribute("data-confirm") || "Are you sure?";
            if (!window.confirm(message)) {
                event.preventDefault();
            }
        });
    });

    /* Loading state on submit */
    document.querySelectorAll("form[data-loading]").forEach(function (form) {
        form.addEventListener("submit", function () {
            var button = form.querySelector("button[type=submit]");
            if (button && !form.dataset.invalid) {
                button.classList.add("is-loading");
                button.disabled = true;
                window.setTimeout(function () {
                    button.disabled = false;
                    button.classList.remove("is-loading");
                }, 6000);
            }
        });
    });

    /* Admin image fields: preview the chosen file before the form is saved */
    document.querySelectorAll("[data-image-input]").forEach(function (input) {
        var preview = document.querySelector(input.getAttribute("data-image-input"));
        if (!preview) return;
        input.addEventListener("change", function () {
            var file = input.files && input.files[0];
            if (!file) return;
            var reader = new FileReader();
            reader.onload = function (event) { preview.src = event.target.result; };
            reader.readAsDataURL(file);
        });
    });

    /* Password visibility toggle */
    document.querySelectorAll("[data-toggle-password]").forEach(function (button) {
        button.addEventListener("click", function () {
            var target = document.getElementById(button.getAttribute("data-toggle-password"));
            if (!target) return;
            var isPassword = target.type === "password";
            target.type = isPassword ? "text" : "password";
            button.setAttribute("aria-label", isPassword ? "Hide password" : "Show password");
            var icon = button.querySelector("i");
            if (icon) icon.className = isPassword ? "bi bi-eye-slash" : "bi bi-eye";
        });
    });

    /* Flash messages: close button plus automatic dismissal for non-error notices */
    var closeFlash = function (flash) {
        if (!flash || flash.classList.contains("is-hiding")) return;
        flash.classList.add("is-hiding");
        window.setTimeout(function () {
            flash.remove();
            var stack = document.querySelector(".flash-stack");
            if (stack && !stack.querySelector(".flash")) stack.remove();
        }, prefersReducedMotion ? 0 : 220);
    };

    document.querySelectorAll(".flash-stack .flash").forEach(function (flash) {
        var button = flash.querySelector("[data-flash-close]");
        if (button) {
            button.addEventListener("click", function () { closeFlash(flash); });
        }
        /* Every notice fades by itself; errors stay a little longer so they can be read. */
        window.setTimeout(function () { closeFlash(flash); }, flash.classList.contains("is-error") ? 7000 : 4500);
    });

    /* Form-level error boxes (for example a failed login) also fade away after a while. */
    document.querySelectorAll(".validation-summary-errors").forEach(function (box) {
        if (!box.textContent.trim()) return;
        window.setTimeout(function () {
            box.style.transition = prefersReducedMotion ? "none" : "opacity .4s ease";
            box.style.opacity = "0";
            window.setTimeout(function () { box.style.display = "none"; }, prefersReducedMotion ? 0 : 420);
        }, 7000);
    });

    /* Footer year */
    var yearEl = document.getElementById("footerYear");
    if (yearEl) yearEl.textContent = new Date().getFullYear();
})();
