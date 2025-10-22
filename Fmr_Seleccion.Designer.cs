namespace Algoritmos_de_Planificacion_
{
    partial class Fmr_Seleccion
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
            this.Cbo_Seleccion = new System.Windows.Forms.ComboBox();
            this.Lbl_Mensaje = new System.Windows.Forms.Label();
            this.Btn_Salir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Cbo_Seleccion
            // 
            this.Cbo_Seleccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbo_Seleccion.FormattingEnabled = true;
            this.Cbo_Seleccion.Items.AddRange(new object[] {
            "Prioridades",
            "FCFS",
            "SJF",
            "SRT"});
            this.Cbo_Seleccion.Location = new System.Drawing.Point(157, 111);
            this.Cbo_Seleccion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.Cbo_Seleccion.Name = "Cbo_Seleccion";
            this.Cbo_Seleccion.Size = new System.Drawing.Size(204, 28);
            this.Cbo_Seleccion.TabIndex = 0;
            this.Cbo_Seleccion.SelectedIndexChanged += new System.EventHandler(this.Cbo_Seleccion_SelectedIndexChanged);
            // 
            // Lbl_Mensaje
            // 
            this.Lbl_Mensaje.AutoSize = true;
            this.Lbl_Mensaje.Location = new System.Drawing.Point(129, 76);
            this.Lbl_Mensaje.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.Lbl_Mensaje.Name = "Lbl_Mensaje";
            this.Lbl_Mensaje.Size = new System.Drawing.Size(271, 22);
            this.Lbl_Mensaje.TabIndex = 1;
            this.Lbl_Mensaje.Text = "Por Favor Seleccione un Metodo";
            // 
            // Btn_Salir
            // 
            this.Btn_Salir.Location = new System.Drawing.Point(452, 193);
            this.Btn_Salir.Name = "Btn_Salir";
            this.Btn_Salir.Size = new System.Drawing.Size(75, 31);
            this.Btn_Salir.TabIndex = 2;
            this.Btn_Salir.Text = "Salir";
            this.Btn_Salir.UseVisualStyleBackColor = true;
            this.Btn_Salir.Click += new System.EventHandler(this.Btn_Salir_Click);
            // 
            // Fmr_Seleccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(539, 236);
            this.Controls.Add(this.Btn_Salir);
            this.Controls.Add(this.Lbl_Mensaje);
            this.Controls.Add(this.Cbo_Seleccion);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.Name = "Fmr_Seleccion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seleccion";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox Cbo_Seleccion;
        private System.Windows.Forms.Label Lbl_Mensaje;
        private System.Windows.Forms.Button Btn_Salir;
    }
}