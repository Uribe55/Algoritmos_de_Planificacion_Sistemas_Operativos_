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
    public partial class Fmr_ResolucionSJF : Form
    {
        Cola colaInicial;
        List<Nodo> colaListos;
        int contadorTiempo;
        List<ResultadoProceso> resultados;
        // Se usa Nodo en lugar de NodoPrioridades
        List<Nodo> procesosOriginales; // Guarda los procesos originales para consulta
        Nodo procesoEjecutando;
        public Fmr_ResolucionSJF(Cola objeto)
        {
            InitializeComponent();
            colaInicial = objeto;
            colaListos = new List<Nodo>();
            resultados = new List<ResultadoProceso>();
            procesosOriginales = new List<Nodo>(); // Inicializar como lista de Nodo
            procesoEjecutando = null;

            // Guardar copia de los procesos originales
            Nodo actual = colaInicial.DevolverFrente();
            while (actual != null)
            {
                // Clonamos la información usando la clase Nodo
                procesosOriginales.Add(new Nodo
                {
                    Proceso = actual.Proceso,
                    // Nota: Se elimina la referencia a 'Prioridad' si la clase Nodo no la tiene.
                    // Si Nodo tuviera 'Prioridad', la ignoraríamos para SJF.
                    TCpu = actual.TCpu,
                    TLlegada = actual.TLlegada
                });
                actual = actual.Direccion;
            }
        }

        private void Dtg_Resultados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Fmr_ResolucionSJF_Load(object sender, EventArgs e)
        {
            // DataGrid de simulación paso a paso
            Dtg_Resolucion.Rows.Clear();
            Dtg_Resolucion.Columns.Clear();
            Dtg_Resolucion.Columns.Add("Tiempo", "Tiempo");
            Dtg_Resolucion.Columns.Add("Ejecucion", "Ejecución");
            Dtg_Resolucion.Columns.Add("Preparado", "Preparado (SJF)");

            // DataGrid de resultados finales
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
            // Mover procesos que llegan en t=0
            MoverProcesosListos();
            if (procesoEjecutando == null && colaListos.Count > 0)
            {
                DecidirProcesoAEjecutar();
            }
            string preparadosInicial = ObtenerColaPreparados();
            Dtg_Resolucion.Rows.Add("0", "⌀", preparadosInicial);
            contadorTiempo = 1;

            // Mientras haya procesos por llegar, listos o en ejecución
            while (!colaInicial.ColaVacia() || colaListos.Count > 0 || procesoEjecutando != null)
            {
                // Mover procesos que ya llegaron
                MoverProcesosListos();

                // Si la CPU está libre, elegir el proceso con el menor T.CPU
                if (procesoEjecutando == null && colaListos.Count>0)
                {
                    DecidirProcesoAEjecutar();
                }

                EjecutarProceso(); // Ejecuta 1 unidad de tiempo

                contadorTiempo++;
            }
        }
        private void DecidirProcesoAEjecutar()
        {
            if (colaListos.Any())
            {
                    colaListos = colaListos.OrderBy(p => p.TCpu).ThenBy(p => p.TLlegada).ToList();
                // Clonar el proceso seleccionado para ponerlo en ejecución
                Nodo mejorProceso = colaListos[0];
                procesoEjecutando = new Nodo()
                    {
                        Proceso = mejorProceso.Proceso,
                        TCpu = mejorProceso.TCpu,
                        TLlegada = mejorProceso.TLlegada
                    };
                    colaListos.RemoveAt(0);
            }
        }
        /*private Nodo BuscarMejorSJF()
        {
            if (colaListos.ColaVacia()) return null;
            Nodo actual = colaListos.DevolverFrente();
            Nodo mejor = actual;

            while (actual != null)
            {
                // Criterio SJF: Menor TCpu es mejor.
                if (actual.TCpu < mejor.TCpu)
                {
                    mejor = actual;
                }
                else if (actual.TCpu == mejor.TCpu)
                {
                    // Criterio de desempate: FCFS (menor tiempo de llegada).
                    if (actual.TLlegada < mejor.TLlegada)
                    {
                        mejor = actual;
                    }
                }
                actual = actual.Direccion;
            }

            return mejor;
        }*/ 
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
                // Repetir el proceso hasta que ningún nodo más cumpla la condición.
            } while (seMovioAlguno);
        }

        private void EjecutarProceso()
        {
            string ejecucion = "Ø";
            string preparados = ObtenerColaPreparados();

            if (procesoEjecutando != null)
            {
                // Muestra el nombre del proceso y el T.CPU restante (antes de decrementar)
                ejecucion = $"{procesoEjecutando.Proceso}{procesoEjecutando.TCpu}";
                procesoEjecutando.TCpu--;

                // Verificar si el proceso terminó
                if (procesoEjecutando.TCpu == 0)
                {
                    // Obtener datos originales (T.CPU y T.Llegada)
                    Nodo original = procesosOriginales.First(p => p.Proceso == procesoEjecutando.Proceso);
                    int tCpuOriginal = original.TCpu;
                    int tLlegadaOriginal = original.TLlegada;

                    // T. Finalización = El instante de tiempo actual
                    int tFinalizacion = contadorTiempo;

                    // CÁLCULO ESTÁNDAR Y CORREGIDO para SJF No Apropiativo
                    int tiempoRetorno = tFinalizacion - tLlegadaOriginal;
                    int tiempoEspera = tiempoRetorno - tCpuOriginal;
                    if (original.TLlegada != 0)
                    {
                        if (tiempoEspera != 0)
                        {
                            tiempoRetorno =  tiempoRetorno +1;
                            tiempoEspera = tiempoEspera +1;
                        }
                    }
                    if (tiempoEspera < 0) tiempoEspera = 0;

                    resultados.Add(new ResultadoProceso
                    {
                        Proceso = procesoEjecutando.Proceso,
                        TiempoEspera = tiempoEspera,
                        TiempoRetorno = tiempoRetorno
                    });
                    procesoEjecutando = null;
                }
            }

            Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), ejecucion, preparados);
        }

        // 🎯 ObtenerColaPreparados: Ordena por TCpu (SJF) y luego por TLlegada (FCFS tie-breaker).
        private string ObtenerColaPreparados()
        {
           if (!colaListos.Any()) return "⌀";

            var listaOrdenada = colaListos
                .OrderBy(p => p.TCpu)
                .ThenBy(p => p.TLlegada)
                .Select(p => $"{p.Proceso}{p.TCpu}");

            return string.Join(" - ", listaOrdenada);
        }

        // Se cambia el tipo de la cola a Cola
        private void EliminarProceso(Cola cola, char proceso)
        {
            if (cola.ColaVacia()) return;

            Nodo actual = cola.DevolverFrente();
            Nodo anterior = null;

            // Caso especial: si es el primer elemento
            if (actual.Proceso == proceso)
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

        private void Btn_Volver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
