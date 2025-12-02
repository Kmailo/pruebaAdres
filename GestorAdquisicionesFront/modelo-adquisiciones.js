class ModeloAdquisiciones {
    constructor() {
        this.claveAlmacenamiento = 'adres_adquisiciones_v1';
        this.adquisiciones = []
        this.baseUrl = "http://localhost:7056/api/Adquisiciones/";
    }
    async _request(endpoint, options = {}) {
        try {
            const response = await fetch(`${this.baseUrl}${endpoint}`, {
                ...options,
                headers: {
                    'Content-Type': 'application/json',
                    ...options.headers
                }
            });

            if (!response.ok) {
                const errorData = await response.text();
                throw new Error(`Error ${response.status}: ${errorData || response.statusText}`);
            }

            if (response.status === 204) return null;

            return await response.json();
        } catch (error) {
            console.error('Error en la petición API:', error);
            throw error;
        }
    }
    cargarDatos() {
        const datosLocales = localStorage.getItem(this.claveAlmacenamiento);
        return datosLocales ? JSON.parse(datosLocales) : [];
    }

    async guardarDatosAsync(datos) {
        return await this._request('', {
            method: 'POST',
            body: JSON.stringify(datos)
        });
    }

    inicializarConMock(mockData) {
        if (this.adquisiciones.length === 0) {
            this.adquisiciones = mockData;
        }
    }

    async obtenerTodos() {
        var filtros = {}
        const params = new URLSearchParams();

        if (filtros.proveedor) params.append('proveedor', filtros.proveedor);
        if (filtros.tipoBienServicio) params.append('tipoBienServicio', filtros.tipoBienServicio);
        if (filtros.fechaDesde) params.append('fechaDesde', filtros.fechaDesde);

        const queryString = params.toString() ? `?${params.toString()}` : ''
        var datos = await this._request(`${queryString}`, { method: 'GET' });
        this.adquisiciones = datos;
        return this.adquisiciones;
    }

    obtenerPorId(id) {
        return this.adquisiciones.find(adq => adq.id === id);
    }

    async crearAdquisicion(datos) {
        const nuevaAdquisicion = {
            id: `ADQ-${new Date().getFullYear()}-${Date.now().toString().slice(-4)}`,
            ...datos,
            valorTotal: datos.cantidad * datos.valorUnitario,
            activo: true,
            historial: [{
                fechaCambio: new Date().toISOString(),
                accion: 'Creación',
                detalle: 'Registro inicial del sistema'
            }]
        };
        const adquisicionOriginal = {
            id: `ADQ-${new Date().getFullYear()}-${Date.now().toString().slice(-4)}`,
            ...datos,
            historial: [{
                fechaCambio: new Date().toISOString(),
                accion: 'Creación',
                detalle: 'Registro inicial del sistema'
            }]
        };
        this.adquisiciones.push(nuevaAdquisicion);
        await this.guardarDatosAsync(adquisicionOriginal);
        return nuevaAdquisicion;
    }

    async actualizarAdquisicion(id, nuevosDatos) {
        const indice = this.adquisiciones.findIndex(adq => adq.id === id);
        if (indice !== -1) {
            const estadoAnterior = { ...this.adquisiciones[indice] };

            const historialActualizado = [{
                fechaCambio: new Date().toISOString(),
                accion: 'Modificación',
                detalle: 'Actualización de campos informativos'
            }];

            this.adquisiciones[indice] = {
                ...estadoAnterior,
                ...nuevosDatos,
                valorTotal: nuevosDatos.cantidad * nuevosDatos.valorUnitario,
                historial: historialActualizado
            };
            await this._request(id, {
                method: 'PUT',
                body: JSON.stringify(this.adquisiciones[indice])
            });
        }
    }

    async cambiarEstado(id, activo) {
        const indice = this.adquisiciones.findIndex(adq => adq.id === id);
        if (indice !== -1) {
            this.adquisiciones[indice].activo = activo;
            this.adquisiciones[indice].historial.push({
                fechaCambio: new Date().toISOString(),
                accion: activo ? 'Reactivación' : 'Desactivación',
                detalle: activo ? 'Elemento reactivado' : 'Baja lógica del sistema'
            });
            await this._request(`cambiar-estado/${id}`, {
                method: 'PUT',
                body: JSON.stringify(this.adquisiciones[indice])
            });
        }
    }

    filtrar(termino, estado) {
        return this.adquisiciones.filter(adq => {
            const coincideTexto = termino === '' ||
                adq.proveedor.toLowerCase().includes(termino) ||
                adq.unidadAdministrativa.toLowerCase().includes(termino) ||
                adq.tipoBienServicio.toLowerCase().includes(termino);

            const coincideEstado = estado === 'todos' ||
                (estado === 'activo' && adq.activo) ||
                (estado === 'inactivo' && !adq.activo);

            return coincideTexto && coincideEstado;
        });
    }
}