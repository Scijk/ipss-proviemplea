document.querySelectorAll("[data-table-search]").forEach((input) => {
    const table = document.getElementById(input.dataset.tableSearch);
    if (!table) {
        return;
    }

    input.addEventListener("input", () => {
        const query = input.value.trim().toLocaleLowerCase();
        // Permite buscar un RUT con o sin puntos y guion.
        const compactQuery = query.replace(/[.\-\s]/g, "");
        table.querySelectorAll("tbody tr").forEach((row) => {
            const text = row.textContent.toLocaleLowerCase();
            const compactText = text.replace(/[.\-\s]/g, "");
            row.hidden = !(text.includes(query) || (compactQuery.length > 0 && compactText.includes(compactQuery)));
        });
    });
});

document.querySelectorAll("[data-copy-value]").forEach((button) => {
    button.addEventListener("click", async () => {
        const originalText = button.textContent;
        try {
            await navigator.clipboard.writeText(button.dataset.copyValue);
            button.textContent = "Copiado";
        } catch {
            button.textContent = "No se pudo copiar";
        }
        window.setTimeout(() => {
            button.textContent = originalText;
        }, 1800);
    });
});

document.querySelectorAll("[data-open-dialog]").forEach((button) => {
    button.addEventListener("click", () => {
        const dialog = document.getElementById(button.dataset.openDialog);
        if (dialog instanceof HTMLDialogElement) {
            dialog.showModal();
        }
    });
});

document.querySelectorAll("[data-close-dialog]").forEach((button) => {
    button.addEventListener("click", () => button.closest("dialog")?.close());
});

document.querySelectorAll(".admin-decision-dialog").forEach((dialog) => {
    dialog.addEventListener("click", (event) => {
        if (event.target === dialog) {
            dialog.close();
        }
    });
});

const siiChecks = [...document.querySelectorAll("[data-sii-check]")];
if (siiChecks.length > 0) {
    const approveButton = document.getElementById("open-approve-dialog");
    const confirmButton = document.getElementById("confirm-approve-company");
    const summary = document.getElementById("approval-check-summary");
    const syncApprovalState = () => {
        let completed = 0;
        const items = siiChecks.map((checkbox) => {
            const name = checkbox.dataset.siiCheck;
            const hiddenInput = document.querySelector(`#company-approve-form [name="${name}"]`);
            if (hiddenInput) {
                hiddenInput.value = checkbox.checked.toString();
            }
            if (checkbox.checked) {
                completed += 1;
            }
            return checkbox.closest("label")?.querySelector("span")?.childNodes[0]?.textContent.trim() ?? "";
        });

        if (summary) {
            summary.replaceChildren(...items.map((item, index) => {
                const entry = document.createElement("li");
                const checked = siiChecks[index].checked;
                entry.textContent = `${checked ? "✓" : "○"} ${item}`;
                entry.classList.toggle("is-complete", checked);
                return entry;
            }));
        }

        const allComplete = completed === siiChecks.length;
        if (approveButton) {
            approveButton.disabled = !allComplete;
            approveButton.title = allComplete ? "" : "Completa las cinco verificaciones del SII";
        }
        if (confirmButton) {
            confirmButton.disabled = !allComplete;
        }
    };

    siiChecks.forEach((checkbox) => checkbox.addEventListener("change", syncApprovalState));
    syncApprovalState();
}

const decisionForm = document.getElementById("company-reject-form");
if (decisionForm) {
    const decisionOptions = [...decisionForm.querySelectorAll('input[name="decisionCode"]')];
    const comment = document.getElementById("decision-comment");
    const outcome = document.getElementById("decision-outcome");
    const confirm = document.getElementById("confirm-company-decision");
    const updateDecision = () => {
        const selected = decisionOptions.find((option) => option.checked);
        const category = selected?.value.split("_", 1)[0];
        const supported = category === "corregible" || category === "fondo";
        const hasComment = comment?.value.trim();
        if (outcome) {
            const messages = {
                corregible: "Se rechaza y se permite corregir y reenviar. Se gasta un envío; si ya es el segundo intento, el caso pasa a Requiere contacto.",
                fondo: "Pasa directamente a Requiere contacto, sin gastar un envío. Un reenvío no resuelve este motivo.",
                respaldo: "Se pediría un documento sin gastar un envío. La solicitud de respaldo todavía no está implementada y no registrará cambios."
            };
            outcome.textContent = messages[category] ?? "Selecciona un motivo para conocer el efecto de esta decisión.";
            outcome.classList.toggle("is-unavailable", category === "respaldo");
        }
        if (confirm) {
            confirm.disabled = !supported || !hasComment;
            confirm.textContent = category === "fondo"
                ? "Registrar y solicitar contacto"
                : "Confirmar no aprobación";
        }
    };

    decisionOptions.forEach((option) => option.addEventListener("change", updateDecision));
    comment?.addEventListener("input", updateDecision);
    updateDecision();
}
