namespace Algoritmos_de_Planificacion_
{
    partial class Fmr_Prioridades
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Lbl_T_CPU = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.Rad_T_Llegada = new System.Windows.Forms.RadioButton();
            this.Nud_T_CPU = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.Lbl_Prioridad = new System.Windows.Forms.Label();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.Lbl_T_Llegada = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_CPU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            this.SuspendLayout();
            // 
            // Lbl_T_CPU
            // 
            this.Lbl_T_CPU.AutoSize = true;
            this.Lbl_T_CPU.Location = new System.Drawing.Point(58, 33);
            this.Lbl_T_CPU.Name = "Lbl_T_CPU";
            this.Lbl_T_CPU.Size = new System.Drawing.Size(75, 22);
            this.Lbl_T_CPU.TabIndex = 0;
            this.Lbl_T_CPU.Text = "T. CPU:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(267, 232);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(87, 36);
            this.button1.TabIndex = 2;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Rad_T_Llegada
            // 
            this.Rad_T_Llegada.AutoSize = true;
            this.Rad_T_Llegada.Location = new System.Drawing.Point(83, 100);
            this.Rad_T_Llegada.Name = "Rad_T_Llegada";
            this.Rad_T_Llegada.Size = new System.Drawing.Size(114, 26);
            this.Rad_T_Llegada.TabIndex = 3;
            this.Rad_T_Llegada.TabStop = true;
            this.Rad_T_Llegada.Text = "T. Llegada";
            this.Rad_T_Llegada.UseVisualStyleBackColor = true;
            // 
            // Nud_T_CPU
            // 
            this.Nud_T_CPU.Location = new System.Drawing.Point(139, 31);
            this.Nud_T_CPU.Name = "Nud_T_CPU";
            this.Nud_T_CPU.Size = new System.Drawing.Size(84, 27);
            this.Nud_T_CPU.TabIndex = 4;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(139, 67);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(84, 27);
            this.numericUpDown1.TabIndex = 6;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Lbl_Prioridad
            // 
            this.Lbl_Prioridad.AutoSize = true;
            this.Lbl_Prioridad.Location = new System.Drawing.Point(46, 69);
            this.Lbl_Prioridad.Name = "Lbl_Prioridad";
            this.Lbl_Prioridad.Size = new System.Drawing.Size(87, 22);
            this.Lbl_Prioridad.TabIndex = 5;
            this.Lbl_Prioridad.Text = "Prioridad:";
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(139, 132);
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(84, 27);
            this.numericUpDown2.TabIndex = 8;
            this.numericUpDown2.Visible = false;
            // 
            // Lbl_T_Llegada
            // 
            this.Lbl_T_Llegada.AutoSize = true;
            this.Lbl_T_Llegada.Location = new System.Drawing.Point(32, 134);
            this.Lbl_T_Llegada.Name = "Lbl_T_Llegada";
            this.Lbl_T_Llegada.Size = new System.Drawing.Size(101, 22);
            this.Lbl_T_Llegada.TabIndex = 7;
            this.Lbl_T_Llegada.Text = "T. Llegada:";
            this.Lbl_T_Llegada.Visible = false;
            // 
            // Fmr_Prioridades
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(463, 344);
            this.Controls.Add(this.numericUpDown2);
            this.Controls.Add(this.Lbl_T_Llegada);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.Lbl_Prioridad);
            this.Controls.Add(this.Nud_T_CPU);
            this.Controls.Add(this.Rad_T_Llegada);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Lbl_T_CPU);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Fmr_Prioridades";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prioridades";
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_CPU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Lbl_T_CPU;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton Rad_T_Llegada;
        private System.Windows.Forms.NumericUpDown Nud_T_CPU;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label Lbl_Prioridad;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.Label Lbl_T_Llegada;
    }
}

