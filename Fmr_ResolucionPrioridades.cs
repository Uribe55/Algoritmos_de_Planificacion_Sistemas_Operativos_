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

            while (!colaResolver.ColaVacia())
            {
                NodoPrioridades menor = BuscarMenorPrioridad();
                Mostrar(menor);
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
        public void Mostrar(NodoPrioridades menorPrioridad)
        {
            int contadorMS = 0;
            NodoPrioridades actual = colaResolver.DevolverFrente();
            if (contadorTiempo == 0)
            {
                Dtg_Resolucion.Columns.Add("", "@");
                contadorTiempo++;
            }
            else
            {
                Dtg_Resolucion.Columns.Add("", menorPrioridad.Proceso.ToString() + (menorPrioridad.TCpu - contadorMS));
                Dtg_Resolucion.Rows.Add(contadorTiempo);
                while (actual != null)
                {
                    if (actual.TLlegada >= contadorTiempo)
                    {
                        Dtg_Resolucion.Rows.Add(actual.Proceso.ToString() + actual.TCpu);
                    }
                }
                contadorTiempo++;
                contadorMS++;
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
