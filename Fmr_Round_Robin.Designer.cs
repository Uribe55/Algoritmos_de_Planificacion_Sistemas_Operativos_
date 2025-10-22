namespace Algoritmos_de_Planificacion_
{
    partial class Fmr_Round_Robin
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fmr_Round_Robin));
            this.Btn_Resolver = new System.Windows.Forms.Button();
            this.Grp_Procesos = new System.Windows.Forms.GroupBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.Btn_Back = new System.Windows.Forms.Button();
            this.Nud_T_Llegada = new System.Windows.Forms.NumericUpDown();
            this.Lbl_T_Llegada = new System.Windows.Forms.Label();
            this.Nud_T_CPU = new System.Windows.Forms.NumericUpDown();
            this.Btn_Anadir = new System.Windows.Forms.Button();
            this.Lbl_T_CPU = new System.Windows.Forms.Label();
            this.Dtg_Procesos = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.Nud_Quantum = new System.Windows.Forms.NumericUpDown();
            this.Lbl_Quantum = new System.Windows.Forms.Label();
            this.Nud_Ctx = new System.Windows.Forms.NumericUpDown();
            this.Lbl_Ctx = new System.Windows.Forms.Label();
            this.Chk_T_Llegada = new System.Windows.Forms.CheckBox();
            this.Chk_Ctx = new System.Windows.Forms.CheckBox();
            this.Grp_Procesos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_Llegada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_CPU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dtg_Procesos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_Quantum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_Ctx)).BeginInit();
            this.SuspendLayout();
            // 
            // Btn_Resolver
            // 
            this.Btn_Resolver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Btn_Resolver.Location = new System.Drawing.Point(0, 302);
            this.Btn_Resolver.Name = "Btn_Resolver";
            this.Btn_Resolver.Size = new System.Drawing.Size(273, 59);
            this.Btn_Resolver.TabIndex = 17;
            this.Btn_Resolver.Text = "Resolver";
            this.Btn_Resolver.UseVisualStyleBackColor = true;
            this.Btn_Resolver.Click += new System.EventHandler(this.Btn_Resolver_Click);
            // 
            // Grp_Procesos
            // 
            this.Grp_Procesos.Controls.Add(this.Chk_Ctx);
            this.Grp_Procesos.Controls.Add(this.Chk_T_Llegada);
            this.Grp_Procesos.Controls.Add(this.Nud_Ctx);
            this.Grp_Procesos.Controls.Add(this.Lbl_Ctx);
            this.Grp_Procesos.Controls.Add(this.Nud_Quantum);
            this.Grp_Procesos.Controls.Add(this.Lbl_Quantum);
            this.Grp_Procesos.Controls.Add(this.btnLimpiar);
            this.Grp_Procesos.Controls.Add(this.Btn_Back);
            this.Grp_Procesos.Controls.Add(this.Nud_T_Llegada);
            this.Grp_Procesos.Controls.Add(this.Lbl_T_Llegada);
            this.Grp_Procesos.Controls.Add(this.Nud_T_CPU);
            this.Grp_Procesos.Controls.Add(this.Btn_Anadir);
            this.Grp_Procesos.Controls.Add(this.Lbl_T_CPU);
            this.Grp_Procesos.Dock = System.Windows.Forms.DockStyle.Top;
            this.Grp_Procesos.Location = new System.Drawing.Point(0, 0);
            this.Grp_Procesos.Name = "Grp_Procesos";
            this.Grp_Procesos.Size = new System.Drawing.Size(273, 302);
            this.Grp_Procesos.TabIndex = 16;
            this.Grp_Procesos.TabStop = false;
            this.Grp_Procesos.Text = "Procesos";
            this.Grp_Procesos.Enter += new System.EventHandler(this.Grp_Procesos_Enter);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(22, 243);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(114, 53);
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // Btn_Back
            // 
            this.Btn_Back.ImageIndex = 0;
            this.Btn_Back.ImageList = this.imageList1;
            this.Btn_Back.Location = new System.Drawing.Point(39, 150);
            this.Btn_Back.Name = "Btn_Back";
            this.Btn_Back.Size = new System.Drawing.Size(39, 37);
            this.Btn_Back.TabIndex = 10;
            this.Btn_Back.UseVisualStyleBackColor = true;
            this.Btn_Back.Click += new System.EventHandler(this.Btn_Back_Click);
            // 
            // Nud_T_Llegada
            // 
            this.Nud_T_Llegada.Location = new System.Drawing.Point(142, 123);
            this.Nud_T_Llegada.Name = "Nud_T_Llegada";
            this.Nud_T_Llegada.Size = new System.Drawing.Size(84, 27);
            this.Nud_T_Llegada.TabIndex = 8;
            this.Nud_T_Llegada.Visible = false;
            // 
            // Lbl_T_Llegada
            // 
            this.Lbl_T_Llegada.AutoSize = true;
            this.Lbl_T_Llegada.Location = new System.Drawing.Point(35, 125);
            this.Lbl_T_Llegada.Name = "Lbl_T_Llegada";
            this.Lbl_T_Llegada.Size = new System.Drawing.Size(101, 22);
            this.Lbl_T_Llegada.TabIndex = 7;
            this.Lbl_T_Llegada.Text = "T. Llegada:";
            this.Lbl_T_Llegada.Visible = false;
            // 
            // Nud_T_CPU
            // 
            this.Nud_T_CPU.Location = new System.Drawing.Point(142, 25);
            this.Nud_T_CPU.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Nud_T_CPU.Name = "Nud_T_CPU";
            this.Nud_T_CPU.Size = new System.Drawing.Size(84, 27);
            this.Nud_T_CPU.TabIndex = 4;
            this.Nud_T_CPU.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Btn_Anadir
            // 
            this.Btn_Anadir.Location = new System.Drawing.Point(142, 243);
            this.Btn_Anadir.Name = "Btn_Anadir";
            this.Btn_Anadir.Size = new System.Drawing.Size(114, 53);
            this.Btn_Anadir.TabIndex = 2;
            this.Btn_Anadir.Text = "Añadir";
            this.Btn_Anadir.UseVisualStyleBackColor = true;
            this.Btn_Anadir.Click += new System.EventHandler(this.Btn_Anadir_Click);
            // 
            // Lbl_T_CPU
            // 
            this.Lbl_T_CPU.AutoSize = true;
            this.Lbl_T_CPU.Location = new System.Drawing.Point(61, 27);
            this.Lbl_T_CPU.Name = "Lbl_T_CPU";
            this.Lbl_T_CPU.Size = new System.Drawing.Size(75, 22);
            this.Lbl_T_CPU.TabIndex = 0;
            this.Lbl_T_CPU.Text = "T. CPU:";
            // 
            // Dtg_Procesos
            // 
            this.Dtg_Procesos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.Dtg_Procesos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.Dtg_Procesos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dtg_Procesos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column4});
            this.Dtg_Procesos.Dock = System.Windows.Forms.DockStyle.Right;
            this.Dtg_Procesos.Location = new System.Drawing.Point(273, 0);
            this.Dtg_Procesos.Name = "Dtg_Procesos";
            this.Dtg_Procesos.RowHeadersVisible = false;
            this.Dtg_Procesos.RowHeadersWidth = 51;
            this.Dtg_Procesos.Size = new System.Drawing.Size(404, 361);
            this.Dtg_Procesos.TabIndex = 15;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Proceso";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 101;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "T. CPU";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 95;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "T. LLegada";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Visible = false;
            this.Column4.Width = 149;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "icons8-back-32.png");
            this.imageList1.Images.SetKeyName(1, "icons8-back-64.png");
            this.imageList1.Images.SetKeyName(2, "icons8-back-96.png");
            // 
            // Nud_Quantum
            // 
            this.Nud_Quantum.Location = new System.Drawing.Point(142, 58);
            this.Nud_Quantum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Nud_Quantum.Name = "Nud_Quantum";
            this.Nud_Quantum.Size = new System.Drawing.Size(84, 27);
            this.Nud_Quantum.TabIndex = 13;
            this.Nud_Quantum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Lbl_Quantum
            // 
            this.Lbl_Quantum.AutoSize = true;
            this.Lbl_Quantum.Location = new System.Drawing.Point(48, 60);
            this.Lbl_Quantum.Name = "Lbl_Quantum";
            this.Lbl_Quantum.Size = new System.Drawing.Size(88, 22);
            this.Lbl_Quantum.TabIndex = 12;
            this.Lbl_Quantum.Text = "Quantum:";
            // 
            // Nud_Ctx
            // 
            this.Nud_Ctx.Location = new System.Drawing.Point(142, 193);
            this.Nud_Ctx.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Nud_Ctx.Name = "Nud_Ctx";
            this.Nud_Ctx.Size = new System.Drawing.Size(84, 27);
            this.Nud_Ctx.TabIndex = 16;
            this.Nud_Ctx.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Nud_Ctx.Visible = false;
            // 
            // Lbl_Ctx
            // 
            this.Lbl_Ctx.AutoSize = true;
            this.Lbl_Ctx.Location = new System.Drawing.Point(94, 195);
            this.Lbl_Ctx.Name = "Lbl_Ctx";
            this.Lbl_Ctx.Size = new System.Drawing.Size(42, 22);
            this.Lbl_Ctx.TabIndex = 15;
            this.Lbl_Ctx.Text = "Ctx:";
            this.Lbl_Ctx.Visible = false;
            // 
            // Chk_T_Llegada
            // 
            this.Chk_T_Llegada.AutoSize = true;
            this.Chk_T_Llegada.Location = new System.Drawing.Point(85, 91);
            this.Chk_T_Llegada.Name = "Chk_T_Llegada";
            this.Chk_T_Llegada.Size = new System.Drawing.Size(115, 26);
            this.Chk_T_Llegada.TabIndex = 17;
            this.Chk_T_Llegada.Text = "T_Llegada";
            this.Chk_T_Llegada.UseVisualStyleBackColor = true;
            this.Chk_T_Llegada.CheckedChanged += new System.EventHandler(this.Chk_T_Llegada_CheckedChanged);
            // 
            // Chk_Ctx
            // 
            this.Chk_Ctx.AutoSize = true;
            this.Chk_Ctx.Location = new System.Drawing.Point(144, 161);
            this.Chk_Ctx.Name = "Chk_Ctx";
            this.Chk_Ctx.Size = new System.Drawing.Size(56, 26);
            this.Chk_Ctx.TabIndex = 18;
            this.Chk_Ctx.Text = "Ctx";
            this.Chk_Ctx.UseVisualStyleBackColor = true;
            this.Chk_Ctx.CheckedChanged += new System.EventHandler(this.Chk_Ctx_CheckedChanged);
            // 
            // Fmr_Round_Robin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(677, 361);
            this.Controls.Add(this.Btn_Resolver);
            this.Controls.Add(this.Grp_Procesos);
            this.Controls.Add(this.Dtg_Procesos);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Fmr_Round_Robin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Round Robin";
            this.Grp_Procesos.ResumeLayout(false);
            this.Grp_Procesos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_Llegada)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_T_CPU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dtg_Procesos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_Quantum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Nud_Ctx)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Btn_Resolver;
        private System.Windows.Forms.GroupBox Grp_Procesos;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button Btn_Back;
        private System.Windows.Forms.NumericUpDown Nud_T_Llegada;
        private System.Windows.Forms.Label Lbl_T_Llegada;
        private System.Windows.Forms.NumericUpDown Nud_T_CPU;
        private System.Windows.Forms.Button Btn_Anadir;
        private System.Windows.Forms.Label Lbl_T_CPU;
        private System.Windows.Forms.DataGridView Dtg_Procesos;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.NumericUpDown Nud_Quantum;
        private System.Windows.Forms.Label Lbl_Quantum;
        private System.Windows.Forms.NumericUpDown Nud_Ctx;
        private System.Windows.Forms.Label Lbl_Ctx;
        private System.Windows.Forms.CheckBox Chk_T_Llegada;
        private System.Windows.Forms.CheckBox Chk_Ctx;
    }
}