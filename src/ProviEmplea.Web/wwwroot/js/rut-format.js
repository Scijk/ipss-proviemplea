// Formatea en tiempo real los campos de RUT marcados con [data-rut-input].
// El valor enviado al servidor puede incluir puntos y guion; el backend los normaliza.
(() => {
    const format = (value) => {
        const raw = value.toUpperCase().replace(/[^0-9K]/g, "").slice(0, 9);
        // La K solo es válida como dígito verificador (último carácter).
        const clean = raw.replace(/K(?=.)/g, "");
        let body = clean;
        let checkDigit = "";
        if (clean.length >= 8) {
            body = clean.slice(0, -1);
            checkDigit = clean.slice(-1);
        }

        const formattedBody = body.replace(/\B(?=(\d{3})+(?!\d))/g, ".");
        return checkDigit ? `${formattedBody}-${checkDigit}` : formattedBody;
    };

    const apply = (input, keepCaret) => {
        const caret = keepCaret ? (input.selectionStart ?? input.value.length) : input.value.length;
        const significantBeforeCaret = input.value.slice(0, caret).replace(/[^0-9kK]/g, "").length;
        const formatted = format(input.value);
        if (formatted === input.value) {
            return;
        }

        input.value = formatted;
        if (!keepCaret || document.activeElement !== input) {
            return;
        }

        let position = 0;
        let counted = 0;
        while (position < formatted.length && counted < significantBeforeCaret) {
            if (/[0-9K]/.test(formatted[position])) {
                counted++;
            }
            position++;
        }
        input.setSelectionRange(position, position);
    };

    const init = () => {
        document.querySelectorAll("[data-rut-input]").forEach((input) => {
            input.setAttribute("maxlength", "12");
            input.setAttribute("autocomplete", "off");
            apply(input, false);
            input.addEventListener("input", () => apply(input, true));
            input.addEventListener("blur", () => apply(input, false));
        });
    };

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }
})();

