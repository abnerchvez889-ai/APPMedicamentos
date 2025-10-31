namespace APPMedicamentos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxNombreM = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxCantidadM = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBoxEleccion = new System.Windows.Forms.ComboBox();
            this.buttonInsertarM = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxAgregarCM = new System.Windows.Forms.TextBox();
            this.buttonAgregar = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxQuitarCM = new System.Windows.Forms.TextBox();
            this.buttonQuitar = new System.Windows.Forms.Button();
            this.panelMenuLateral = new System.Windows.Forms.Panel();
            this.btnDoctores = new System.Windows.Forms.Button();
            this.btnRevisarFechas = new System.Windows.Forms.Button();
            this.btnAdministrarMedicamentos = new System.Windows.Forms.Button();
            this.btnMenuToggle = new System.Windows.Forms.Button();
            this.timerMenu = new System.Windows.Forms.Timer(this.components);
            this.panelContenido.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panelMenuLateral.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContenido
            // 
            this.panelContenido.Controls.Add(this.panel3);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(67, 0);
            this.panelContenido.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(1266, 862);
            this.panelContenido.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Controls.Add(this.panel2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1266, 862);
            this.panel3.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeight = 29;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 185);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(1266, 677);
            this.dataGridView1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.textBoxNombreM);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.textBoxCantidadM);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.comboBoxEleccion);
            this.panel2.Controls.Add(this.buttonInsertarM);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.textBoxAgregarCM);
            this.panel2.Controls.Add(this.buttonAgregar);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.textBoxQuitarCM);
            this.panel2.Controls.Add(this.buttonQuitar);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1266, 185);
            this.panel2.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre:";
            // 
            // textBoxNombreM
            // 
            this.textBoxNombreM.Location = new System.Drawing.Point(13, 31);
            this.textBoxNombreM.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxNombreM.Name = "textBoxNombreM";
            this.textBoxNombreM.Size = new System.Drawing.Size(199, 22);
            this.textBoxNombreM.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(220, 12);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Cantidad:";
            // 
            // textBoxCantidadM
            // 
            this.textBoxCantidadM.Location = new System.Drawing.Point(220, 31);
            this.textBoxCantidadM.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxCantidadM.Name = "textBoxCantidadM";
            this.textBoxCantidadM.Size = new System.Drawing.Size(105, 22);
            this.textBoxCantidadM.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(333, 12);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Medida:";
            // 
            // comboBoxEleccion
            // 
            this.comboBoxEleccion.FormattingEnabled = true;
            this.comboBoxEleccion.Items.AddRange(new object[] {
            "UND",
            "MG",
            "G",
            "ML",
            "LT"});
            this.comboBoxEleccion.Location = new System.Drawing.Point(333, 31);
            this.comboBoxEleccion.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxEleccion.Name = "comboBoxEleccion";
            this.comboBoxEleccion.Size = new System.Drawing.Size(79, 24);
            this.comboBoxEleccion.TabIndex = 5;
            // 
            // buttonInsertarM
            // 
            this.buttonInsertarM.Location = new System.Drawing.Point(13, 74);
            this.buttonInsertarM.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonInsertarM.Name = "buttonInsertarM";
            this.buttonInsertarM.Size = new System.Drawing.Size(133, 28);
            this.buttonInsertarM.TabIndex = 6;
            this.buttonInsertarM.Text = "Insertar Nuevo";
            this.buttonInsertarM.UseVisualStyleBackColor = true;
            this.buttonInsertarM.Click += new System.EventHandler(this.buttonInsertarM_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(533, 12);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Cantidad a Agregar:";
            // 
            // textBoxAgregarCM
            // 
            this.textBoxAgregarCM.Location = new System.Drawing.Point(533, 31);
            this.textBoxAgregarCM.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxAgregarCM.Name = "textBoxAgregarCM";
            this.textBoxAgregarCM.Size = new System.Drawing.Size(132, 22);
            this.textBoxAgregarCM.TabIndex = 8;
            // 
            // buttonAgregar
            // 
            this.buttonAgregar.Location = new System.Drawing.Point(680, 31);
            this.buttonAgregar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonAgregar.Name = "buttonAgregar";
            this.buttonAgregar.Size = new System.Drawing.Size(160, 28);
            this.buttonAgregar.TabIndex = 9;
            this.buttonAgregar.Text = "Agregar Cantidad";
            this.buttonAgregar.UseVisualStyleBackColor = true;
            this.buttonAgregar.Click += new System.EventHandler(this.buttonAgregar_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(533, 80);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Cantidad a Quitar:";
            // 
            // textBoxQuitarCM
            // 
            this.textBoxQuitarCM.Location = new System.Drawing.Point(533, 98);
            this.textBoxQuitarCM.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxQuitarCM.Name = "textBoxQuitarCM";
            this.textBoxQuitarCM.Size = new System.Drawing.Size(132, 22);
            this.textBoxQuitarCM.TabIndex = 11;
            // 
            // buttonQuitar
            // 
            this.buttonQuitar.Location = new System.Drawing.Point(680, 98);
            this.buttonQuitar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonQuitar.Name = "buttonQuitar";
            this.buttonQuitar.Size = new System.Drawing.Size(160, 28);
            this.buttonQuitar.TabIndex = 12;
            this.buttonQuitar.Text = "Quitar Cantidad";
            this.buttonQuitar.UseVisualStyleBackColor = true;
            this.buttonQuitar.Click += new System.EventHandler(this.buttonQuitar_Click_1);
            // 
            // panelMenuLateral
            // 
            this.panelMenuLateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.panelMenuLateral.Controls.Add(this.btnDoctores);
            this.panelMenuLateral.Controls.Add(this.btnRevisarFechas);
            this.panelMenuLateral.Controls.Add(this.btnAdministrarMedicamentos);
            this.panelMenuLateral.Controls.Add(this.btnMenuToggle);
            this.panelMenuLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenuLateral.Location = new System.Drawing.Point(0, 0);
            this.panelMenuLateral.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelMenuLateral.Name = "panelMenuLateral";
            this.panelMenuLateral.Size = new System.Drawing.Size(67, 862);
            this.panelMenuLateral.TabIndex = 0;
            // 
            // btnDoctores
            // 
            this.btnDoctores.FlatAppearance.BorderSize = 0;
            this.btnDoctores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoctores.Location = new System.Drawing.Point(13, 233);
            this.btnDoctores.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDoctores.Name = "btnDoctores";
            this.btnDoctores.Size = new System.Drawing.Size(280, 56);
            this.btnDoctores.TabIndex = 0;
            this.btnDoctores.Text = "         👨‍⚕️ Doctores";
            this.btnDoctores.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoctores.UseVisualStyleBackColor = true;
            this.btnDoctores.Click += new System.EventHandler(this.BtnDoctores_Click);
            // 
            // btnRevisarFechas
            // 
            this.btnRevisarFechas.FlatAppearance.BorderSize = 0;
            this.btnRevisarFechas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevisarFechas.Location = new System.Drawing.Point(13, 163);
            this.btnRevisarFechas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRevisarFechas.Name = "btnRevisarFechas";
            this.btnRevisarFechas.Size = new System.Drawing.Size(280, 52);
            this.btnRevisarFechas.TabIndex = 1;
            this.btnRevisarFechas.Text = "         📅 Revisar Fechas";
            this.btnRevisarFechas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRevisarFechas.UseVisualStyleBackColor = true;
            this.btnRevisarFechas.Click += new System.EventHandler(this.BtnRevisarFechas_Click);
            // 
            // btnAdministrarMedicamentos
            // 
            this.btnAdministrarMedicamentos.FlatAppearance.BorderSize = 0;
            this.btnAdministrarMedicamentos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdministrarMedicamentos.Location = new System.Drawing.Point(13, 80);
            this.btnAdministrarMedicamentos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAdministrarMedicamentos.Name = "btnAdministrarMedicamentos";
            this.btnAdministrarMedicamentos.Size = new System.Drawing.Size(280, 61);
            this.btnAdministrarMedicamentos.TabIndex = 2;
            this.btnAdministrarMedicamentos.Text = "         📋 Administrar";
            this.btnAdministrarMedicamentos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdministrarMedicamentos.UseVisualStyleBackColor = true;
            this.btnAdministrarMedicamentos.Click += new System.EventHandler(this.BtnAdministrarMedicamentos_Click);
            // 
            // btnMenuToggle
            // 
            this.btnMenuToggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(110)))));
            this.btnMenuToggle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuToggle.FlatAppearance.BorderSize = 0;
            this.btnMenuToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuToggle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuToggle.ForeColor = System.Drawing.Color.White;
            this.btnMenuToggle.Location = new System.Drawing.Point(0, 0);
            this.btnMenuToggle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMenuToggle.Name = "btnMenuToggle";
            this.btnMenuToggle.Size = new System.Drawing.Size(67, 62);
            this.btnMenuToggle.TabIndex = 0;
            this.btnMenuToggle.Text = "☰";
            this.btnMenuToggle.UseVisualStyleBackColor = false;
            this.btnMenuToggle.Click += new System.EventHandler(this.BtnMenuToggle_Click);
            // 
            // timerMenu
            // 
            this.timerMenu.Interval = 10;
            this.timerMenu.Tick += new System.EventHandler(this.TimerMenu_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 862);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelMenuLateral);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "APPMedicamentos";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelContenido.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelMenuLateral.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel2;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxNombreM;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxCantidadM;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBoxEleccion;
        private System.Windows.Forms.Button buttonInsertarM;

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxAgregarCM;
        private System.Windows.Forms.Button buttonAgregar;

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxQuitarCM;
        private System.Windows.Forms.Button buttonQuitar;

        private System.Windows.Forms.Panel panelMenuLateral;
        private System.Windows.Forms.Button btnDoctores;
        private System.Windows.Forms.Button btnRevisarFechas;
        private System.Windows.Forms.Button btnAdministrarMedicamentos;
        private System.Windows.Forms.Button btnMenuToggle;

        private System.Windows.Forms.Timer timerMenu;
    }
}