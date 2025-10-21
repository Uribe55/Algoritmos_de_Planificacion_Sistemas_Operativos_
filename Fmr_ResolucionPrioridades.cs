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
            ColaPrioridades colaInicial;   // Cola original con tiempos de llegada
            ColaPrioridades colaListos;    // Cola de procesos listos
            int contadorTiempo;

            // Lista para resultados finales
            List<ResultadoProceso> resultados;
            // 💡 NUEVA VARIABLE: Guarda los procesos originales (antes de ser consumidos) para consulta.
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

                // Guardar copia de los procesos originales
                NodoPrioridades actual = colaInicial.DevolverFrente();
                while (actual != null)
                {
                    // Clonamos para evitar modificar el nodo original que se está pasando al formulario.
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
                // DataGrid de simulación paso a paso
                Dtg_Resolucion.Rows.Clear();
                Dtg_Resolucion.Columns.Clear();
                Dtg_Resolucion.Columns.Add("Tiempo", "Tiempo");
                Dtg_Resolucion.Columns.Add("Ejecucion", "Ejecución");
                Dtg_Resolucion.Columns.Add("Preparado", "Preparado");

                // DataGrid de resultados finales
                Dtg_Resultados.Rows.Clear();
                Dtg_Resultados.Columns.Clear();
                Dtg_Resultados.Columns.Add("Proceso", "Proceso");
                Dtg_Resultados.Columns.Add("T_espera", "Tiempo de Espera");
                Dtg_Resultados.Columns.Add("T_retorno", "Tiempo de Retorno");
                contadorTiempo = 0;
                // 🔹 CPU ociosa inicial en t=0 (solo estética)  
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

                // Mientras haya procesos por llegar o listos
                while (!colaInicial.ColaVacia() || !colaListos.ColaVacia() || procesoEjecutando != null)
                {
                    // Mover procesos que ya llegaron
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
                    // Clonamos el mejor proceso para ponerlo en ejecucion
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
                        // Verificar si el proceso debe moverse (llegó en tiempo anterior o igual)
                        if (actual.TLlegada <= contadorTiempo)
                        {
                            // Clonar el proceso
                            NodoPrioridades nodoClon = new NodoPrioridades()
                            {
                                Proceso = actual.Proceso,
                                Prioridad = actual.Prioridad,
                                TCpu = actual.TCpu,
                                TLlegada = actual.TLlegada
                            };

                            // Agregar a colaListos
                            colaListos.Encolar(nodoClon);

                            // Marcar para eliminar
                            seMovioAlguno = true;
                            break; // Salir y reiniciar la búsqueda
                        }
                        actual = actual.Direccion;
                    }

                    // Si se movió un proceso, eliminarlo de colaInicial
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
                            // Es el primero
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
                        // Si las prioridades son iguales, desempate por el que llegó primero (menor TLlegada)
                        if (actual.TLlegada < mejor.TLlegada)
                        {
                            mejor = actual;
                        }
                    }
                    actual = actual.Direccion;
                }

                return mejor;
            }
            // Implementación corregida de EjecutarProceso()
            private void EjecutarProceso()
            {
                string ejecucion = "Ø";
                string preparados = ObtenerColaPreparados();

                if (procesoEjecutando != null)
                {
                    // Ejecutar el proceso actual
                    // Muestra el nombre del proceso y el T.CPU restante antes de la ejecución
                    ejecucion = $"{procesoEjecutando.Proceso}{procesoEjecutando.TCpu}";
                    procesoEjecutando.TCpu--;

                    // Verificar si el proceso terminó
                    if (procesoEjecutando.TCpu == 0)
                    {
                        // 1. Obtener datos originales
                        // Usar la copia original para T.CPU y T.Llegada
                        NodoPrioridades original = procesosOriginales.First(p => p.Proceso == procesoEjecutando.Proceso);
                        int tCpuOriginal = original.TCpu;

                        // 💡 CÁLCULO DE TIEMPOS CORREGIDO (No Apropiativo)
                        // T. Finalización = El instante de tiempo actual
                        int tFinalizacion = contadorTiempo;

                    // 3. CÁLCULO FINAL 
                    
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
                    

                        // Asegurar que el T. Espera no sea negativo
                        if (tiempoEspera < 0) tiempoEspera = 0;

                        // Asegurar que el proceso se elimine de colaListos
                        EliminarProceso(colaListos, procesoEjecutando.Proceso);

                        resultados.Add(new ResultadoProceso
                        {
                            Proceso = procesoEjecutando.Proceso,
                            TiempoEspera = tiempoEspera,
                            TiempoRetorno = tiempoRetorno
                        });

                        procesoEjecutando = null; // El proceso ha terminado y liberado la CPU
                    }
                }

                Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), ejecucion, preparados);
            }

            // Nota: La función Simular() y DecidirProcesoAEjecutar() deben permanecer iguales.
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

                // 3. Devolver la cadena en el formato solicitado.
                return string.Join(" - ", listaOrdenada);
            }


            private void EliminarProceso(ColaPrioridades cola, char proceso)
            {
                if (cola.ColaVacia()) return;

                NodoPrioridades actual = cola.DevolverFrente();
                NodoPrioridades anterior = null;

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


        private void Btn_Volver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    // Clase auxiliar para guardar resultados
    public class ResultadoProceso
        {
            public char Proceso { get; set; }
            public int TiempoEspera { get; set; }
            public int TiempoRetorno { get; set; }
        }
    }
