// KOKO Veteriner Kliniği — Smooth Scroll Parallax Backdrop & Reveal Interactions
(function () {
    "use strict";

    var prefersReduced = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    var progressBar = document.getElementById("kokoScrollProgress");
    var bgCanvas = document.getElementById("kokoBgCanvas");
    var layers = bgCanvas ? Array.prototype.slice.call(bgCanvas.querySelectorAll(".koko-bg-layer")) : [];

    // 1) Scroll progress ribbon + smooth interpolated parallax for background waves/orbs
    var targetScrollY = window.scrollY || 0;
    var currentScrollY = targetScrollY;
    var rafId = null;

    function updateProgressBar(scrollY) {
        if (!progressBar) return;
        var docHeight = document.documentElement.scrollHeight - window.innerHeight;
        var pct = docHeight > 0 ? Math.min(100, Math.max(0, (scrollY / docHeight) * 100)) : 0;
        progressBar.style.width = pct.toFixed(2) + "%";
    }

    function renderParallax(scrollY) {
        if (prefersReduced || layers.length === 0) return;

        // Bounded harmonic wave motion: stays rich and full-bleed on pages of ANY height (zero white gaps!)
        for (var i = 0; i < layers.length; i++) {
            var el = layers[i];
            var ampY = parseFloat(el.getAttribute("data-amp-y") || "24");
            var ampX = parseFloat(el.getAttribute("data-amp-x") || "18");
            var ampRot = parseFloat(el.getAttribute("data-amp-rot") || "0");
            var freq = parseFloat(el.getAttribute("data-freq") || "0.0022");
            var phase = parseFloat(el.getAttribute("data-phase") || "0");

            var wave = scrollY * freq + phase;
            var translateY = Math.sin(wave) * ampY;
            var translateX = Math.cos(wave * 0.85) * ampX;
            var rotateDeg = ampRot ? Math.sin(wave * 0.7) * ampRot : 0;

            el.style.transform =
                "translate3d(" + translateX.toFixed(1) + "px, " + translateY.toFixed(1) + "px, 0) " +
                "rotate(" + rotateDeg.toFixed(2) + "deg)";
        }
    }

    function animateFrame() {
        // Linear interpolation (lerp) makes wheel/touch scroll feel silky smooth
        var diff = targetScrollY - currentScrollY;
        if (Math.abs(diff) < 0.35) {
            currentScrollY = targetScrollY;
            renderParallax(currentScrollY);
            rafId = null;
            return;
        }

        currentScrollY += diff * 0.12;
        renderParallax(currentScrollY);
        rafId = window.requestAnimationFrame(animateFrame);
    }

    function onScroll() {
        targetScrollY = window.scrollY || 0;
        updateProgressBar(targetScrollY);

        if (!prefersReduced && layers.length > 0 && rafId === null) {
            rafId = window.requestAnimationFrame(animateFrame);
        }
    }

    window.addEventListener("scroll", onScroll, { passive: true });
    window.addEventListener("resize", function () {
        updateProgressBar(window.scrollY || 0);
    }, { passive: true });

    // Initial paint
    updateProgressBar(targetScrollY);
    renderParallax(currentScrollY);

    // 2) Gentle scroll-reveal for below-the-fold sections & cards
    if (!prefersReduced && "IntersectionObserver" in window) {
        var revealTargets = document.querySelectorAll("main section, main .koko-card");
        var viewportH = window.innerHeight || 800;

        var observer = new IntersectionObserver(function (entries) {
            for (var i = 0; i < entries.length; i++) {
                if (entries[i].isIntersecting) {
                    entries[i].target.classList.add("is-visible");
                    observer.unobserve(entries[i].target);
                }
            }
        }, { threshold: 0.08, rootMargin: "0px 0px -30px 0px" });

        for (var j = 0; j < revealTargets.length; j++) {
            var rect = revealTargets[j].getBoundingClientRect();
            // Only hide elements that start below the visible fold to avoid any initial flicker
            if (rect.top > viewportH * 0.92) {
                revealTargets[j].classList.add("koko-reveal");
                observer.observe(revealTargets[j]);
            }
        }
    }
})();
