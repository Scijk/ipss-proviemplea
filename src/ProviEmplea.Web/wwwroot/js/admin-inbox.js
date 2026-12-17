document.querySelectorAll("[data-table-search]").forEach((input) => {
    const table = document.getElementById(input.dataset.tableSearch);
    if (!table) {
        return;
    }

    input.addEventListener("input", () => {
        const query = input.value.trim().toLocaleLowerCase();
        table.querySelectorAll("tbody tr").forEach((row) => {
            row.hidden = !row.textContent.toLocaleLowerCase().includes(query);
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
