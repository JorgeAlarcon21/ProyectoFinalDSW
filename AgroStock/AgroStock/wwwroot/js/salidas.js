
document.addEventListener("DOMContentLoaded", function () {

    const formulario = document.getElementById("frmSalida");

    if (!formulario) return;

    const controles = document.getElementById("controlesSalida");
    const selector = document.getElementById("loteSeleccionado");
    const stockDisponible = document.getElementById("stockDisponible");
    const cantidadSalida = document.getElementById("cantidadSalida");
    const tablaCarrito = document.getElementById("tablaCarrito");
    const totalLotes = document.getElementById("totalLotes");
    const totalCantidad = document.getElementById("totalCantidad");
    const observaciones = document.getElementById("observaciones");
    const btnAgregar = document.getElementById("btnAgregar");
    const btnVaciar = document.getElementById("btnVaciar");
    const btnConfirmar = document.getElementById("btnConfirmar");
    const mensaje = document.getElementById("mensajeSalida");

    const carrito = new Map();

    let procesando = false;

    // FORMATO DE CANTIDADES

    const formato = new Intl.NumberFormat("en-US", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });

    function formatear(cantidad) {

        return formato.format(cantidad / 100);

    }

    // MOSTRAR MENSAJES

    function mostrarMensaje(texto, tipo) {

        mensaje.className = "alert alert-" + tipo;

        mensaje.textContent = texto;

    }

    function ocultarMensaje() {

        mensaje.className = "alert d-none";

        mensaje.textContent = "";

    }

    // EVENTO CHANGE: SELECCIONAR LOTE

    selector.addEventListener("change", function () {

        ocultarMensaje();

        cantidadSalida.value = "";

        actualizarStockDisponible();

    });

    // ACTUALIZAR STOCK DISPONIBLE

    function actualizarStockDisponible() {

        const opcion = selector.selectedOptions[0];

        if (!opcion || !opcion.value) {

            stockDisponible.value = "0.00";

            cantidadSalida.removeAttribute("max");

            return;

        }

        const idLote = Number(opcion.value);

        const stock = Math.round(
            Number(opcion.dataset.stock) * 100
        );

        const registrado = carrito.get(idLote);

        const cantidadAgregada =
            registrado ? registrado.cantidad : 0;

        const disponible = stock - cantidadAgregada;

        stockDisponible.value = formatear(disponible);

        cantidadSalida.max = disponible / 100;

    }

    // EVENTO CLICK: AGREGAR AL CARRITO

    btnAgregar.addEventListener("click", function () {

        if (procesando) return;

        ocultarMensaje();

        const opcion = selector.selectedOptions[0];

        if (!opcion || !opcion.value) {

            mostrarMensaje(
                "Debe seleccionar un lote.",
                "warning"
            );

            return;

        }

        const idLote = Number(opcion.value);

        // Trabajar en centesimas evita errores
        // de redondeo al sumar cantidades.

        const cantidad = Math.round(
            Number(cantidadSalida.value) * 100
        );

        const stock = Math.round(
            Number(opcion.dataset.stock) * 100
        );

        if (
            !cantidadSalida.value ||
            !Number.isSafeInteger(cantidad) ||
            cantidad <= 0 ||
            cantidadSalida.validity.stepMismatch
        ) {

            mostrarMensaje(
                "Ingrese una cantidad positiva con máximo dos decimales.",
                "warning"
            );

            return;

        }

        const existente = carrito.get(idLote);

        const cantidadAcumulada =
            (existente ? existente.cantidad : 0) + cantidad;

        if (cantidadAcumulada > stock) {

            mostrarMensaje(
                "La cantidad solicitada supera el stock disponible.",
                "danger"
            );

            return;

        }

        carrito.set(idLote, {

            idLote: idLote,

            codigo: opcion.dataset.codigo,

            producto: opcion.dataset.producto,

            ubicacion: opcion.dataset.ubicacion,

            stock: stock,

            cantidad: cantidadAcumulada

        });

        cantidadSalida.value = "";

        actualizarStockDisponible();

        renderizarCarrito();

        mostrarMensaje(
            "Lote agregado correctamente al carrito.",
            "success"
        );

    });

    // EVENTO CLICK: VACIAR CARRITO

    btnVaciar.addEventListener("click", function () {

        if (procesando || carrito.size === 0) return;

        if (!window.confirm("¿Desea vaciar el carrito?")) {
            return;
        }

        carrito.clear();

        cantidadSalida.value = "";

        actualizarStockDisponible();

        renderizarCarrito();

        mostrarMensaje(
            "El carrito se vació correctamente.",
            "info"
        );

    });

    // CREAR CELDAS DE LA TABLA

    function agregarCelda(fila, texto, clases = "") {

        const celda = document.createElement("td");

        celda.textContent = texto;

        celda.className = clases;

        fila.appendChild(celda);

    }

    // MOSTRAR CARRITO

    function renderizarCarrito() {

        tablaCarrito.replaceChildren();

        let sumaCantidad = 0;

        if (carrito.size === 0) {

            const fila = document.createElement("tr");

            const celda = document.createElement("td");

            celda.colSpan = 7;

            celda.className =
                "text-center text-muted py-4";

            celda.textContent =
                "No hay lotes agregados al carrito.";

            fila.appendChild(celda);

            tablaCarrito.appendChild(fila);

        }

        carrito.forEach(function (item) {

            const fila = document.createElement("tr");

            agregarCelda(
                fila,
                item.codigo,
                "fw-bold"
            );

            agregarCelda(fila, item.producto);

            agregarCelda(fila, item.ubicacion);

            agregarCelda(
                fila,
                formatear(item.stock),
                "text-end"
            );

            agregarCelda(
                fila,
                formatear(item.cantidad),
                "text-end fw-bold"
            );

            agregarCelda(
                fila,
                formatear(item.stock - item.cantidad),
                "text-end fw-bold text-success"
            );

            const acciones = document.createElement("td");

            acciones.className = "text-center";

            const boton = document.createElement("button");

            boton.type = "button";

            boton.className =
                "btn btn-outline-danger btn-sm";

            boton.textContent = "Quitar";

            boton.addEventListener("click", function () {

                if (procesando) return;

                carrito.delete(item.idLote);

                actualizarStockDisponible();

                renderizarCarrito();

                mostrarMensaje(
                    "Lote retirado del carrito.",
                    "info"
                );

            });

            acciones.appendChild(boton);

            fila.appendChild(acciones);

            tablaCarrito.appendChild(fila);

            sumaCantidad += item.cantidad;

        });

        totalLotes.textContent = carrito.size;

        totalCantidad.textContent =
            formatear(sumaCantidad) + " kg";

        btnConfirmar.disabled =
            carrito.size === 0 || procesando;

        btnVaciar.disabled =
            carrito.size === 0 || procesando;

    }

    // EVENTO SUBMIT: REGISTRAR SALIDA

    formulario.addEventListener("submit", async function (e) {

        e.preventDefault();

        ocultarMensaje();

        if (procesando) return;

        if (carrito.size === 0) {

            mostrarMensaje(
                "Debe agregar al menos un lote.",
                "warning"
            );

            return;

        }

        if (observaciones.value.length > 250) {

            mostrarMensaje(
                "Las observaciones no pueden superar 250 caracteres.",
                "warning"
            );

            return;

        }

        const token = formulario.querySelector(
            'input[name="__RequestVerificationToken"]'
        );

        if (!token) {

            mostrarMensaje(
                "No se encontró el token de seguridad.",
                "danger"
            );

            return;

        }

        const confirmar = window.confirm(
            "¿Está seguro de registrar la salida de inventario? " +
            "Se descontará el stock de los lotes seleccionados."
        );

        if (!confirmar) return;

        // PREPARAR LOS DATOS JSON

        const datos = {

            observaciones: observaciones.value.trim(),

            items: Array.from(carrito.values())
                .map(function (item) {

                    return {

                        idLote: item.idLote,

                        cantidad: item.cantidad / 100

                    };

                })

        };

        procesando = true;

        controles.disabled = true;

        btnConfirmar.textContent = "Procesando salida...";

        mostrarMensaje(
            "Registrando salida de inventario...",
            "info"
        );

        let resultadoIncierto = false;
        let completado = false;

        try {

            // PETICION AJAX POST

            const respuesta = await fetch(formulario.action, {

                method: "POST",

                credentials: "same-origin",

                headers: {

                    "Content-Type": "application/json",

                    "Accept": "application/json",

                    "RequestVerificationToken": token.value

                },

                body: JSON.stringify(datos)

            });

            const tipo = respuesta.headers.get("content-type");

            if (!tipo || !tipo.includes("application/json")) {

                throw new Error(
                    "No se recibió una respuesta JSON."
                );

            }

            const resultado = await respuesta.json();

            if (respuesta.status >= 500) {

                throw new Error(
                    "No se pudo confirmar el resultado de la operación."
                );

            }

            if (!respuesta.ok || !resultado.exito) {

                mostrarMensaje(
                    resultado.mensaje ||
                    "No se pudo registrar la salida.",
                    "danger"
                );

                return;

            }

            // TRANSACCION CONFIRMADA

            completado = true;

            carrito.clear();

            renderizarCarrito();

            mostrarMensaje(
                resultado.mensaje,
                "success"
            );

            // MOSTRAR DETALLE DE LA SALIDA

            if (resultado.detalleUrl) {

                window.location.href = resultado.detalleUrl;

            } else {

                mostrarMensaje(
                    "Salida registrada. ID: " +
                    resultado.idSalida +
                    ". Recargue la página antes de otra operación.",
                    "success"
                );

            }

        } catch (error) {

            resultadoIncierto = true;

            mostrarMensaje(
                "No se pudo confirmar el resultado. " +
                "Revise el historial de salidas antes de reintentar.",
                "danger"
            );

            console.error(error);

        } finally {

            procesando = false;

            controles.disabled =
                resultadoIncierto || completado;

            btnConfirmar.textContent =
                "Confirmar salida de inventario";

            renderizarCarrito();

        }

    });

    // INICIALIZAR CARRITO

    actualizarStockDisponible();

    renderizarCarrito();

});
