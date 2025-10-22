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
            // 1. Mover procesos que llegan en t=0 (A8).
            MoverProcesosListos();

            // Inicializar el tiempo de espera acumulado y el último desalojo
            foreach (var p in colaListos)
            {
                tiempoUltimoDesalojo[p.Proceso] = p.TLlegada;
                tiempoEsperaAcumulado[p.Proceso] = 0;
            }

            // 2. Registrar la situación en T=0 (tal como lo solicitaste).
            string preparadosInicial = ObtenerColaPreparados();
            Dtg_Resolucion.Rows.Add("0", "⌀", preparadosInicial); // Ejecución "⌀" y A8 en Preparados

            contadorTiempo = 1; // La simulación por unidades de tiempo comienza en T=1

            // Bucle principal de la simulación
            while (!colaInicial.ColaVacia() || colaListos.Count > 0 || procesoEjecutando != null)
            {
                // 3. Si la CPU está libre, decidir quién entra. Esto sucede en T=1.
                if (procesoEjecutando == null && colaListos.Count > 0)
                {
                    DecidirProcesoAEjecutar();
                }

                // 4. Ejecutar 1 unidad de tiempo y registrar el estado
                EjecutarProceso();

                // 5. Mover procesos que ya llegaron (para el próximo ciclo).
                MoverProcesosListos();

                // 6. Verificar desalojo: El corazón del SRT.
                VerificarDesalojo();

                contadorTiempo++;
            }
        }

        private void DecidirProcesoAEjecutar()
        {
            if (colaListos.Any())
            {
                // Ordenar por T.CPU restante (SRT) y luego por T.Llegada (FCFS tie-breaker)
                colaListos = colaListos.OrderBy(p => p.TCpu).ThenBy(p => p.TLlegada).ToList();

                Nodo mejorProceso = colaListos[0];

                // Calcular y acumular el tiempo de espera antes de ponerlo en ejecución
                if (tiempoUltimoDesalojo.ContainsKey(mejorProceso.Proceso))
                {
                    int tEsperaActual = contadorTiempo - tiempoUltimoDesalojo[mejorProceso.Proceso];
                    tiempoEsperaAcumulado[mejorProceso.Proceso] += tEsperaActual;
                }

                // Ponerlo en ejecución
                procesoEjecutando = mejorProceso;
                colaListos.RemoveAt(0);

                // Marcar el inicio de la ejecución para el cálculo futuro si es desalojado
                tiempoUltimoDesalojo[procesoEjecutando.Proceso] = contadorTiempo;
            }
        }

        private void VerificarDesalojo()
        {
            if (procesoEjecutando != null && colaListos.Any())
            {
                // Buscamos el proceso más corto entre el que está ejecutando y los listos
                var procesoMasCortoEnListos = colaListos
                    .OrderBy(p => p.TCpu)
                    .ThenBy(p => p.TLlegada)
                    .First();

                if (procesoMasCortoEnListos.TCpu < procesoEjecutando.TCpu)
                {
                    // Ocurre desalojo!

                    // 1. Guardar el tiempo actual para calcular su espera futura (T. Ultimo Desalojo)
                    tiempoUltimoDesalojo[procesoEjecutando.Proceso] = contadorTiempo;

                    // 2. Mover el proceso actual de vuelta a la cola de listos
                    colaListos.Add(procesoEjecutando); // Se añade al final, el ordenamiento se hará en DecidirProcesoAEjecutar

                    // 3. Quitar el proceso de ejecución
                    procesoEjecutando = null;

                    // 4. Inmediatamente decidir el nuevo proceso a ejecutar (el desalojo es instantáneo)
                    DecidirProcesoAEjecutar();
                }
            }
        }

        private void EjecutarProceso()
        {
            string ejecucion = "Ø";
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

                    // T. Espera = T. Retorno - T. CPU Original
                    int tiempoEspera = tiempoEsperaAcumulado.ContainsKey(procesoEjecutando.Proceso)
                                       ? tiempoEsperaAcumulado[procesoEjecutando.Proceso]
                                       : 0;

                    // Aunque la fórmula simplificada (Retorno - CPU) funciona si no hay tiempo ocioso,
                    // el cálculo de espera acumulada es más robusto para algoritmos preemptive.
                    // Usaremos T. Retorno = T. Finalizacion - T. Llegada y T. Espera acumulado.

                    resultados.Add(new ResultadoProceso
                    {
                        Proceso = procesoEjecutando.Proceso,
                        TiempoEspera = tiempoEspera,
                        TiempoRetorno = tiempoRetorno
                    });

                    // 🛑 Liberar la CPU (necesario para evitar el bucle infinito)
                    procesoEjecutando = null;
                }
            }
            // 3. Registrar el estado en el DataGrid
            Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), ejecucion, preparados);
        }

        // MoverProcesosListos, ObtenerColaPreparados, EliminarProceso, MostrarResultados, Btn_Volver_Click
        // y la clase ResultadoProceso se mantienen igual o con cambios mínimos no funcionales.

        // ... (resto de métodos auxiliares)

        private void MoverProcesosListos()
        {
            bool seMovioAlguno;
            do
            {
                seMovioAlguno = false;
                Nodo actual = colaInicial.DevolverFrente();
                char procesoAmover = ' ';

                while (actual != null)
                {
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

                        procesoAmover = actual.Proceso;
                        seMovioAlguno = true;
                        break;
                    }
                    actual = actual.Direccion;
                }

                if (seMovioAlguno)
                {
                    // 2. Eliminar el proceso que acabamos de mover de la cola inicial.
                    EliminarProceso(colaInicial, procesoAmover);
                }
            } while (seMovioAlguno);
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
