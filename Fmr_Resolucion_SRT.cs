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

        private Dictionary<char, int> tiempoUltimoDesalojo; 
        private Dictionary<char, int> tiempoEsperaAcumulado; 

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
            MoverProcesosListos();
            Dtg_Resolucion.Rows.Add("0", "⌀", ObtenerColaPreparados());

            contadorTiempo = 1;

            if (procesoEjecutando == null && colaListos.Count > 0)
                DecidirProcesoAEjecutar();

            while (!colaInicial.ColaVacia() || colaListos.Count > 0 || procesoEjecutando != null)
            {
                MoverProcesosListos();

                VerificarDesalojo();

                if (procesoEjecutando == null && colaListos.Count > 0)
                    DecidirProcesoAEjecutar();

                EjecutarProceso();

                contadorTiempo++;

            }
        }

        private void DecidirProcesoAEjecutar()
        {
            if (!colaListos.Any()) return;

            var candidatosPrevios = colaListos
                .Where(p => p.TLlegada < contadorTiempo)
                .OrderBy(p => p.TCpu)
                .ThenBy(p => p.TLlegada)
                .ToList();

            List<Nodo> fuenteSeleccion = candidatosPrevios;

            if (!fuenteSeleccion.Any())
            {
                fuenteSeleccion = colaListos
                    .OrderBy(p => p.TCpu)
                    .ThenBy(p => p.TLlegada)
                    .ToList();
            }

            Nodo mejorProceso = fuenteSeleccion.First();

            if (tiempoUltimoDesalojo.ContainsKey(mejorProceso.Proceso))
            {
                int tEsperaActual = contadorTiempo - tiempoUltimoDesalojo[mejorProceso.Proceso];
                tiempoEsperaAcumulado[mejorProceso.Proceso] += tEsperaActual;
            }
            else
            {
                tiempoEsperaAcumulado[mejorProceso.Proceso] = tiempoEsperaAcumulado.ContainsKey(mejorProceso.Proceso) ? tiempoEsperaAcumulado[mejorProceso.Proceso] : 0;
            }

            procesoEjecutando = mejorProceso;

            int idx = colaListos.FindIndex(p => p.Proceso == mejorProceso.Proceso);
            if (idx >= 0) colaListos.RemoveAt(idx);

            tiempoUltimoDesalojo[procesoEjecutando.Proceso] = contadorTiempo;
        }


        private void VerificarDesalojo()
        {
            if (procesoEjecutando != null && colaListos.Any())
            {
                var procesoMasCortoEnListos = colaListos
                    .OrderBy(p => p.TCpu)
                    .ThenBy(p => p.TLlegada)
                    .First();

                if (procesoMasCortoEnListos.TCpu < procesoEjecutando.TCpu
                    && procesoMasCortoEnListos.TLlegada < contadorTiempo)
                {
                    tiempoUltimoDesalojo[procesoEjecutando.Proceso] = contadorTiempo;

                    colaListos.Add(procesoEjecutando); // Se añade; se ordenará al decidir

                    procesoEjecutando = null;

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
                        tiempoEspera = tiempoEspera + 1;
                        tiempoRetorno = tiempoRetorno + 1;
                    }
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

        private void MoverProcesosListos()
        {
            List<char> procesosParaEliminar = new List<char>();

            Nodo actual = colaInicial.DevolverFrente();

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
                    tiempoUltimoDesalojo[actual.Proceso] = contadorTiempo;
                    if (!tiempoEsperaAcumulado.ContainsKey(actual.Proceso))
                    {
                        tiempoEsperaAcumulado[actual.Proceso] = 0;
                    }

                    procesosParaEliminar.Add(actual.Proceso);
                }
                actual = actual.Direccion;
            }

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
            if (cola.ColaVacia()) return;

            Nodo actual = cola.DevolverFrente();
            Nodo anterior = null;

            if (actual != null && actual.Proceso == proceso)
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

        private void Btn_Volver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
