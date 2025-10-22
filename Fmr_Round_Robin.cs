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
    public partial class Fmr_Round_Robin : Form
    {
        Cola objetoCola;
        public Fmr_Round_Robin()
        {
            InitializeComponent();
            objetoCola = new Cola();
        }

        private void Grp_Procesos_Enter(object sender, EventArgs e)
        {

        }

        private void Btn_Anadir_Click(object sender, EventArgs e)
        {
            try
            {
                Dtg_Procesos.Rows.Clear();

                if (!Chk_T_Llegada.Checked)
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
        public void MostrarCola(Cola cola)
        {
            Nodo puntAux = cola.DevolverFrente();
            Dtg_Procesos.Rows.Clear();
            while (puntAux != null)
            {
                if (Chk_T_Llegada.Checked)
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

        private void Btn_Resolver_Click(object sender, EventArgs e)
        {
            try
            {
                if (objetoCola.ColaVacia())
                {
                    throw new Exception("La cola esta vacia...");
                }

                // Clonar la cola para no modificar la original
                Cola colaParaSimular = objetoCola.ClonarCola();

                // Leer Quantum y Cambio de Contexto del formulario
                int quantum = (int)Nud_Quantum.Value;
                int ctx = Chk_Ctx.Checked ? (int)Nud_Ctx.Value : 0;

                // Abrir formulario de resolución pasando cola, quantum y ctx
                Fmr_Resolucion_Round_Robin fmr = new Fmr_Resolucion_Round_Robin(colaParaSimular, quantum, ctx);
                fmr.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void Btn_Back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Fmr_Seleccion fmr_Seleccion = new Fmr_Seleccion();
            fmr_Seleccion.Show();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            objetoCola = new Cola();
            Dtg_Procesos.Rows.Clear();
            Nud_T_CPU.Value = 1;
            Nud_T_Llegada.Value = 0;
        }
        private void Chk_T_Llegada_CheckedChanged(object sender, EventArgs e)
        {
            if (Chk_T_Llegada.Checked)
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

        private void Chk_Ctx_CheckedChanged(object sender, EventArgs e)
        {
            if (Chk_Ctx.Checked)
            {
                Lbl_Ctx.Visible = true;
                Nud_Ctx.Visible = true;
            }
            else
            {
                Lbl_Ctx.Visible = false;
                Nud_Ctx.Visible = false;
            }
        }
    }
}
