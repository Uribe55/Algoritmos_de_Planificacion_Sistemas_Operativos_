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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fmr_Prioridades));
            this.Lbl_T_CPU = new System.Windows.Forms.Label();
            this.Btn_Anadir = new System.Windows.Forms.Button();
            this.Rad_T_Llegada = new System.Windows.Forms.RadioButton();
            this.Nud_T_CPU = new System.Windows.Forms.NumericUpDown();
            this.Nud_Prioridad = new System.Windows.Forms.NumericUpDown();
            this.Lbl_Prioridad = new System.Windows.Forms.Label();
            this.Nud_T_Llegada = new System.Windows.Forms.NumericUpDown();
            this.Lbl_T_Llegada = new System.Windows.Forms.Label();
            this.Dtg_Procesos = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Grp_Procesos = new System.Windows.Forms.GroupBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.Btn_Resolver = new System.Windows.Forms.Button();
            this.Btn_Back = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_CPU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_Prioridad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_Llegada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dtg_Procesos)).BeginInit();
            this.Grp_Procesos.SuspendLayout();
            this.SuspendLayout();
            // 
            // Lbl_T_CPU
            // 
            this.Lbl_T_CPU.AutoSize = true;
            this.Lbl_T_CPU.Location = new System.Drawing.Point(41, 27);
            this.Lbl_T_CPU.Name = "Lbl_T_CPU";
            this.Lbl_T_CPU.Size = new System.Drawing.Size(89, 26);
            this.Lbl_T_CPU.TabIndex = 0;
            this.Lbl_T_CPU.Text = "T. CPU:";
            // 
            // Btn_Anadir
            // 
            this.Btn_Anadir.Location = new System.Drawing.Point(122, 175);
            this.Btn_Anadir.Name = "Btn_Anadir";
            this.Btn_Anadir.Size = new System.Drawing.Size(114, 53);
            this.Btn_Anadir.TabIndex = 2;
            this.Btn_Anadir.Text = "Añadir";
            this.Btn_Anadir.UseVisualStyleBackColor = true;
            this.Btn_Anadir.Click += new System.EventHandler(this.Btn_Anadir_Click);
            // 
            // Rad_T_Llegada
            // 
            this.Rad_T_Llegada.AutoSize = true;
            this.Rad_T_Llegada.Location = new System.Drawing.Point(66, 94);
            this.Rad_T_Llegada.Name = "Rad_T_Llegada";
            this.Rad_T_Llegada.Size = new System.Drawing.Size(134, 30);
            this.Rad_T_Llegada.TabIndex = 3;
            this.Rad_T_Llegada.TabStop = true;
            this.Rad_T_Llegada.Text = "T. Llegada";
            this.Rad_T_Llegada.UseVisualStyleBackColor = true;
            this.Rad_T_Llegada.CheckedChanged += new System.EventHandler(this.Rad_T_Llegada_CheckedChanged);
            // 
            // Nud_T_CPU
            // 
            this.Nud_T_CPU.Location = new System.Drawing.Point(122, 25);
            this.Nud_T_CPU.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Nud_T_CPU.Name = "Nud_T_CPU";
            this.Nud_T_CPU.Size = new System.Drawing.Size(84, 32);
            this.Nud_T_CPU.TabIndex = 4;
            this.Nud_T_CPU.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Nud_Prioridad
            // 
            this.Nud_Prioridad.Location = new System.Drawing.Point(122, 61);
            this.Nud_Prioridad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Nud_Prioridad.Name = "Nud_Prioridad";
            this.Nud_Prioridad.Size = new System.Drawing.Size(84, 32);
            this.Nud_Prioridad.TabIndex = 6;
            this.Nud_Prioridad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Lbl_Prioridad
            // 
            this.Lbl_Prioridad.AutoSize = true;
            this.Lbl_Prioridad.Location = new System.Drawing.Point(29, 63);
            this.Lbl_Prioridad.Name = "Lbl_Prioridad";
            this.Lbl_Prioridad.Size = new System.Drawing.Size(105, 26);
            this.Lbl_Prioridad.TabIndex = 5;
            this.Lbl_Prioridad.Text = "Prioridad:";
            // 
            // Nud_T_Llegada
            // 
            this.Nud_T_Llegada.Location = new System.Drawing.Point(122, 126);
            this.Nud_T_Llegada.Name = "Nud_T_Llegada";
            this.Nud_T_Llegada.Size = new System.Drawing.Size(84, 32);
            this.Nud_T_Llegada.TabIndex = 8;
            this.Nud_T_Llegada.Visible = false;
            // 
            // Lbl_T_Llegada
            // 
            this.Lbl_T_Llegada.AutoSize = true;
            this.Lbl_T_Llegada.Location = new System.Drawing.Point(15, 128);
            this.Lbl_T_Llegada.Name = "Lbl_T_Llegada";
            this.Lbl_T_Llegada.Size = new System.Drawing.Size(119, 26);
            this.Lbl_T_Llegada.TabIndex = 7;
            this.Lbl_T_Llegada.Text = "T. Llegada:";
            this.Lbl_T_Llegada.Visible = false;
            // 
            // Dtg_Procesos
            // 
            this.Dtg_Procesos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.Dtg_Procesos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.Dtg_Procesos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dtg_Procesos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.Dtg_Procesos.Dock = System.Windows.Forms.DockStyle.Right;
            this.Dtg_Procesos.Location = new System.Drawing.Point(243, 0);
            this.Dtg_Procesos.Name = "Dtg_Procesos";
            this.Dtg_Procesos.RowHeadersVisible = false;
            this.Dtg_Procesos.RowHeadersWidth = 51;
            this.Dtg_Procesos.Size = new System.Drawing.Size(434, 303);
            this.Dtg_Procesos.TabIndex = 9;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Proceso";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 121;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "T. CPU";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 112;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Prioridad";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 128;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "T. LLegada";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Visible = false;
            this.Column4.Width = 127;
            // 
            // Grp_Procesos
            // 
            this.Grp_Procesos.Controls.Add(this.Btn_Back);
            this.Grp_Procesos.Controls.Add(this.btnLimpiar);
            this.Grp_Procesos.Controls.Add(this.Nud_T_Llegada);
            this.Grp_Procesos.Controls.Add(this.Lbl_T_Llegada);
            this.Grp_Procesos.Controls.Add(this.Nud_Prioridad);
            this.Grp_Procesos.Controls.Add(this.Lbl_Prioridad);
            this.Grp_Procesos.Controls.Add(this.Nud_T_CPU);
            this.Grp_Procesos.Controls.Add(this.Rad_T_Llegada);
            this.Grp_Procesos.Controls.Add(this.Btn_Anadir);
            this.Grp_Procesos.Controls.Add(this.Lbl_T_CPU);
            this.Grp_Procesos.Dock = System.Windows.Forms.DockStyle.Top;
            this.Grp_Procesos.Location = new System.Drawing.Point(0, 0);
            this.Grp_Procesos.Name = "Grp_Procesos";
            this.Grp_Procesos.Size = new System.Drawing.Size(243, 234);
            this.Grp_Procesos.TabIndex = 10;
            this.Grp_Procesos.TabStop = false;
            this.Grp_Procesos.Text = "Procesos";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(6, 175);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(114, 53);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click_1);
            // 
            // Btn_Resolver
            // 
            this.Btn_Resolver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Btn_Resolver.Location = new System.Drawing.Point(0, 234);
            this.Btn_Resolver.Name = "Btn_Resolver";
            this.Btn_Resolver.Size = new System.Drawing.Size(243, 69);
            this.Btn_Resolver.TabIndex = 11;
            this.Btn_Resolver.Text = "Resolver";
            this.Btn_Resolver.UseVisualStyleBackColor = true;
            this.Btn_Resolver.Click += new System.EventHandler(this.Btn_Resolver_Click);
            // 
            // Btn_Back
            // 
            this.Btn_Back.ImageIndex = 0;
            this.Btn_Back.ImageList = this.imageList1;
            this.Btn_Back.Location = new System.Drawing.Point(21, 91);
            this.Btn_Back.Name = "Btn_Back";
            this.Btn_Back.Size = new System.Drawing.Size(39, 37);
            this.Btn_Back.TabIndex = 11;
            this.Btn_Back.UseVisualStyleBackColor = true;
            this.Btn_Back.Click += new System.EventHandler(this.Btn_Back_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "icons8-back-32.png");
            this.imageList1.Images.SetKeyName(1, "icons8-back-64.png");
            this.imageList1.Images.SetKeyName(2, "icons8-back-96.png");
            // 
            // Fmr_Prioridades
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(677, 303);
            this.Controls.Add(this.Btn_Resolver);
            this.Controls.Add(this.Grp_Procesos);
            this.Controls.Add(this.Dtg_Procesos);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Fmr_Prioridades";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prioridades";
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_CPU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_Prioridad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_Llegada)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dtg_Procesos)).EndInit();
            this.Grp_Procesos.ResumeLayout(false);
            this.Grp_Procesos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label Lbl_T_CPU;
        private System.Windows.Forms.Button Btn_Anadir;
        private System.Windows.Forms.RadioButton Rad_T_Llegada;
        private System.Windows.Forms.NumericUpDown Nud_T_CPU;
        private System.Windows.Forms.NumericUpDown Nud_Prioridad;
        private System.Windows.Forms.Label Lbl_Prioridad;
        private System.Windows.Forms.NumericUpDown Nud_T_Llegada;
        private System.Windows.Forms.Label Lbl_T_Llegada;
        private System.Windows.Forms.DataGridView Dtg_Procesos;
        private System.Windows.Forms.GroupBox Grp_Procesos;
        private System.Windows.Forms.Button Btn_Resolver;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button Btn_Back;
        private System.Windows.Forms.ImageList imageList1;
    }
}

