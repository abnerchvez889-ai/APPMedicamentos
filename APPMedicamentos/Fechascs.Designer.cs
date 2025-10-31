namespace APPMedicamentos
{
    partial class Fechascs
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
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.comboBoxTipoRegistro = new System.Windows.Forms.ComboBox();
            this.btnBuscarHistorial = new System.Windows.Forms.Button();
            this.dataGridViewHistorial = new System.Windows.Forms.DataGridView();
            this.panelTop = new System.Windows.Forms.Panel();
            this.labelDesde = new System.Windows.Forms.Label();
            this.labelHasta = new System.Windows.Forms.Label();
            this.labelTipo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHistorial)).BeginInit();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtpDesde
            // 
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(80, 18);
            this.dtpDesde.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(132, 22);
            this.dtpDesde.TabIndex = 0;
            // 
            // dtpHasta
            // 
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(307, 18);
            this.dtpHasta.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(132, 22);
            this.dtpHasta.TabIndex = 1;
            // 
            // comboBoxTipoRegistro
            // 
            this.comboBoxTipoRegistro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTipoRegistro.FormattingEnabled = true;
            this.comboBoxTipoRegistro.Location = new System.Drawing.Point(520, 18);
            this.comboBoxTipoRegistro.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxTipoRegistro.Name = "comboBoxTipoRegistro";
            this.comboBoxTipoRegistro.Size = new System.Drawing.Size(160, 24);
            this.comboBoxTipoRegistro.TabIndex = 2;
            // 
            // btnBuscarHistorial
            // 
            this.btnBuscarHistorial.Location = new System.Drawing.Point(707, 16);
            this.btnBuscarHistorial.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBuscarHistorial.Name = "btnBuscarHistorial";
            this.btnBuscarHistorial.Size = new System.Drawing.Size(100, 28);
            this.btnBuscarHistorial.TabIndex = 3;
            this.btnBuscarHistorial.Text = "Buscar";
            this.btnBuscarHistorial.UseVisualStyleBackColor = true;
            // 
            // dataGridViewHistorial
            // 
            this.dataGridViewHistorial.ColumnHeadersHeight = 29;
            this.dataGridViewHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewHistorial.Location = new System.Drawing.Point(0, 62);
            this.dataGridViewHistorial.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridViewHistorial.Name = "dataGridViewHistorial";
            this.dataGridViewHistorial.RowHeadersWidth = 51;
            this.dataGridViewHistorial.Size = new System.Drawing.Size(1067, 676);
            this.dataGridViewHistorial.TabIndex = 1;
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.labelDesde);
            this.panelTop.Controls.Add(this.dtpDesde);
            this.panelTop.Controls.Add(this.labelHasta);
            this.panelTop.Controls.Add(this.dtpHasta);
            this.panelTop.Controls.Add(this.labelTipo);
            this.panelTop.Controls.Add(this.comboBoxTipoRegistro);
            this.panelTop.Controls.Add(this.btnBuscarHistorial);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1067, 62);
            this.panelTop.TabIndex = 0;
            // 
            // labelDesde
            // 
            this.labelDesde.Location = new System.Drawing.Point(13, 18);
            this.labelDesde.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDesde.Name = "labelDesde";
            this.labelDesde.Size = new System.Drawing.Size(59, 28);
            this.labelDesde.TabIndex = 0;
            this.labelDesde.Text = "Desde:";
            // 
            // labelHasta
            // 
            this.labelHasta.Location = new System.Drawing.Point(240, 18);
            this.labelHasta.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelHasta.Name = "labelHasta";
            this.labelHasta.Size = new System.Drawing.Size(59, 28);
            this.labelHasta.TabIndex = 1;
            this.labelHasta.Text = "Hasta:";
            // 
            // labelTipo
            // 
            this.labelTipo.Location = new System.Drawing.Point(467, 18);
            this.labelTipo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTipo.Name = "labelTipo";
            this.labelTipo.Size = new System.Drawing.Size(45, 28);
            this.labelTipo.TabIndex = 2;
            this.labelTipo.Text = "Tipo:";
            // 
            // Fechascs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 738);
            this.Controls.Add(this.dataGridViewHistorial);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Fechascs";
            this.Text = "Historial de Movimientos";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHistorial)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.ComboBox comboBoxTipoRegistro;
        private System.Windows.Forms.Button btnBuscarHistorial;
        private System.Windows.Forms.DataGridView dataGridViewHistorial;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelDesde;
        private System.Windows.Forms.Label labelHasta;
        private System.Windows.Forms.Label labelTipo;
    }
}