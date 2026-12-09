"use strict";
document.documentElement.classList.add("js");
const toggle = document.querySelector(".menu-toggle");
const navigation = document.querySelector(".main-nav");
if (toggle && navigation) {
    const closeMenu = () => {
        toggle.setAttribute("aria-expanded", "false");
        toggle.setAttribute("aria-label", "Menüyü aç");
        navigation.classList.remove("is-open");
    };
    toggle.addEventListener("click", () => {
        const open = toggle.getAttribute("aria-expanded") !== "true";
        toggle.setAttribute("aria-expanded", String(open));
        toggle.setAttribute("aria-label", open ? "Menüyü kapat" : "Menüyü aç");
        navigation.classList.toggle("is-open", open);
    });
    document.addEventListener("keydown", event => {
        if (event.key === "Escape" && toggle.getAttribute("aria-expanded") === "true") { closeMenu(); toggle.focus(); }
    });
    document.addEventListener("click", event => { if (!event.target.closest(".nav-wrap")) closeMenu(); });
    navigation.addEventListener("click", event => { if (event.target.closest("a")) closeMenu(); });
    window.matchMedia("(min-width: 992px)").addEventListener("change", closeMenu);
}
