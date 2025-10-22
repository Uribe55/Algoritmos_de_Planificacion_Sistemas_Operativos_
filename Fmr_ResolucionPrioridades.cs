    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Windows.Forms;
    using static System.Windows.Forms.VisualStyles.VisualStyleElement;

    namespace Algoritmos_de_Planificacion_
    {
        public partial class Fmr_ResolucionPrioridades : Form
        {
            ColaPrioridades colaInicial;   
            ColaPrioridades colaListos;    
            int contadorTiempo;

            List<ResultadoProceso> resultados;
            List<NodoPrioridades> procesosOriginales;
            NodoPrioridades procesoEjecutando;

            public Fmr_ResolucionPrioridades(ColaPrioridades objeto)
            {
                InitializeComponent();
                colaInicial = objeto;
                colaListos = new ColaPrioridades();
                resultados = new List<ResultadoProceso>();
                procesosOriginales = new List<NodoPrioridades>();
                procesoEjecutando = null;

                NodoPrioridades actual = colaInicial.DevolverFrente();
                while (actual != null)
                {
                    procesosOriginales.Add(new NodoPrioridades
                    {
                        Proceso = actual.Proceso,
                        Prioridad = actual.Prioridad,
                        TCpu = actual.TCpu,
                        TLlegada = actual.TLlegada
                    });
                    actual = actual.Direccion;
                }
            }

            private void Fmr_ResolucionPrioridades_Load(object sender, EventArgs e)
            {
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
                MoverProcesosListos();
                if (procesoEjecutando == null && !colaListos.ColaVacia())
                {
                    DecidirProcesoAEjecutar();
                }
                string preparadosInicial = ObtenerColaPreparados();
                Dtg_Resolucion.Rows.Add("0", "⌀", preparadosInicial);

                contadorTiempo = 1;

                while (!colaInicial.ColaVacia() || !colaListos.ColaVacia() || procesoEjecutando != null)
                {
                    MoverProcesosListos();
                    if (procesoEjecutando == null && !colaListos.ColaVacia())
                    {
                        DecidirProcesoAEjecutar();
                    }

                    EjecutarProceso();

                    contadorTiempo++;
                }
            }
            private void DecidirProcesoAEjecutar()
            {
            if (!colaListos.ColaVacia())
            {
                NodoPrioridades mejorProceso = BuscarMejorPrioridad();

                if (mejorProceso != null)
                {
                    procesoEjecutando = new NodoPrioridades()
                    {
                        Proceso = mejorProceso.Proceso,
                        Prioridad = mejorProceso.Prioridad,
                        TCpu = mejorProceso.TCpu,
                        TLlegada = mejorProceso.TLlegada
                    };

                    EliminarProceso(colaListos, mejorProceso.Proceso);
                }
            }
        }

            private void MoverProcesosListos()
            {

                bool seMovioAlguno;
                do
                {
                    seMovioAlguno = false;
                    NodoPrioridades actual = colaInicial.DevolverFrente();

                    while (actual != null)
                    {
                        if (actual.TLlegada <= contadorTiempo)
                        {
                            NodoPrioridades nodoClon = new NodoPrioridades()
                            {
                                Proceso = actual.Proceso,
                                Prioridad = actual.Prioridad,
                                TCpu = actual.TCpu,
                                TLlegada = actual.TLlegada
                            };

                            colaListos.Encolar(nodoClon);

                            seMovioAlguno = true;
                            break; 
                        }
                        actual = actual.Direccion;
                    }

                    if (seMovioAlguno)
                    {
                        EliminarPrimerProcesoQueCumpleCondicion();
                    }
                } while (seMovioAlguno);
            }
            private void EliminarPrimerProcesoQueCumpleCondicion()
            {
                NodoPrioridades actual = colaInicial.DevolverFrente();
                NodoPrioridades anterior = null;

                while (actual != null)
                {
                    if (actual.TLlegada <= contadorTiempo)
                    {
                        if (anterior == null)
                        {
                            colaInicial.Desencolar();
                        }
                        else
                        {
                            anterior.Direccion = actual.Direccion;
                        }
                        return;
                    }
                    anterior = actual;
                    actual = actual.Direccion;
                }
            }

            private NodoPrioridades BuscarMejorPrioridad()
            {
                if (colaListos.ColaVacia()) return null;
                NodoPrioridades actual = colaListos.DevolverFrente();
                NodoPrioridades mejor = actual;

                while (actual != null)
                {
                    if (actual.Prioridad < mejor.Prioridad)
                    {
                        mejor = actual;
                    }
                    else if (actual.Prioridad == mejor.Prioridad)
                    {
                        if (actual.TLlegada < mejor.TLlegada)
                        {
                            mejor = actual;
                        }
                    }
                    actual = actual.Direccion;
                }

                return mejor;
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
                        NodoPrioridades original = procesosOriginales.First(p => p.Proceso == procesoEjecutando.Proceso);
                        int tCpuOriginal = original.TCpu;

                        int tFinalizacion = contadorTiempo;
                    
                        int tiempoRetorno = tFinalizacion - original.TLlegada;
                    int tiempoEspera = tiempoRetorno - tCpuOriginal;
                    if (original.TLlegada!=0)
                    {
                        if (tiempoEspera != 0)
                        {
                            tiempoEspera = tiempoEspera + 1;
                            tiempoRetorno = tFinalizacion - original.TLlegada + 1;
                        }
                    }
                    

                        if (tiempoEspera < 0) tiempoEspera = 0;

                        EliminarProceso(colaListos, procesoEjecutando.Proceso);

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
                List<NodoPrioridades> procesosEnCola = new List<NodoPrioridades>();
                NodoPrioridades aux = colaListos.DevolverFrente();

                while (aux != null)
                {
                    procesosEnCola.Add(aux);
                    aux = aux.Direccion;
                }
                var listaOrdenada = procesosEnCola
                   .OrderBy(p => p.Prioridad)
                   .ThenBy(p => p.TLlegada)
                   .Select(p => $"{p.Proceso}{p.TCpu}");

                return string.Join(" - ", listaOrdenada);
            }


            private void EliminarProceso(ColaPrioridades cola, char proceso)
            {
                if (cola.ColaVacia()) return;

                NodoPrioridades actual = cola.DevolverFrente();
                NodoPrioridades anterior = null;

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


        private void Btn_Volver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    public class ResultadoProceso
        {
            public char Proceso { get; set; }
            public int TiempoEspera { get; set; }
            public int TiempoRetorno { get; set; }
        }
    }
