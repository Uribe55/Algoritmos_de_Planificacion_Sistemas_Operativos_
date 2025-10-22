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
    public partial class Fmr_SRT : Form
    {
        Cola objetoCola, colaAux;
        public Fmr_SRT()
        {
            InitializeComponent();
            objetoCola = new Cola();
            colaAux = new Cola();
        }
        public void MostrarCola(Cola cola)
        {
            Nodo puntAux = cola.DevolverFrente();
            Dtg_Procesos.Rows.Clear();
            while (puntAux != null)
            {
                if (Rad_T_Llegada.Checked)
                {
                    Dtg_Procesos.Rows.Add(puntAux.Proceso, puntAux.TCpu, puntAux.TLlegada);
                }
                else
                {
                    Dtg_Procesos.Rows.Add(puntAux.Proceso, puntAux.TCpu);
                }
                puntAux = puntAux.Direccion;
            }
        }

        private void Btn_Back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Fmr_Seleccion fmr_Seleccion = new Fmr_Seleccion();
            fmr_Seleccion.Show();
        }

        private void Btn_Resolver_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (objetoCola.ColaVacia())
                {
                    throw new Exception("La cola esta vacia...");
                }
                Cola colaParaSimular = objetoCola.ClonarCola();
                Fmr_Resolucion_SRT fmr_Resolucion_FCFS = new Fmr_Resolucion_SRT(colaParaSimular);
                fmr_Resolucion_FCFS.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_Anadir_Click_1(object sender, EventArgs e)
        {
            try
            {
                Dtg_Procesos.Rows.Clear();

                if (!Rad_T_Llegada.Checked)
                {
                    objetoCola.Encolar((int)Nud_T_CPU.Value, 0);
                    MostrarCola(objetoCola);
                }
                else
                {
                    objetoCola.Encolar((int)Nud_T_CPU.Value, (int)Nud_T_Llegada.Value);
                    MostrarCola(objetoCola);
                }
                Nud_T_CPU.Value = 1;
                Nud_T_Llegada.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            
            objetoCola = new Cola();
            Dtg_Procesos.Rows.Clear();
            Nud_T_CPU.Value = 1;
            Nud_T_Llegada.Value = 0;
        }

        private void Rad_T_Llegada_CheckedChanged_1(object sender, EventArgs e)
        {
            if (Rad_T_Llegada.Checked)
            {
                Lbl_T_Llegada.Visible = true;
                Nud_T_Llegada.Visible = true;
                Dtg_Procesos.Columns[2].Visible = true;
            }
            else
            {
                Lbl_T_Llegada.Visible = false;
                Nud_T_Llegada.Visible = false;
                Dtg_Procesos.Columns[2].Visible = false;
            }
        }
    }
}
