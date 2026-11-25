(() => {
    const atmShell = document.querySelector(".atm-shell");
    const panelDerecho = document.getElementById("panel-derecho-contenido");
    const botonesMontos = Array.from(document.querySelectorAll(".btn-monto"));

    if (!atmShell || !panelDerecho || botonesMontos.length === 0) {
        return;
    }

    const cuentaId = atmShell.dataset.cuentaId;
    let montoSeleccionado = null;
    let claveIdempotencia = null;
    let retiroCompletado = false;
    let procesando = false;

    function generarUuid() {
        if (window.crypto && typeof window.crypto.randomUUID === "function") {
            return window.crypto.randomUUID();
        }
        return "xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx".replace(/[xy]/g, (c) => {
            const r = (Math.random() * 16) | 0;
            const v = c === "x" ? r : (r & 0x3) | 0x8;
            return v.toString(16);
        });
    }

    function marcarBotonActivo(botonActivo) {
        botonesMontos.forEach((btn) => {
            btn.classList.remove("active", "btn-primary", "text-white");
            btn.classList.add("btn-outline-primary");
        });

        if (botonActivo) {
            botonActivo.classList.remove("btn-outline-primary");
            botonActivo.classList.add("active", "btn-primary", "text-white");
        }
    }

    function mostrarErrorEnPanel(mensaje) {
        panelDerecho.innerHTML = `
            <div class="alert alert-danger mb-0" role="alert">
                <h3 class="h6 fw-bold mb-1">No se pudo cargar la vista previa</h3>
                <p class="mb-0 small">${mensaje}</p>
            </div>
        `;
    }

    async function cargarVistaPrevia(boton) {
        if (retiroCompletado || procesando) {
            return;
        }

        const monto = Number(boton.dataset.monto);
        if (!Number.isFinite(monto) || monto <= 0) {
            return;
        }

        montoSeleccionado = monto;
        // Cada nueva intención o cambio de monto genera una clave de idempotencia distinta.
        claveIdempotencia = generarUuid();
        marcarBotonActivo(boton);

        panelDerecho.innerHTML = `
            <div class="text-center py-5 text-muted">
                <div class="spinner-border text-primary mb-2" role="status"></div>
                <p class="small mb-0">Calculando vista previa...</p>
            </div>
        `;

        try {
            const url = `/Retiro/VistaPreviaParcial?cuentaId=${encodeURIComponent(cuentaId)}&monto=${encodeURIComponent(monto)}`;
            const response = await fetch(url, {
                method: "GET",
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            if (!response.ok) {
                let mensaje = "Ocurrió un error al consultar la vista previa.";
                try {
                    const data = await response.json();
                    if (data && data.error) {
                        mensaje = data.error;
                    }
                } catch {
                    // Ignorar si no es JSON
                }
                mostrarErrorEnPanel(mensaje);
                return;
            }

            const html = await response.text();
            panelDerecho.innerHTML = html;
            enlazarConfirmacion();
        } catch {
            mostrarErrorEnPanel("Error de comunicación con el servidor.");
        }
    }

    function enlazarConfirmacion() {
        const btnConfirmar = document.getElementById("btn-confirmar-retiro");
        const alertError = document.getElementById("retiro-error-alert");

        if (!btnConfirmar) {
            return;
        }

        btnConfirmar.addEventListener("click", async () => {
            if (procesando || retiroCompletado || btnConfirmar.disabled) {
                return;
            }

            procesando = true;
            btnConfirmar.disabled = true;
            btnConfirmar.textContent = "Procesando retiro...";

            if (alertError) {
                alertError.classList.add("d-none");
                alertError.textContent = "";
            }

            try {
                const response = await fetch("/Retiro/ConfirmarParcial", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "X-Requested-With": "XMLHttpRequest"
                    },
                    body: JSON.stringify({
                        cuentaId,
                        montoRetiro: montoSeleccionado,
                        claveIdempotencia
                    })
                });

                if (!response.ok) {
                    let mensaje = "No se pudo completar el retiro.";
                    try {
                        const data = await response.json();
                        if (data && data.error) {
                            mensaje = data.error;
                        }
                    } catch {
                        // Ignorar si no es JSON
                    }

                    if (alertError) {
                        alertError.textContent = mensaje;
                        alertError.classList.remove("d-none");
                    }

                    btnConfirmar.disabled = false;
                    btnConfirmar.textContent = "Retirar efectivo";
                    return;
                }

                const reciboHtml = await response.text();
                retiroCompletado = true;
                botonesMontos.forEach((b) => {
                    b.disabled = true;
                });

                panelDerecho.innerHTML = reciboHtml;

                const btnNuevo = document.getElementById("btn-nuevo-retiro");
                if (btnNuevo) {
                    btnNuevo.addEventListener("click", () => {
                        window.location.href = `/Retiro?cuentaId=${encodeURIComponent(cuentaId)}`;
                    });
                }
            } catch {
                if (alertError) {
                    alertError.textContent = "Error de red al confirmar el retiro. Puedes reintentar de forma segura.";
                    alertError.classList.remove("d-none");
                }
                btnConfirmar.disabled = false;
                btnConfirmar.textContent = "Retirar efectivo";
            } finally {
                procesando = false;
            }
        });
    }

    botonesMontos.forEach((boton) => {
        boton.addEventListener("click", () => cargarVistaPrevia(boton));
    });
})();
