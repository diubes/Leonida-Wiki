(() => {
    const field = document.getElementById("Password");
    const toggle = document.querySelector(".password-toggle");
    const warning = document.getElementById("keyboard-warning");
    toggle.hidden = false;
    function reveal(visible) {
        field.type = visible ? "text" : "password";
        toggle.textContent = visible ? "Скрыть" : "Показать";
    }
    toggle.onclick = () => reveal(field.type === "password");
    field.onkeyup = e => warning.hidden = !e.getModifierState("CapsLock");
    field.onblur = () => warning.hidden = true;
    field.form.addEventListener("submit", () => reveal(false));
    window.addEventListener("pagehide", () => reveal(false));
})();
