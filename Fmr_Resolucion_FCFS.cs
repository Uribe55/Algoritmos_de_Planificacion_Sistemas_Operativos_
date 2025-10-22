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
    public partial class Fmr_Resolucion_FCFS : Form
    {
        Cola colaInicial;
        List<Nodo> colaListos;
        int contadorTiempo;
        List<ResultadoProceso> resultados;
        List<Nodo> procesosOriginales;
        Nodo procesoEjecutando;
        Dictionary<char, int> tiemposInicioEjecucion;
        Dictionary<char, int> tiemposFinalizacion;

        public Fmr_Resolucion_FCFS(Cola objeto)
        {
            InitializeComponent();
            colaInicial = objeto;
            colaListos = new List<Nodo>();
            resultados = new List<ResultadoProceso>();
            procesosOriginales = new List<Nodo>();
            procesoEjecutando = null;
            tiemposInicioEjecucion = new Dictionary<char, int>();
            tiemposFinalizacion = new Dictionary<char, int>();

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

        private void Simular()
        {
            // Tiempo 0 inicial
            MoverProcesosListos();
            string preparadosInicial = ObtenerColaPreparados();
            Dtg_Resolucion.Rows.Add("0", "Ø", preparadosInicial);

            contadorTiempo = 0;

            while (!colaInicial.ColaVacia() || colaListos.Count > 0 || procesoEjecutando != null)
            {
                contadorTiempo++;

                MoverProcesosListos();

                // Si no hay proceso ejecutándose, tomar el primero de la cola (ordenado por llegada)
                if (procesoEjecutando == null && colaListos.Count > 0)
                {
                    // ORDENAR por tiempo de llegada para respetar FCFS
                    colaListos = colaListos.OrderBy(p => p.TLlegada).ToList();
                    procesoEjecutando = colaListos[0];
                    colaListos.RemoveAt(0);

                    // Registrar el tiempo en que comenzó a ejecutarse
                    if (!tiemposInicioEjecucion.ContainsKey(procesoEjecutando.Proceso))
                    {
                        tiemposInicioEjecucion[procesoEjecutando.Proceso] = contadorTiempo;
                    }
                }

                EjecutarCiclo();
            }
        }

        private void MoverProcesosListos()
        {
            List<Nodo> porMover = new List<Nodo>();
            Nodo actual = colaInicial.DevolverFrente();

            while (actual != null)
            {
                if (actual.TLlegada <= contadorTiempo)
                    porMover.Add(actual);
                actual = actual.Direccion;
            }

            foreach (var nodo in porMover)
            {
                // Agregar a la lista manteniendo el orden original
                colaListos.Add(new Nodo
                {
                    Proceso = nodo.Proceso,
                    TCpu = nodo.TCpu,
                    TLlegada = nodo.TLlegada
                });
                EliminarProceso(colaInicial, nodo.Proceso);
            }
        }

        private void EjecutarCiclo()
        {
            string ejecucion = "Ø";
            string preparados = ObtenerColaPreparados();

            if (procesoEjecutando != null)
            {
                ejecucion = $"{procesoEjecutando.Proceso}{procesoEjecutando.TCpu}";
                procesoEjecutando.TCpu--;

                // Si terminó
                if (procesoEjecutando.TCpu == 0)
                {
                    tiemposFinalizacion[procesoEjecutando.Proceso] = contadorTiempo;
                    procesoEjecutando = null;
                }
            }

            Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), ejecucion, preparados);
        }

        // MÉTODO 1: Calcular tiempo de retorno
        private int CalcularTiempoRetorno(char proceso, int tiempoLlegada)
        {
            if (tiemposFinalizacion.ContainsKey(proceso))
            {
                return tiemposFinalizacion[proceso] - tiempoLlegada;
            }
            return 0;
        }

        // MÉTODO 2: Calcular tiempo de espera
        private int CalcularTiempoEspera(char proceso, int tiempoLlegada, int tiempoCPU)
        {
            if (tiemposInicioEjecucion.ContainsKey(proceso) && tiemposFinalizacion.ContainsKey(proceso))
            {
                // Tiempo de espera = Tiempo de retorno - Tiempo de CPU
                int tiempoRetorno = CalcularTiempoRetorno(proceso, tiempoLlegada);
                int tiempoEspera = tiempoRetorno - tiempoCPU;
                return tiempoEspera;
            }
            return 0;
        }
            private void CalcularTodosLosResultados()
        {
            resultados.Clear();
            bool flag = false;

            foreach (var proceso in procesosOriginales)
            {
                if (tiemposInicioEjecucion.ContainsKey(proceso.Proceso) &&
                    tiemposFinalizacion.ContainsKey(proceso.Proceso))
                {

                    int tiempoRetorno = CalcularTiempoRetorno(proceso.Proceso, proceso.TLlegada) + 1;

                    if (proceso.TLlegada < 0 || proceso.TLlegada == 0) { tiempoRetorno = tiempoRetorno - 1; }

                    int tiempoEspera = CalcularTiempoEspera(proceso.Proceso, proceso.TLlegada, proceso.TCpu) + 1;

                    if (proceso.TLlegada < 0 || proceso.TLlegada == 0)
                    {
                        if (flag == false)
                        {
                            tiempoEspera = 0;
                            flag = true;
                        }
                        else
                        {
                            tiempoEspera--;
                        }
                    }

                    resultados.Add(new ResultadoProceso
                    {
                        Proceso = proceso.Proceso,
                        TiempoEspera = tiempoEspera,
                        TiempoRetorno = tiempoRetorno
                    });
                }
            }
        }

        private string ObtenerColaPreparados()
        {
            List<string> preparados = new List<string>();

            // Ordenar por tiempo de llegada para mostrar correctamente la cola de listos
            var colaOrdenada = colaListos.OrderBy(p => p.TLlegada).ToList();

            foreach (var nodo in colaOrdenada)
            {
                preparados.Add($"{nodo.Proceso}{nodo.TCpu}");
            }

            return string.Join(" - ", preparados);
        }

        private void EliminarProceso(Cola cola, char proceso)
        {
            Nodo actual = cola.DevolverFrente();
            Nodo anterior = null;

            while (actual != null)
            {
                if (actual.Proceso == proceso)
                {
                    if (anterior == null)
                        cola.Desencolar();
                    else
                        anterior.Direccion = actual.Direccion;
                    return;
                }
                anterior = actual;
                actual = actual.Direccion;
            }
        }

        private void MostrarResultados()
        {
            Dtg_Resultados.Rows.Clear();

            // Calcular resultados después de completar la simulación
            CalcularTodosLosResultados();

            // MOSTRAR EN ORDEN ORIGINAL (sin ordenar alfabéticamente)
            foreach (var r in resultados)
            {
                Dtg_Resultados.Rows.Add(r.Proceso.ToString(), r.TiempoEspera, r.TiempoRetorno);
            }

            if (resultados.Count > 0)
            {
                double promEspera = resultados.Average(r => r.TiempoEspera);
                double promRetorno = resultados.Average(r => r.TiempoRetorno);
                Dtg_Resultados.Rows.Add("Promedio", promEspera.ToString("0.00"), promRetorno.ToString("0.00"));
            }
        }

        private void Fmr_Resolucion_FCFS_Load_1(object sender, EventArgs e)
        {
            // Configurar DataGrids
            Dtg_Resolucion.Rows.Clear();
            Dtg_Resolucion.Columns.Clear();
            Dtg_Resolucion.Columns.Add("Tiempo", "Tiempo");
            Dtg_Resolucion.Columns.Add("Ejecucion", "Ejecución");
            Dtg_Resolucion.Columns.Add("Preparado", "Preparado");

            Dtg_Resultados.Rows.Clear();
            Dtg_Resultados.Columns.Clear();
            Dtg_Resultados.Columns.Add("Proceso", "Proceso");
            Dtg_Resultados.Columns.Add("T_espera", "Tiempo de Espera");
            Dtg_Resultados.Columns.Add("T_retorno", "Tiempo de Retorno");

            contadorTiempo = 0;
            Simular();
            MostrarResultados();
        }

        private void Btn_Volver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Dtg_Resultados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Dtg_Resolucion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Grp_Resultados_Enter(object sender, EventArgs e)
        {

        }
    }
}