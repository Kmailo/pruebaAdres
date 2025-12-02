
document.addEventListener('DOMContentLoaded', async () => {
    const modelo = new ModeloAdquisiciones();
    const vista = new VistaAdquisiciones();

    // --- Inicialización de Datos ---
    try {
        if (await modelo.obtenerTodos().length == 0) {
            const respuesta = await fetch('datos.json');
            if (!respuesta.ok) throw new Error("No se pudo cargar datos.json");
            const mockData = await respuesta.json();
            modelo.inicializarConMock(mockData);
        }
    } catch (error) {
        console.warn("Iniciando sin datos precargados:", error.message);
    }

    // --- Funciones del Controlador ---

    const actualizarVista = async () => {
        await modelo.obtenerTodos()
        const filtroTexto = document.getElementById('filtro-busqueda').value.toLowerCase();
        const filtroEstado = document.getElementById('filtro-estado').value;
        
        const datosFiltrados = modelo.filtrar(filtroTexto, filtroEstado);
        vista.renderizarTabla(datosFiltrados, {
            onEditar: (id) => {
                const item = modelo.obtenerPorId(id);
                vista.mostrarModalFormulario(item);
            },
            onVerHistorial: (id) => {
                const item = modelo.obtenerPorId(id);
                vista.mostrarModalHistorial(item.historial);
            },
            onCambiarEstado: async (id, nuevoEstado) => {
                if(confirm(`¿Está seguro de ${nuevoEstado ? 'activar' : 'desactivar'} este registro?`)) {
                   await modelo.cambiarEstado(id, nuevoEstado);
                    actualizarVista();
                }
            }
        });
    };


    const inputFecha = document.getElementById('campo-fecha');
    inputFecha.addEventListener('input', (e) => {
        let valor = e.target.value.replace(/\D/g, ''); 
        if (valor.length > 8) valor = valor.substring(0, 8); 

        if (valor.length > 4) {
            e.target.value = `${valor.substring(0, 2)}/${valor.substring(2, 4)}/${valor.substring(4)}`;
        } else if (valor.length > 2) {
            e.target.value = `${valor.substring(0, 2)}/${valor.substring(2)}`;
        } else {
            e.target.value = valor;
        }
    });

    document.getElementById('btn-nueva-adquisicion').addEventListener('click', () => {
        vista.mostrarModalFormulario();
    });

    document.getElementById('btn-cancelar').addEventListener('click', () => {
        vista.cerrarModalFormulario();
    });

    document.getElementById('btn-cerrar-historial').addEventListener('click', () => {
        vista.cerrarModalHistorial();
    });

    document.getElementById('formulario-adquisicion').addEventListener('submit',async (e) => {
        e.preventDefault();
        try {
            const datosFormulario = vista.leerDatosFormulario();
            const idExistente = document.getElementById('campo-id').value;

            if (idExistente) {
                await modelo.actualizarAdquisicion(idExistente, datosFormulario);
            } else {
                await modelo.crearAdquisicion(datosFormulario);
            }
            
            vista.cerrarModalFormulario();
            actualizarVista();
        } catch (error) {
            vista.mostrarErrorFormulario(error.message);
        }
    });

    document.getElementById('filtro-busqueda').addEventListener('input', actualizarVista);
    document.getElementById('filtro-estado').addEventListener('change', actualizarVista);

    document.getElementById('campo-cantidad').addEventListener('input', () => vista.actualizarTotal());
    document.getElementById('campo-valor-unitario').addEventListener('input', () => vista.actualizarTotal());

    actualizarVista();
});