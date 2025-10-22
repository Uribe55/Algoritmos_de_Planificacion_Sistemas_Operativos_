using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmos_de_Planificacion_
{
    public partial class Fmr_Resolucion_SRT : Form
    {
        Cola colaInicial;
        List<Nodo> colaListos;
        int contadorTiempo;
        List<ResultadoProceso> resultados;
        List<Nodo> procesosOriginales;
        Nodo procesoEjecutando;

        // Diccionarios para el cálculo preciso del Tiempo de Espera en SRT
        private Dictionary<char, int> tiempoUltimoDesalojo; // Momento en que el proceso fue desalojado o puesto en cola
        private Dictionary<char, int> tiempoEsperaAcumulado; // Tiempo total que ha esperado

        public Fmr_Resolucion_SRT(Cola objeto)
        {
            InitializeComponent();
            colaInicial = objeto;
            colaListos = new List<Nodo>();
            resultados = new List<ResultadoProceso>();
            procesosOriginales = new List<Nodo>();
            procesoEjecutando = null;

            tiempoUltimoDesalojo = new Dictionary<char, int>();
            tiempoEsperaAcumulado = new Dictionary<char, int>();

            // Guardar copia de los procesos originales
            Nodo actual = colaInicial.DevolverFrente();
            while (actual != null)
            {
                procesosOriginales.Add(new Nodo
                {
                    Proceso = actual.Proceso,
                    TCpu = actual.TCpu,
                    TLlegada = actual.TLlegada
                });
                actual = actual.Direccion;
            }
        }

        private void Fmr_Resolucion_SRT_Load(object sender, EventArgs e)
        {
            // Inicialización de DataGrids...
            Dtg_Resolucion.Rows.Clear();
            Dtg_Resolucion.Columns.Clear();
            Dtg_Resolucion.Columns.Add("Tiempo", "Tiempo");
            Dtg_Resolucion.Columns.Add("Ejecucion", "Ejecución");
            Dtg_Resolucion.Columns.Add("Preparado", "Preparado (SRT)");

            Dtg_Resultados.Rows.Clear();
            Dtg_Resultados.Columns.Clear();
            Dtg_Resultados.Columns.Add("Proceso", "Proceso");
            Dtg_Resultados.Columns.Add("T_espera", "Tiempo de Espera");
            Dtg_Resultados.Columns.Add("T_retorno", "Tiempo de Retorno");

            contadorTiempo = 0;

            Simular();
            MostrarResultados();
        }
        private void Simular()
        {
            // Paso 0: Inicialización en T=0
            MoverProcesosListos();
            Dtg_Resolucion.Rows.Add("0", "⌀", ObtenerColaPreparados());

            contadorTiempo = 1;

            if (procesoEjecutando == null && colaListos.Count > 0)
                DecidirProcesoAEjecutar();

            // Bucle principal de simulación
            while (!colaInicial.ColaVacia() || colaListos.Count > 0 || procesoEjecutando != null)
            {
                MoverProcesosListos();

                // Si hay un proceso ejecutando, verificamos si alguien más corto acaba de llegar
                VerificarDesalojo();

                // Si la CPU está libre, elegimos el siguiente
                if (procesoEjecutando == null && colaListos.Count > 0)
                    DecidirProcesoAEjecutar();

                // Ejecutamos el proceso seleccionado
                EjecutarProceso();

                // Avanzamos el tiempo
                contadorTiempo++;

            }
        }

        private void DecidirProcesoAEjecutar()
        {
            if (!colaListos.Any()) return;

            // 1) Intentamos seleccionar solo entre los que llegaron ANTES del tick actual
            var candidatosPrevios = colaListos
                .Where(p => p.TLlegada < contadorTiempo)
                .OrderBy(p => p.TCpu)
                .ThenBy(p => p.TLlegada)
                .ToList();

            List<Nodo> fuenteSeleccion = candidatosPrevios;

            // 2) Si no hay candidatos que llegaron antes, entonces permitimos seleccionar
            //    entre todos (esto cubre casos en que la CPU está vacía y todos los procesos
            //    en la cola llegaron en este mismo tick)
            if (!fuenteSeleccion.Any())
            {
                fuenteSeleccion = colaListos
                    .OrderBy(p => p.TCpu)
                    .ThenBy(p => p.TLlegada)
                    .ToList();
            }

            // 3) Tomar el mejor proceso de la fuente de selección
            Nodo mejorProceso = fuenteSeleccion.First();

            // Calcular y acumular el tiempo de espera antes de ponerlo en ejecución
            if (tiempoUltimoDesalojo.ContainsKey(mejorProceso.Proceso))
            {
                int tEsperaActual = contadorTiempo - tiempoUltimoDesalojo[mejorProceso.Proceso];
                tiempoEsperaAcumulado[mejorProceso.Proceso] += tEsperaActual;
            }
            else
            {
                // Si no estaba inicializado, lo inicializamos ahora (opcional)
                tiempoEsperaAcumulado[mejorProceso.Proceso] = tiempoEsperaAcumulado.ContainsKey(mejorProceso.Proceso) ? tiempoEsperaAcumulado[mejorProceso.Proceso] : 0;
            }

            // Ponerlo en ejecución y remover de colaListos la instancia concreta
            procesoEjecutando = mejorProceso;

            // Remover el nodo elegido de colaListos (hacerlo por referencia/proceso)
            // buscamos el índice en colaListos original y lo removemos
            int idx = colaListos.FindIndex(p => p.Proceso == mejorProceso.Proceso);
            if (idx >= 0) colaListos.RemoveAt(idx);

            // Marcar el inicio de la ejecución para cálculo futuro si es desalojado
            tiempoUltimoDesalojo[procesoEjecutando.Proceso] = contadorTiempo;
        }


        private void VerificarDesalojo()
        {
            if (procesoEjecutando != null && colaListos.Any())
            {
                // Buscamos el proceso más corto entre los listos
                var procesoMasCortoEnListos = colaListos
                    .OrderBy(p => p.TCpu)
                    .ThenBy(p => p.TLlegada)
                    .First();

                // Solo permitimos desalojo si:
                // 1) su tiempo restante es menor, y
                // 2) el candidato llegó EN UN TIEMPO ANTERIOR al actual (TLlegada < contadorTiempo)
                //    -> así evitamos que un proceso que acaba de llegar en este tick interrumpa ahora mismo.
                if (procesoMasCortoEnListos.TCpu < procesoEjecutando.TCpu
                    && procesoMasCortoEnListos.TLlegada < contadorTiempo)
                {
                    // Ocurre desalojo!

                    // 1. Guardar el tiempo actual para calcular su espera futura (T. Ultimo Desalojo)
                    tiempoUltimoDesalojo[procesoEjecutando.Proceso] = contadorTiempo;

                    // 2. Mover el proceso actual de vuelta a la cola de listos
                    colaListos.Add(procesoEjecutando); // Se añade; se ordenará al decidir

                    // 3. Quitar el proceso de ejecución
                    procesoEjecutando = null;

                    // 4. Decidir el nuevo proceso a ejecutar (será el más corto entre los que ya estaban)
                    DecidirProcesoAEjecutar();
                }
            }
        }

        private void EjecutarProceso()
        {
            string ejecucion = "⌀";
            string preparados = ObtenerColaPreparados();

            if (procesoEjecutando != null)
            {
                // Muestra el nombre del proceso y el T.CPU restante (antes de decrementar)
                ejecucion = $"{procesoEjecutando.Proceso}{procesoEjecutando.TCpu}";

                // 1. Decrementar el tiempo de CPU restante
                procesoEjecutando.TCpu--;

                // 2. Verificar si el proceso terminó
                if (procesoEjecutando.TCpu == 0)
                {
                    // Cálculo de resultados
                    Nodo original = procesosOriginales.First(p => p.Proceso == procesoEjecutando.Proceso);
                    int tCpuOriginal = original.TCpu;
                    int tLlegadaOriginal = original.TLlegada;

                    // T. Finalización = El instante de tiempo actual (contadorTiempo)
                    int tFinalizacion = contadorTiempo;

                    // T. Retorno = T. Finalización - T. Llegada
                    int tiempoRetorno = tFinalizacion - tLlegadaOriginal;

                    // T. Espera: La fórmula universal y más segura para T.Espera
                    int tiempoEspera = tiempoRetorno - tCpuOriginal;
                    if (original.TLlegada != 0)
                    {
                        tiempoEspera = tiempoEspera + 1;
                        tiempoRetorno = tiempoRetorno + 1;
                    }
                        resultados.Add(new ResultadoProceso
                        {
                            Proceso = procesoEjecutando.Proceso,
                            TiempoEspera = tiempoEspera, // Usar la fórmula universal
                            TiempoRetorno = tiempoRetorno
                        });

                        // 🛑 Liberar la CPU
                        procesoEjecutando = null;
                    }
                }
                // 3. Registrar el estado en el DataGrid
                Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), ejecucion, preparados);
            }

        private void MoverProcesosListos()
        {
            // Utilizamos una lista temporal para guardar los procesos a mover,
            // y una lista de procesos a eliminar para evitar modificar la cola mientras se itera.
            List<char> procesosParaEliminar = new List<char>();

            Nodo actual = colaInicial.DevolverFrente();

            while (actual != null)
            {
                // Condición de llegada: TLlegada debe ser <= al instante de tiempo actual
                if (actual.TLlegada <= contadorTiempo)
                {
                    // 1. Clonar y añadir a la cola de listos
                    colaListos.Add(new Nodo
                    {
                        Proceso = actual.Proceso,
                        TCpu = actual.TCpu,
                        TLlegada = actual.TLlegada
                    });

                    // Inicializar el tiempo de espera para el proceso recién llegado
                    tiempoUltimoDesalojo[actual.Proceso] = contadorTiempo;
                    if (!tiempoEsperaAcumulado.ContainsKey(actual.Proceso))
                    {
                        tiempoEsperaAcumulado[actual.Proceso] = 0;
                    }

                    procesosParaEliminar.Add(actual.Proceso);
                }
                actual = actual.Direccion;
            }

            // Eliminar los procesos de la cola inicial fuera del bucle de iteración
            foreach (var proceso in procesosParaEliminar)
            {
                EliminarProceso(colaInicial, proceso);
            }
        }

        private string ObtenerColaPreparados()
        {
            if (!colaListos.Any()) return "⌀";

            var listaOrdenada = colaListos
              .OrderBy(p => p.TCpu)
              .ThenBy(p => p.TLlegada)
              .Select(p => $"{p.Proceso}{p.TCpu}");

            return string.Join(" - ", listaOrdenada);
        }

        private void EliminarProceso(Cola cola, char proceso)
        {
            // ... (código mantenido)
            if (cola.ColaVacia()) return;

            Nodo actual = cola.DevolverFrente();
            Nodo anterior = null;

            // Caso especial: si es el primer elemento
            if (actual != null && actual.Proceso == proceso)
            {
                cola.Desencolar();
                return;
            }

            // Buscar en el resto de la cola
            anterior = actual;
            actual = actual.Direccion;

            while (actual != null)
            {
                if (actual.Proceso == proceso)
                {
                    anterior.Direccion = actual.Direccion;
                    return;
                }
                anterior = actual;
                actual = actual.Direccion;
            }
        }

        private void MostrarResultados()
        {
            var resultadosOrdenados = resultados.OrderBy(r =>
              procesosOriginales.First(p => p.Proceso == r.Proceso).TLlegada);

            foreach (var r in resultadosOrdenados)
            {
                Dtg_Resultados.Rows.Add(r.Proceso, r.TiempoEspera, r.TiempoRetorno);
            }

            // Promedios
            if (resultados.Count > 0)
            {
                double promEspera = resultados.Average(r => r.TiempoEspera);
                double promRetorno = resultados.Average(r => r.TiempoRetorno);
                Dtg_Resultados.Rows.Add("Promedio", promEspera.ToString("0.00"), promRetorno.ToString("0.00"));
            }
        }

        private void Btn_Volver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    // Asumiendo la clase auxiliar ResultadosProceso
    
    // Nota: Asumo que las clases 'Cola' y 'Nodo' tienen la estructura adecuada 
    // (TLlegada, TCpu, Proceso, Direccion, ColaVacia, DevolverFrente, Desencolar).
}
