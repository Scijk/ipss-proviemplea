// Muestra u oculta los campos "Otra competencia" / "Otro idioma" del perfil de talento.
document.querySelectorAll("[data-other-toggle]").forEach((toggle) => {
    const panel = document.getElementById(toggle.dataset.otherToggle);
    if (!panel) {
        return;
    }

    const sync = (focus) => {
        panel.hidden = !toggle.checked;
        // Los controles deshabilitados no se envían, así no viajan valores de un campo oculto.
        panel.querySelectorAll("input, select").forEach((control) => {
            control.disabled = !toggle.checked;
        });
        if (focus && toggle.checked) {
            panel.querySelector("input")?.focus();
        }
    };

    toggle.addEventListener("change", () => sync(true));
    sync(false);
});

