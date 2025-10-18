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
            while (colaResolver.ColaVacia())
            {
                Mostrar(BuscarMenorPrioridad());
            }
        }
        public NodoPrioridades BuscarMenorPrioridad()
        {
            int minimo = colaResolver.DevolverFrente().Prioridad;
            NodoPrioridades puntAux = colaResolver.DevolverFrente();

            while (puntAux != null)
            {
                if (puntAux.Prioridad < minimo)
                {
                    minimo = puntAux.Prioridad;
                }
                puntAux = puntAux.Direccion;
            }

            return puntAux;
        }
        public void Mostrar(NodoPrioridades menorPrioridad)
        {
            int contadorMS = 0;
            NodoPrioridades puntAux = colaResolver.DevolverFrente();
            if (contadorTiempo == 0)
            {
                Dtg_Resolucion.Columns.Add("", "@");
                contadorTiempo++;
            }
            else
            {
                Dtg_Resolucion.Columns.Add("", menorPrioridad.Proceso.ToString() + (menorPrioridad.TCpu - contadorMS));
                Dtg_Resolucion.Rows.Add(contadorTiempo);
                while (puntAux != null)
                {
                    if (puntAux.TLlegada >= contadorTiempo)
                    {
                        Dtg_Resolucion.Rows.Add(puntAux.Proceso.ToString() + puntAux.TCpu);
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
