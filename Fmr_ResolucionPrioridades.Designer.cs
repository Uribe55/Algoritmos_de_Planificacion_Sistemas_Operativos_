namespace Algoritmos_de_Planificacion_
{
    partial class Fmr_ResolucionPrioridades
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Dtg_Resolucion = new System.Windows.Forms.DataGridView();
            this.Grp_Resultados = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Lbl_T_Retorno = new System.Windows.Forms.Label();
            this.Lbl_T_EsperaVacio = new System.Windows.Forms.Label();
            this.Lbl_T_Espera = new System.Windows.Forms.Label();
            this.Btn_Volver = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Dtg_Resolucion)).BeginInit();
            this.Grp_Resultados.SuspendLayout();
            this.SuspendLayout();
            // 
            // Dtg_Resolucion
            // 
            this.Dtg_Resolucion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.Dtg_Resolucion.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.Dtg_Resolucion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dtg_Resolucion.Dock = System.Windows.Forms.DockStyle.Right;
            this.Dtg_Resolucion.Location = new System.Drawing.Point(342, 0);
            this.Dtg_Resolucion.Margin = new System.Windows.Forms.Padding(5);
            this.Dtg_Resolucion.Name = "Dtg_Resolucion";
            this.Dtg_Resolucion.RowHeadersWidth = 51;
            this.Dtg_Resolucion.Size = new System.Drawing.Size(716, 451);
            this.Dtg_Resolucion.TabIndex = 0;
            // 
            // Grp_Resultados
            // 
            this.Grp_Resultados.Controls.Add(this.label1);
            this.Grp_Resultados.Controls.Add(this.Lbl_T_Retorno);
            this.Grp_Resultados.Controls.Add(this.Lbl_T_EsperaVacio);
            this.Grp_Resultados.Controls.Add(this.Lbl_T_Espera);
            this.Grp_Resultados.Dock = System.Windows.Forms.DockStyle.Top;
            this.Grp_Resultados.Location = new System.Drawing.Point(0, 0);
            this.Grp_Resultados.Margin = new System.Windows.Forms.Padding(5);
            this.Grp_Resultados.Name = "Grp_Resultados";
            this.Grp_Resultados.Padding = new System.Windows.Forms.Padding(5);
            this.Grp_Resultados.Size = new System.Drawing.Size(342, 350);
            this.Grp_Resultados.TabIndex = 1;
            this.Grp_Resultados.TabStop = false;
            this.Grp_Resultados.Text = "Resultados";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Location = new System.Drawing.Point(160, 299);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 30);
            this.label1.TabIndex = 3;
            // 
            // Lbl_T_Retorno
            // 
            this.Lbl_T_Retorno.AutoSize = true;
            this.Lbl_T_Retorno.Location = new System.Drawing.Point(53, 300);
            this.Lbl_T_Retorno.Name = "Lbl_T_Retorno";
            this.Lbl_T_Retorno.Size = new System.Drawing.Size(101, 22);
            this.Lbl_T_Retorno.TabIndex = 2;
            this.Lbl_T_Retorno.Text = "T. Retorno:";
            // 
            // Lbl_T_EsperaVacio
            // 
            this.Lbl_T_EsperaVacio.BackColor = System.Drawing.Color.White;
            this.Lbl_T_EsperaVacio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Lbl_T_EsperaVacio.Location = new System.Drawing.Point(160, 255);
            this.Lbl_T_EsperaVacio.Name = "Lbl_T_EsperaVacio";
            this.Lbl_T_EsperaVacio.Size = new System.Drawing.Size(91, 30);
            this.Lbl_T_EsperaVacio.TabIndex = 1;
            // 
            // Lbl_T_Espera
            // 
            this.Lbl_T_Espera.AutoSize = true;
            this.Lbl_T_Espera.Location = new System.Drawing.Point(60, 256);
            this.Lbl_T_Espera.Name = "Lbl_T_Espera";
            this.Lbl_T_Espera.Size = new System.Drawing.Size(94, 22);
            this.Lbl_T_Espera.TabIndex = 0;
            this.Lbl_T_Espera.Text = "T. Espera:";
            // 
            // Btn_Volver
            // 
            this.Btn_Volver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Btn_Volver.Location = new System.Drawing.Point(0, 350);
            this.Btn_Volver.Name = "Btn_Volver";
            this.Btn_Volver.Size = new System.Drawing.Size(342, 101);
            this.Btn_Volver.TabIndex = 2;
            this.Btn_Volver.Text = "Volver";
            this.Btn_Volver.UseVisualStyleBackColor = true;
            this.Btn_Volver.Click += new System.EventHandler(this.Btn_Volver_Click);
            // 
            // Fmr_ResolucionPrioridades
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1058, 451);
            this.Controls.Add(this.Btn_Volver);
            this.Controls.Add(this.Grp_Resultados);
            this.Controls.Add(this.Dtg_Resolucion);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Fmr_ResolucionPrioridades";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Resolucion Prioridades";
            this.Load += new System.EventHandler(this.Fmr_ResolucionPrioridades_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Dtg_Resolucion)).EndInit();
            this.Grp_Resultados.ResumeLayout(false);
            this.Grp_Resultados.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView Dtg_Resolucion;
        private System.Windows.Forms.GroupBox Grp_Resultados;
        private System.Windows.Forms.Button Btn_Volver;
        private System.Windows.Forms.Label Lbl_T_EsperaVacio;
        private System.Windows.Forms.Label Lbl_T_Espera;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Lbl_T_Retorno;
    }
}