using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Algoritmos_de_Planificacion_
{
    public partial class Fmr_Resolucion_Round_Robin : Form
    {
        Cola colaInicial;
        Cola colaListos;
        int contadorTiempo;
        List<ResultadoProceso> resultados;
        List<Nodo> procesosOriginales;
        Nodo procesoEjecutando;
        int quantum;
        int cambioContexto;

        // NUEVO: Diccionarios para registrar tiempos de inicio y finalización
        Dictionary<char, int> tiemposInicioEjecucion;
        Dictionary<char, int> tiemposFinalizacion;

        public Fmr_Resolucion_Round_Robin(Cola objeto, int quantum, int ctx)
        {
            InitializeComponent();

            this.colaInicial = objeto;
            this.colaListos = new Cola();
            this.quantum = Math.Max(1, quantum);
            this.cambioContexto = Math.Max(0, ctx);
            resultados = new List<ResultadoProceso>();
            procesosOriginales = new List<Nodo>();
            procesoEjecutando = null;

            // INICIALIZAR los diccionarios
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

        private void Fmr_Resolucion_Round_Robin_Load(object sender, EventArgs e)
        {
            // Preparar DataGrids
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

        private void Simular()
        {
            // t = 0: mover llegadas con TLlegada <= 0
            MoverProcesosListos();
            string preparadosInicial = ObtenerColaPreparados();
            Dtg_Resolucion.Rows.Add("0", "Ø", preparadosInicial);

            contadorTiempo = 1;

            while (!colaInicial.ColaVacia() || !colaListos.ColaVacia() || procesoEjecutando != null)
            {
                MoverProcesosListos();

                if (procesoEjecutando == null && !colaListos.ColaVacia())
                {
                    procesoEjecutando = colaListos.Desencolar();

                    // REGISTRAR CUÁNDO COMIENZA A EJECUTARSE POR PRIMERA VEZ
                    if (!tiemposInicioEjecucion.ContainsKey(procesoEjecutando.Proceso))
                    {
                        tiemposInicioEjecucion[procesoEjecutando.Proceso] = contadorTiempo;
                    }
                }

                if (procesoEjecutando != null)
                {
                    int slice = 0;
                    while (slice < quantum && procesoEjecutando != null)
                    {
                        string ejecucion = $"{procesoEjecutando.Proceso}{procesoEjecutando.TCpu}";
                        string preparados = ObtenerColaPreparados();
                        Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), ejecucion, preparados);

                        procesoEjecutando.TCpu--;
                        contadorTiempo++;
                        slice++;

                        MoverProcesosListos();

                        if (procesoEjecutando.TCpu == 0)
                        {
                            // CORRECCIÓN: Registrar tiempo de finalización CORRECTO
                            tiemposFinalizacion[procesoEjecutando.Proceso] = contadorTiempo - 1;

                            procesoEjecutando = null;

                            // Cambio de contexto tras finalización
                            if (cambioContexto > 0)
                            {
                                for (int ctxMs = 0; ctxMs < cambioContexto; ctxMs++)
                                {
                                    MoverProcesosListos();
                                    string preparadosCtx = ObtenerColaPreparados();
                                    Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), "CTX", preparadosCtx);
                                    contadorTiempo++;
                                }
                            }
                            break;
                        }
                    }

                    if (procesoEjecutando != null)
                    {
                        colaListos.Encolar(procesoEjecutando);
                        procesoEjecutando = null;

                        if (cambioContexto > 0)
                        {
                            for (int ctxMs = 0; ctxMs < cambioContexto; ctxMs++)
                            {
                                MoverProcesosListos();
                                string preparados = ObtenerColaPreparados();
                                Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), "CTX", preparados);
                                contadorTiempo++;
                            }
                        }
                    }
                }
                else
                {
                    string preparados = ObtenerColaPreparados();
                    Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), "Ø", preparados);
                    contadorTiempo++;
                    MoverProcesosListos();
                }
            }

            // CALCULAR RESULTADOS DESPUÉS DE TERMINAR LA SIMULACIÓN
            CalcularResultadosFinales();
        }

        // NUEVO MÉTODO: Calcular resultados correctamente
        private void CalcularResultadosFinales()
        {
            resultados.Clear();

            foreach (var proceso in procesosOriginales)
            {
                if (tiemposInicioEjecucion.ContainsKey(proceso.Proceso) &&
                    tiemposFinalizacion.ContainsKey(proceso.Proceso))
                {
                    // FÓRMULAS CORRECTAS:
                    // Tiempo de Retorno = Tiempo Finalización - Tiempo Llegada
                    int tiempoRetorno = tiemposFinalizacion[proceso.Proceso] - proceso.TLlegada;

                    // Tiempo de Espera = Tiempo de Retorno - Tiempo de CPU Original
                    int tiempoEspera = tiempoRetorno - proceso.TCpu;
                    Nodo original = procesosOriginales.First(p => p.Proceso == proceso.Proceso);
                    if (original.TLlegada!=0)
                    {
                        tiempoEspera = tiempoEspera +1;
                        tiempoRetorno = tiempoRetorno +1;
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
                colaListos.Encolar(nodo);
                EliminarProceso(colaInicial, nodo.Proceso);
            }
        }

        private string ObtenerColaPreparados()
        {
            List<string> preparados = new List<string>();
            Nodo aux = colaListos.DevolverFrente();

            while (aux != null)
            {
                preparados.Add($"{aux.Proceso}{aux.TCpu}");
                aux = aux.Direccion;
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
            // Mostrar en orden original de llegada
            var orden = procesosOriginales.OrderBy(p => p.TLlegada).ToList();

            foreach (var p in orden)
            {
                var r = resultados.FirstOrDefault(x => x.Proceso == p.Proceso);
                if (r != null)
                    Dtg_Resultados.Rows.Add(r.Proceso, r.TiempoEspera, r.TiempoRetorno);
            }

            if (resultados.Count > 0)
            {
                double promEspera = resultados.Average(r => r.TiempoEspera);
                double promRetorno = resultados.Average(r => r.TiempoRetorno);
                Dtg_Resultados.Rows.Add("Promedio", promEspera.ToString("0.00"), promRetorno.ToString("0.00"));
            } 
        }

        private void Btn_Volver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Grp_Resultados_Enter(object sender, EventArgs e)
        {

        }

        private void Dtg_Resolucion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Fmr_Resolucion_Round_Robin_Load(object sender, EventArgs e)
        {

        }
    }
}