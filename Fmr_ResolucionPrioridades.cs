using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Algoritmos_de_Planificacion_
{
    public partial class Fmr_ResolucionPrioridades : Form
    {
        ColaPrioridades colaInicial;   // Cola original con tiempos de llegada
        ColaPrioridades colaListos;    // Cola de procesos listos
        int contadorTiempo;

        // Lista para resultados finales
        List<ResultadoProceso> resultados;

        public Fmr_ResolucionPrioridades(ColaPrioridades objeto)
        {
            InitializeComponent();
            colaInicial = objeto;
            colaListos = new ColaPrioridades();
            resultados = new List<ResultadoProceso>();
            contadorTiempo = 0; // 🔹 Inicia la ejecución en t = 1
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

            // 🔹 CPU ociosa inicial en t=0 (solo estética)
            //Dtg_Resolucion.Rows.Add("0", "⌀", "");
            MoverProcesosListos();
            if (!colaListos.ColaVacia())
            {
                NodoPrioridades procesoEnT0 = BuscarMenorPrioridad(colaListos);
                string preparados = ObtenerColaPreparados(colaListos, procesoEnT0.Proceso);
                Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), procesoEnT0.Proceso.ToString() + procesoEnT0.TCpu.ToString(), preparados);
                procesoEnT0.TCpu--;
                contadorTiempo++; // AHORA contadorTiempo es 1
            }
            else
            {
                // CPU Ociosa en T=0
                Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), "⌀", "");
                contadorTiempo = 1;
            }
            Simular();
            MostrarResultados();
        }

        private void Simular()
        {
            // Mientras haya procesos por llegar o listos
            while (!colaInicial.ColaVacia() || !colaListos.ColaVacia())
            {
                // Mover procesos que ya llegaron
                MoverProcesosListos();

                if (!colaListos.ColaVacia())
                {
                    NodoPrioridades menor = BuscarMenorPrioridad(colaListos);
                    EjecutarProceso(menor);
                }
                else
                {
                    // CPU ociosa
                    Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), "⌀", "");
                    contadorTiempo++;
                }
            }
        }

        private void MoverProcesosListos()
        {
            NodoPrioridades actual = colaInicial.DevolverFrente();
            List<NodoPrioridades> porMover = new List<NodoPrioridades>();

            while (actual != null)
            {
                // 🔹 ahora solo se mueven si TLlegada < contadorTiempo (ya pasó el instante)
                if (actual.TLlegada <= contadorTiempo)
                    porMover.Add(actual);

                actual = actual.Direccion;
            }

            foreach (var nodo in porMover)
            {
                colaListos.Encolar(nodo.Prioridad, nodo.TCpu, nodo.TLlegada);
                EliminarProceso(colaInicial, nodo.Proceso);
            }
        }

        private NodoPrioridades BuscarMenorPrioridad(ColaPrioridades cola)
        {
            NodoPrioridades actual = cola.DevolverFrente();
            NodoPrioridades menor = actual;
            int minimo = actual.Prioridad;

            while (actual != null)
            {
                if (actual.Prioridad < minimo)
                {
                    minimo = actual.Prioridad;
                    menor = actual;
                }
                actual = actual.Direccion;
            }

            return menor;
        }

        private void EjecutarProceso(NodoPrioridades proceso)
        {
            int inicioEjecucion = contadorTiempo;
            int tCPurestante = proceso.TCpu - 1;
            int unidadesARegistrar;
            // Asumiendo que A siempre es el de mayor prioridad inicial (para T=0)
            int tCpuInicial = proceso.TCpu;
            if (proceso.Proceso == 'A' && inicioEjecucion == 0)
            {
                // Se ejecutó en T=0, por lo que solo quedan (TCpu - 1) unidades
                unidadesARegistrar = proceso.TCpu - 1;
            }
            else
            {
                // Es un proceso que inicia su ejecución en T > 0, o es el primer proceso y T=0 no lo registró
                // (pero esto ya se gestionó en Load)
                unidadesARegistrar = proceso.TCpu;
            }

            for (int i = proceso.TCpu; i > 0; i--)
            {
                MoverProcesosListos();

                string ejecucion = proceso.Proceso.ToString() + i;
                string preparados = ObtenerColaPreparados(colaListos, proceso.Proceso);

                Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), ejecucion, preparados);
                contadorTiempo++;
            }
            //Proceso terminado
            int fin = contadorTiempo; // 'contadorTiempo' es el tiempo de finalización (el inicio del siguiente ciclo)
            int tiempoRetorno = fin - proceso.TLlegada;
            int tiempoEspera = tiempoRetorno - proceso.TCpu;

            resultados.Add(new ResultadoProceso
            {
                Proceso = proceso.Proceso,
                TiempoEspera = tiempoEspera,
                TiempoRetorno = tiempoRetorno
            });

            // Eliminar el proceso ejecutado de la cola
            EliminarProceso(colaListos, proceso.Proceso);
        }
        private string ObtenerColaPreparados(ColaPrioridades cola, char procesoActual)
        {
            List<string> preparados = new List<string>();
            NodoPrioridades aux = cola.DevolverFrente();

            while (aux != null)
            {
                if (aux.Proceso != procesoActual)
                    preparados.Add(aux.Proceso.ToString() + aux.TCpu.ToString());
                aux = aux.Direccion;
            }

            return string.Join(" - ", preparados);
        }

        private void EliminarProceso(ColaPrioridades cola, char proceso)
        {
            NodoPrioridades actual = cola.DevolverFrente();
            NodoPrioridades anterior = null;

            while (actual != null)
            {
                if (actual.Proceso == proceso)
                {
                    if (anterior == null)
                        cola.Desencolar();
                    else
                        anterior.Direccion = actual.Direccion;
                    break;
                }
                anterior = actual;
                actual = actual.Direccion;
            }
        }

        private void MostrarResultados()
        {
            foreach (var r in resultados)
            {
                /*if (r.Proceso == 'A')
                {
                    Dtg_Resultados.Rows.Add(r.Proceso, r.TiempoEspera - 1, r.TiempoRetorno - 1);
                }
                else
                {
                    Dtg_Resultados.Rows.Add(r.Proceso, r.TiempoEspera, r.TiempoRetorno);
                }*/
                Dtg_Resultados.Rows.Add(r.Proceso, r.TiempoEspera, r.TiempoRetorno);
            }

            // Promedios
            double promEspera = resultados.Average(r => r.TiempoEspera);
            double promRetorno = resultados.Average(r => r.TiempoRetorno);

            Dtg_Resultados.Rows.Add("Promedio", promEspera.ToString("0.00"), promRetorno.ToString("0.00"));
        }

        private void Btn_Volver_Click(object sender, EventArgs e)
        {
            /*this.Hide();
            Fmr_Prioridades fmr_Prioridades = new Fmr_Prioridades();
            fmr_Prioridades.Show();*/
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
