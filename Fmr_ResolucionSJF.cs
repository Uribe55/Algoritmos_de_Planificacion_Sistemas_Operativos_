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
        List<Nodo> procesosOriginales; 
        Nodo procesoEjecutando;
        public Fmr_ResolucionSJF(Cola objeto)
        {
            InitializeComponent();
            colaInicial = objeto;
            colaListos = new List<Nodo>();
            resultados = new List<ResultadoProceso>();
            procesosOriginales = new List<Nodo>(); 
            procesoEjecutando = null;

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

        private void Dtg_Resultados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Fmr_ResolucionSJF_Load(object sender, EventArgs e)
        {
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
            MoverProcesosListos();
            if (procesoEjecutando == null && colaListos.Count > 0)
            {
                DecidirProcesoAEjecutar();
            }
            string preparadosInicial = ObtenerColaPreparados();
            Dtg_Resolucion.Rows.Add("0", "⌀", preparadosInicial);
            contadorTiempo = 1;

            while (!colaInicial.ColaVacia() || colaListos.Count > 0 || procesoEjecutando != null)
            {
                MoverProcesosListos();

                if (procesoEjecutando == null && colaListos.Count>0)
                {
                    DecidirProcesoAEjecutar();
                }

                EjecutarProceso(); 
                contadorTiempo++;
            }
        }
        private void DecidirProcesoAEjecutar()
        {
            if (colaListos.Any())
            {
                    colaListos = colaListos.OrderBy(p => p.TCpu).ThenBy(p => p.TLlegada).ToList();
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
                    EliminarProceso(colaInicial, procesoAmover);
                }
            } while (seMovioAlguno);
        }

        private void EjecutarProceso()
        {
            string ejecucion = "Ø";
            string preparados = ObtenerColaPreparados();

            if (procesoEjecutando != null)
            {
                ejecucion = $"{procesoEjecutando.Proceso}{procesoEjecutando.TCpu}";
                procesoEjecutando.TCpu--;

                if (procesoEjecutando.TCpu == 0)
                {
                    Nodo original = procesosOriginales.First(p => p.Proceso == procesoEjecutando.Proceso);
                    int tCpuOriginal = original.TCpu;
                    int tLlegadaOriginal = original.TLlegada;

                    int tFinalizacion = contadorTiempo;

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
            if (cola.ColaVacia()) return;

            Nodo actual = cola.DevolverFrente();
            Nodo anterior = null;

            if (actual.Proceso == proceso)
            {
                cola.Desencolar();
                return;
            }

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
