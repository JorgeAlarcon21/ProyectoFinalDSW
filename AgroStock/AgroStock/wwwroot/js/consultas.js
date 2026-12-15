
document.addEventListener("DOMContentLoaded", function () {

    const formulario = document.getElementById("frmConsultas");
    const tabla = document.getElementById("tablaLotes");
    const totalRegistros = document.getElementById("totalRegistros");
    const stockTotal = document.getElementById("stockTotal");
    const infoPaginacion = document.getElementById("infoPaginacion");
    const paginacion = document.getElementById("paginacionLotes");
    const btnLimpiar = document.getElementById("btnLimpiar");
    const mensaje = document.getElementById("mensajeConsulta");

    if (!formulario) return;

    let peticionActual = null;

    // EVENTO SUBMIT: BOTON BUSCAR
    formulario.addEventListener("submit", function (e) {
        e.preventDefault();
        buscarLotes(1);
    });

    // EVENTO CHANGE: FILTROS AUTOMATICOS
    formulario.querySelectorAll("select").forEach(function (select) {

        select.addEventListener("change", function () {
            buscarLotes(1);
        });

    });

    // EVENTO CLICK: LIMPIAR FILTROS
    btnLimpiar.addEventListener("click", function (e) {

        e.preventDefault();

        formulario.querySelectorAll("input, select")
            .forEach(function (campo) {
                campo.value = "";
            });

        buscarLotes(1);

    });

    // EVENTO CLICK: PAGINACION
    paginacion.addEventListener("click", function (e) {

        const enlace = e.target.closest("a.page-link");

        if (!enlace) return;

        e.preventDefault();

        const url = new URL(enlace.href);

        const pagina = Number(
            url.searchParams.get("pagina")
        ) || 1;

        buscarLotes(pagina);

    });

    // PETICION AJAX MEDIANTE FETCH API
    async function buscarLotes(pagina) {

        if (peticionActual) {
            peticionActual.abort();
        }

        const controlador = new AbortController();
        peticionActual = controlador;

        const parametros = new URLSearchParams(
            new FormData(formulario)
        );

        parametros.set("pagina", pagina);

        const url = new URL(
            formulario.dataset.url,
            window.location.origin
        );

        url.search = parametros.toString();

        mensaje.className = "alert alert-info";
        mensaje.textContent = "Consultando inventario...";

        try {

            const respuesta = await fetch(url, {
                method: "GET",
                headers: {
                    "Accept": "application/json"
                },
                signal: controlador.signal,
                cache: "no-store"
            });

            if (!respuesta.ok) {
                throw new Error("Error al consultar los lotes.");
            }

            const tipo = respuesta.headers.get("content-type");

            if (!tipo || !tipo.includes("application/json")) {
                throw new Error("La respuesta no es JSON.");
            }

            const datos = await respuesta.json();

            if (controlador.signal.aborted) return;

            // ACTUALIZAR INDICADORES
            totalRegistros.textContent = datos.totalRegistros;

            stockTotal.textContent =
                datos.stockTotalFormato + " kg";

            // ACTUALIZAR TABLA
            mostrarLotes(datos.lotes);

            // ACTUALIZAR PAGINACION
            mostrarPaginacion(datos, parametros);

            // ACTUALIZAR URL SIN RECARGAR
            parametros.set("pagina", datos.paginaActual);

            const nuevaUrl = new URL(formulario.action);

            nuevaUrl.search = parametros.toString();

            window.history.replaceState(
                null,
                "",
                nuevaUrl
            );

            mensaje.className = "alert alert-info d-none";

        } catch (error) {

            if (error.name === "AbortError") return;

            mensaje.className = "alert alert-danger";

            mensaje.textContent =
                "No se pudo realizar la consulta. Intente nuevamente.";

            console.error(error);

        } finally {

            if (peticionActual === controlador) {
                peticionActual = null;
            }

        }

    }

    // MOSTRAR RESULTADOS JSON EN LA TABLA
    function mostrarLotes(lotes) {

        tabla.replaceChildren();

        if (lotes.length === 0) {

            const fila = document.createElement("tr");
            const celda = document.createElement("td");

            celda.colSpan = 9;

            celda.className =
                "text-center text-muted py-4";

            celda.textContent =
                "No se encontraron lotes con los filtros seleccionados.";

            fila.appendChild(celda);
            tabla.appendChild(fila);

            return;

        }

        lotes.forEach(function (lote) {

            const fila = document.createElement("tr");

            agregarCelda(fila, lote.codigoLote, "fw-bold");

            agregarCelda(fila, lote.producto);

            agregarCelda(fila, lote.ubicacion);

            agregarCelda(fila, lote.fechaIngreso);

            agregarCelda(fila, lote.ultimaFumigacion);

            // CALIDAD
            agregarEtiqueta(
                fila,
                lote.calidad,
                lote.calidad === "Europa"
                    ? "badge bg-primary"
                    : "badge bg-info text-dark"
            );

            // ESTADO
            agregarEtiqueta(
                fila,
                lote.estado,
                lote.estado === "MP"
                    ? "badge bg-warning text-dark"
                    : "badge bg-success"
            );

            agregarCelda(
                fila,
                lote.stockFormato,
                "text-end fw-bold"
            );

            // BOTON VER DETALLE
            const acciones = document.createElement("td");

            acciones.className = "text-center";

            const detalle = document.createElement("a");

            detalle.href = lote.detalleUrl;

            detalle.className =
                "btn btn-outline-primary btn-sm";

            detalle.textContent = "Ver detalle";

            acciones.appendChild(detalle);
            fila.appendChild(acciones);

            tabla.appendChild(fila);

        });

    }

    // CREAR CELDAS DE TEXTO
    function agregarCelda(fila, valor, clases = "") {

        const celda = document.createElement("td");

        celda.className = clases;
        celda.textContent = valor ?? "";

        fila.appendChild(celda);

    }

    // CREAR ETIQUETAS DE CALIDAD Y ESTADO
    function agregarEtiqueta(fila, valor, clases) {

        const celda = document.createElement("td");
        const etiqueta = document.createElement("span");

        etiqueta.className = clases;
        etiqueta.textContent = valor;

        celda.appendChild(etiqueta);
        fila.appendChild(celda);

    }

    // GENERAR PAGINACION DINAMICA
    function mostrarPaginacion(datos, parametros) {

        paginacion.replaceChildren();

        infoPaginacion.textContent =
            `Página ${datos.paginaActual} de ${datos.totalPaginas}` +
            ` | Total: ${datos.totalRegistros} registros`;

        agregarPagina(
            "Anterior",
            datos.paginaActual - 1,
            datos.paginaActual <= 1,
            false,
            parametros
        );

        const inicio = Math.max(
            1,
            datos.paginaActual - 2
        );

        const fin = Math.min(
            datos.totalPaginas,
            datos.paginaActual + 2
        );

        for (let i = inicio; i <= fin; i++) {

            agregarPagina(
                i,
                i,
                false,
                i === datos.paginaActual,
                parametros
            );

        }

        agregarPagina(
            "Siguiente",
            datos.paginaActual + 1,
            datos.paginaActual >= datos.totalPaginas,
            false,
            parametros
        );

    }

    // CREAR BOTONES DE PAGINACION
    function agregarPagina(
        texto,
        numero,
        deshabilitado,
        activo,
        parametros
    ) {

        const item = document.createElement("li");

        item.className = "page-item";

        if (deshabilitado) {
            item.classList.add("disabled");
        }

        if (activo) {
            item.classList.add("active");
        }

        const elemento = document.createElement(
            deshabilitado || activo ? "span" : "a"
        );

        elemento.className = "page-link";
        elemento.textContent = texto;

        if (activo) {
            elemento.setAttribute("aria-current", "page");
        }

        if (!deshabilitado && !activo) {

            const url = new URL(formulario.action);

            const filtros = new URLSearchParams(parametros);

            filtros.set("pagina", numero);

            url.search = filtros.toString();

            elemento.href = url.toString();

        }

        item.appendChild(elemento);
        paginacion.appendChild(item);

    }

});
