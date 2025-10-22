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
    public partial class Fmr_Seleccion : Form
    {
        public Fmr_Seleccion()
        {
            InitializeComponent();
        }

        private void Cbo_Seleccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Cbo_Seleccion.SelectedIndex == 0)
            {
                this.Hide();
                Fmr_Prioridades fmr_prioridades = new Fmr_Prioridades();
                fmr_prioridades.Show();
            }
            else if (Cbo_Seleccion.SelectedIndex == 1)
            {
                this.Hide();
                Fmr_FCFS fmr_FCFS = new Fmr_FCFS();
                fmr_FCFS.Show();
            }
            else if (Cbo_Seleccion.SelectedIndex == 2)
            {
                this.Hide();
                Fmr_SJF fmr_SJF = new Fmr_SJF();
                fmr_SJF.Show();
            }
            else if (Cbo_Seleccion.SelectedIndex == 3)
            {
                this.Hide();
                Fmr_SRT fmr_SRT = new Fmr_SRT();
                fmr_SRT.Show();
            }
            else if (Cbo_Seleccion.SelectedIndex == 4)
            {
                this.Hide();
                Fmr_Round_Robin fmr_Round_Robin = new Fmr_Round_Robin();
                fmr_Round_Robin.Show();
            }
        }

        private void Btn_Salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
