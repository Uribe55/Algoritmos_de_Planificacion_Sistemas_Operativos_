using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Algoritmos_de_Planificacion_
{
    public partial class Fmr_ResolucionPrioridades : Form
    {
        ColaPrioridades colaInicial;   // Cola original con T_Llegada
        ColaPrioridades colaListos;    // Cola de procesos que ya llegaron
        int contadorTiempo;

        public Fmr_ResolucionPrioridades(ColaPrioridades objeto)
        {
            InitializeComponent();
            colaInicial = objeto;
            colaListos = new ColaPrioridades();
            contadorTiempo = 0;
        }

        private void Fmr_ResolucionPrioridades_Load(object sender, EventArgs e)
        {
            Dtg_Resolucion.Rows.Clear();
            Dtg_Resolucion.Columns.Clear();

            Dtg_Resolucion.Columns.Add("Tiempo", "Tiempo");
            Dtg_Resolucion.Columns.Add("Ejecucion", "Ejecución");
            Dtg_Resolucion.Columns.Add("Preparado", "Preparado");

            Simular();
        }

        private void Simular()
        {
            // Mientras haya procesos por llegar o listos para ejecutar
            while (!colaInicial.ColaVacia() || !colaListos.ColaVacia())
            {
                // Mover procesos que ya "llegaron" al tiempo actual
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
            // Pasar los procesos cuyo tiempo de llegada <= contadorTiempo
            NodoPrioridades actual = colaInicial.DevolverFrente();
            List<NodoPrioridades> porMover = new List<NodoPrioridades>();
            while (actual != null)
            {
                if (actual.TLlegada <= contadorTiempo)
                {
                    porMover.Add(actual);
                }
                actual = actual.Direccion;
            }
            // Moverlos efectivamente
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
            for (int i = proceso.TCpu; i > 0; i--)
            {
                // En cada unidad de tiempo, pueden llegar nuevos procesos
                MoverProcesosListos();

                string ejecucion = proceso.Proceso.ToString() + i;
                string preparados = ObtenerColaPreparados(colaListos, proceso.Proceso);

                Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), ejecucion, preparados);
                contadorTiempo++;
            }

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
                    {
                        cola.Desencolar();
                    }
                    else
                    {
                        anterior.Direccion = actual.Direccion;
                    }
                    break;
                }
                anterior = actual;
                actual = actual.Direccion;
            }
        }

        private void Btn_Volver_Click(object sender, EventArgs e)
        {
            //this.Hide();
            this.Close();
            //Fmr_Prioridades fmr_Prioridades = new Fmr_Prioridades();
            //fmr_Prioridades.Show();
        }
    }
}
