"use strict";
document.querySelectorAll(".request-form").forEach(form => {
    const summary = form.querySelector(".validation-summary-errors");
    if (summary) summary.focus();
    form.querySelectorAll(".input-validation-error").forEach(input => input.setAttribute("aria-invalid", "true"));
    form.addEventListener("submit", () => {
        if (!form.checkValidity()) return;
        const submit = form.querySelector('[type="submit"]');
        submit.disabled = true;
        submit.setAttribute("aria-busy", "true");
        submit.textContent = "Gönderiliyor…";
    });
});
const success = document.querySelector(".success-message");
if (success) success.focus();
