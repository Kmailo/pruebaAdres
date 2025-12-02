class VistaAdquisiciones {
    constructor() {
        this.tablaCuerpo = document.getElementById('cuerpo-tabla');
        this.modalFormulario = document.getElementById('modal-formulario');
        this.modalHistorial = document.getElementById('modal-historial');
        this.formulario = document.getElementById('formulario-adquisicion');
        this.listaHistorial = document.getElementById('lista-historial');
        this.contenedorErrores = document.getElementById('errores-formulario');

        this.formateadorMoneda = new Intl.NumberFormat('es-CO', {
            style: 'currency',
            currency: 'COP',
            minimumFractionDigits: 0
        });

        this.regexFechaDDMMYYYY = /^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/(19|20)\d\d$/;
    }
    convertirIsoAFormatoVisual(fechaIso) {
        const date = new Date(fechaIso);

        if (isNaN(date.getTime())) {
            return "Fecha inválida";
        }

        const options = {
            day: '2-digit',
            month: '2-digit',
            year: 'numeric'
        };

        const formatter = new Intl.DateTimeFormat('es-ES', options);
        return formatter.format(date);
    }

    convertirVisualAFormatoIso(fechaVisual) {
        if (!this.regexFechaDDMMYYYY.test(fechaVisual)) {
            return null; // Falla el formato regex básico
        }

        const [dia, mes, ano] = fechaVisual.split('/');

        const d = parseInt(dia, 10);
        const m = parseInt(mes, 10);
        const a = parseInt(ano, 10);

        const fechaObjeto = new Date(a, m - 1, d);

        if (
            fechaObjeto.getFullYear() !== a ||
            fechaObjeto.getMonth() !== (m - 1) ||
            fechaObjeto.getDate() !== d
        ) {
            return null; 
        }

        return `${ano}-${mes}-${dia}`;
    }


    mostrarErrorFormulario(mensaje) {
        this.contenedorErrores.textContent = mensaje;
        this.contenedorErrores.style.display = 'block';
        setTimeout(() => {
            this.contenedorErrores.style.display = 'none';
        }, 5000);
    }

    limpiarTabla() {
        this.tablaCuerpo.innerHTML = '';
    }

    renderizarTabla(adquisiciones, eventos) {
        this.limpiarTabla();
        if (adquisiciones.length === 0) {
            this.tablaCuerpo.innerHTML = '<tr><td colspan="8" style="text-align:center">No se encontraron registros</td></tr>';
            return;
        }

        adquisiciones.forEach(adq => {
            const fila = document.createElement('tr');
            fila.style.opacity = adq.activo ? '1' : '0.6';

            const fechaFormateada = this.convertirIsoAFormatoVisual(adq.fechaAdquisicion);
            fila.innerHTML = `
                <td><strong>${adq.id}</strong></td>
                <td>${adq.unidadAdministrativa}</td>
                <td><span style="background:#eef2f7; padding:4px 8px; border-radius:4px; font-size:0.9em">${adq.tipoBienServicio}</span></td>
                <td>${adq.proveedor}</td>
                <td>${fechaFormateada}</td>
                <td>${this.formateadorMoneda.format(adq.valorTotal)}</td>
                <td class="${adq.activo ? 'estado-activo' : 'estado-inactivo'}">
                    ${adq.activo ? 'Activo' : 'Inactivo'}
                </td>
                <td>
                    <div class="acciones-fila">
                        <button class="btn-icono btn-editar" title="Editar">✏️</button>
                        <button class="btn-icono btn-historial" title="Historial">🕒</button>
                        <button class="btn-icono btn-estado" title="${adq.activo ? 'Desactivar' : 'Activar'}">
                            ${adq.activo ? '❌' : '✅'}
                        </button>
                    </div>
                </td>
            `;

            fila.querySelector('.btn-editar').onclick = () => eventos.onEditar(adq.id);
            fila.querySelector('.btn-historial').onclick = () => eventos.onVerHistorial(adq.id);
            fila.querySelector('.btn-estado').onclick = () => eventos.onCambiarEstado(adq.id, !adq.activo);

            this.tablaCuerpo.appendChild(fila);
        });
    }

    mostrarModalFormulario(datos = null) {
        this.formulario.reset();
        this.contenedorErrores.style.display = 'none';
        document.getElementById('campo-id').value = '';
        document.getElementById('titulo-modal').innerText = datos ? 'Editar Adquisición' : 'Nueva Adquisición';

        if (datos) {
            const fechaFormateada = this.convertirIsoAFormatoVisual(datos.fechaAdquisicion);
            document.getElementById('campo-id').value = datos.id;
            document.getElementById('campo-unidad').value = datos.unidadAdministrativa;
            document.getElementById('campo-presupuesto').value = datos.presupuesto;

            document.getElementById('campo-fecha').value = fechaFormateada;

            document.getElementById('campo-tipo').value = datos.tipoBienServicio;
            document.getElementById('campo-proveedor').value = datos.proveedor;
            document.getElementById('campo-cantidad').value = datos.cantidad;
            document.getElementById('campo-valor-unitario').value = datos.valorUnitario;
            document.getElementById('campo-documentacion').value = datos.documentacion;
            this.actualizarTotal();
        }

        this.modalFormulario.showModal();
    }

    cerrarModalFormulario() {
        this.modalFormulario.close();
    }

    mostrarModalHistorial(historial) {
        this.listaHistorial.innerHTML = '';
        [...historial].reverse().forEach(h => {
            const item = document.createElement('li');
            const fecha = new Date(h.fechaCambio).toLocaleString('es-CO');
            item.innerHTML = `
                <div><strong>${h.accion}</strong></div>
                <div class="meta-historia">${fecha}</div>
                <div>${h.detalle}</div>
            `;
            this.listaHistorial.appendChild(item);
        });
        this.modalHistorial.showModal();
    }

    cerrarModalHistorial() {
        this.modalHistorial.close();
    }

    leerDatosFormulario() {
        const fechaVisual = document.getElementById('campo-fecha').value;
        const fechaIso = this.convertirVisualAFormatoIso(fechaVisual);

        if (!fechaIso) {
            throw new Error("El formato de fecha es inválido. Debe ser DD/MM/AAAA y ser una fecha existente.");
        }

        return {
            unidadAdministrativa: document.getElementById('campo-unidad').value,
            presupuesto: Number(document.getElementById('campo-presupuesto').value),
            fechaAdquisicion: fechaIso,
            tipoBienServicio: document.getElementById('campo-tipo').value,
            proveedor: document.getElementById('campo-proveedor').value,
            cantidad: Number(document.getElementById('campo-cantidad').value),
            valorUnitario: Number(document.getElementById('campo-valor-unitario').value),
            documentacion: document.getElementById('campo-documentacion').value
        };
    }

    actualizarTotal() {
        const cant = document.getElementById('campo-cantidad').value;
        const val = document.getElementById('campo-valor-unitario').value;
        const total = (cant * val) || 0;
        document.getElementById('campo-valor-total').value = this.formateadorMoneda.format(total);
    }
}