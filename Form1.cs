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
    public partial class Fmr_Prioridades : Form
    {
        ColaPrioridades objetoCola, colaAux;
        public Fmr_Prioridades()
        {
            InitializeComponent();
            objetoCola = new ColaPrioridades();
            colaAux = new ColaPrioridades();
        }

        private void Btn_Anadir_Click(object sender, EventArgs e)
        {
            try
            {
                Dtg_Procesos.Rows.Clear();

                if (!Rad_T_Llegada.Checked)
                {
                    objetoCola.Encolar((int)Nud_Prioridad.Value, (int)Nud_T_CPU.Value, 0);
                    MostrarCola(objetoCola);
                }
                else
                {
                    objetoCola.Encolar((int)Nud_Prioridad.Value, (int)Nud_T_CPU.Value, (int)Nud_T_Llegada.Value);
                    MostrarCola(objetoCola);
                }
                Nud_Prioridad.Value = 1;
                Nud_T_CPU.Value = 1;
                Nud_T_Llegada.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Nud_Prioridad.Value = 1;
            Nud_T_CPU.Value = 1;
            Nud_T_Llegada.Value = 0;
        }
        public void MostrarCola(ColaPrioridades cola)
        {
            NodoPrioridades puntAux = cola.DevolverFrente();
            Dtg_Procesos.Rows.Clear();
            while (puntAux != null)
            {
                if (Rad_T_Llegada.Checked)
                {
                    Dtg_Procesos.Rows.Add(puntAux.Proceso, puntAux.TCpu, puntAux.Prioridad, puntAux.TLlegada);
                }
                else
                {
                    Dtg_Procesos.Rows.Add(puntAux.Proceso, puntAux.TCpu, puntAux.Prioridad);
                }
                puntAux = puntAux.Direccion;
            }
        }

        private void Btn_Resolver_Click(object sender, EventArgs e)
        {
            try
            {
                if (objetoCola.ColaVacia())
                {
                    throw new Exception("La cola esta vacia...");
                }
                ColaPrioridades colaParaSimular = objetoCola.ClonarCola();

                Fmr_ResolucionPrioridades fmr_ResolucionPrioridades = new Fmr_ResolucionPrioridades(colaParaSimular);
                fmr_ResolucionPrioridades.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            objetoCola = new ColaPrioridades();
            Dtg_Procesos.Rows.Clear();
            Nud_Prioridad.Value = 1;
            Nud_T_CPU.Value = 1;
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            objetoCola = new ColaPrioridades();
            Dtg_Procesos.Rows.Clear();
            Nud_Prioridad.Value = 1;
            Nud_T_CPU.Value = 1;
        }

        private void Btn_Back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Fmr_Seleccion fmr_Seleccion = new Fmr_Seleccion();
            fmr_Seleccion.Show();  
        }

        private void Rad_T_Llegada_CheckedChanged(object sender, EventArgs e)
        {
            if (Rad_T_Llegada.Checked)
            {
                Lbl_T_Llegada.Visible = true;
                Nud_T_Llegada.Visible = true;
                Dtg_Procesos.Columns[3].Visible = true;
            }
            else
            {
                Lbl_T_Llegada.Visible = false;
                Nud_T_Llegada.Visible = false;
                Dtg_Procesos.Columns[3].Visible = false;
            }
        }
    }
}
