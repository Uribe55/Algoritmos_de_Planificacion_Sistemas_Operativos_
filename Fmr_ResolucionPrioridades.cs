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
    public partial class Fmr_ResolucionPrioridades : Form
    {
        ColaPrioridades colaResolver;
        int contadorTiempo;

        public Fmr_ResolucionPrioridades(ColaPrioridades objeto)
        {
            InitializeComponent();
            colaResolver = objeto;
            contadorTiempo = 0;
        }

        private void Fmr_ResolucionPrioridades_Load(object sender, EventArgs e)
        {
            Dtg_Resolucion.Rows.Clear();
            Dtg_Resolucion.Columns.Clear();

            // Columnas principales
            Dtg_Resolucion.Columns.Add("Tiempo", "Tiempo");
            Dtg_Resolucion.Columns.Add("Ejecucion", "Ejecución");
            Dtg_Resolucion.Columns.Add("Preparado", "Preparado");

            // Simulación
            while (!colaResolver.ColaVacia())
            {
                NodoPrioridades menor = BuscarMenorPrioridad();
                EjecutarProceso(menor);
            }
        }

        public NodoPrioridades BuscarMenorPrioridad()
        {
            NodoPrioridades actual = colaResolver.DevolverFrente();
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

        public void EjecutarProceso(NodoPrioridades proceso)
        {
            // Mostrar ejecución del proceso por cada ms
            for (int i = proceso.TCpu; i > 0; i--)
            {
                string ejecucion = proceso.Proceso.ToString() + i;
                string preparados = ObtenerColaPreparados(proceso.Proceso);

                Dtg_Resolucion.Rows.Add(contadorTiempo.ToString(), ejecucion, preparados);
                contadorTiempo++;
            }

            // Remover el proceso ya ejecutado
            EliminarProceso(proceso.Proceso);
        }

        public string ObtenerColaPreparados(char procesoActual)
        {
            List<string> preparados = new List<string>();
            NodoPrioridades aux = colaResolver.DevolverFrente();

            while (aux != null)
            {
                if (aux.Proceso != procesoActual)
                {
                    preparados.Add(aux.Proceso.ToString() + aux.TCpu.ToString());
                }
                aux = aux.Direccion;
            }

            return string.Join(" - ", preparados);
        }

        public void EliminarProceso(char proceso)
        {
            NodoPrioridades actual = colaResolver.DevolverFrente();
            NodoPrioridades anterior = null;

            while (actual != null)
            {
                if (actual.Proceso == proceso)
                {
                    if (anterior == null)
                    {
                        colaResolver.Desencolar();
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
            this.Hide();
            Fmr_Prioridades fmr_Prioridades = new Fmr_Prioridades();
            fmr_Prioridades.Show();
        }
    }
}
