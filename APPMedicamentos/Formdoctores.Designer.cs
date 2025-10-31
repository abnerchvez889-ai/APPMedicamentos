namespace APPMedicamentos
{
    partial class Formdoctores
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

        private void InitializeComponent()
        {
            this.dataGridViewDoctores = new System.Windows.Forms.DataGridView();
            this.panelControles = new System.Windows.Forms.Panel();
            this.textBoxNombreDoc = new System.Windows.Forms.TextBox();
            this.textBoxApellidoDoc = new System.Windows.Forms.TextBox();
            this.buttonInsertarDoc = new System.Windows.Forms.Button();
            this.btnActualizarDoc = new System.Windows.Forms.Button();
            this.btnEliminarDoc = new System.Windows.Forms.Button();
            this.labelNombre = new System.Windows.Forms.Label();
            this.labelApellido = new System.Windows.Forms.Label();
            this.textBoxEspecialidadDoc = new System.Windows.Forms.TextBox();
            this.labelEspecialidad = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDoctores)).BeginInit();
            this.panelControles.SuspendLayout();
            this.SuspendLayout();

            this.textBoxEspecialidadDoc.Hide();
            this.labelEspecialidad.Hide();

            this.panelControles.Controls.Add(this.labelApellido);
            this.panelControles.Controls.Add(this.labelNombre);
            this.panelControles.Controls.Add(this.btnEliminarDoc);
            this.panelControles.Controls.Add(this.btnActualizarDoc);
            this.panelControles.Controls.Add(this.buttonInsertarDoc);
            this.panelControles.Controls.Add(this.textBoxApellidoDoc);
            this.panelControles.Controls.Add(this.textBoxNombreDoc);
            this.panelControles.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControles.Location = new System.Drawing.Point(0, 0);
            this.panelControles.Name = "panelControles";
            this.panelControles.Size = new System.Drawing.Size(800, 100);
            this.panelControles.TabIndex = 0;

            this.dataGridViewDoctores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewDoctores.Location = new System.Drawing.Point(0, 100);
            this.dataGridViewDoctores.Name = "dataGridViewDoctores";
            this.dataGridViewDoctores.Size = new System.Drawing.Size(800, 500);
            this.dataGridViewDoctores.TabIndex = 1;

            this.labelNombre.Location = new System.Drawing.Point(10, 5);
            this.labelNombre.Text = "Nombre:";
            this.labelNombre.Size = new System.Drawing.Size(150, 13);

            this.textBoxNombreDoc.Location = new System.Drawing.Point(10, 20);
            this.textBoxNombreDoc.Name = "textBoxNombreDoc";
            this.textBoxNombreDoc.Size = new System.Drawing.Size(150, 20);

            this.labelApellido.Location = new System.Drawing.Point(170, 5);
            this.labelApellido.Text = "Apellido:";
            this.labelApellido.Size = new System.Drawing.Size(150, 13);

            this.textBoxApellidoDoc.Location = new System.Drawing.Point(170, 20);
            this.textBoxApellidoDoc.Name = "textBoxApellidoDoc";
            this.textBoxApellidoDoc.Size = new System.Drawing.Size(150, 20);

            this.buttonInsertarDoc.Location = new System.Drawing.Point(10, 50);
            this.buttonInsertarDoc.Name = "buttonInsertarDoc";
            this.buttonInsertarDoc.Text = "Insertar";
            this.buttonInsertarDoc.Size = new System.Drawing.Size(80, 25);

            this.btnActualizarDoc.Location = new System.Drawing.Point(100, 50);
            this.btnActualizarDoc.Name = "btnActualizarDoc";
            this.btnActualizarDoc.Text = "Actualizar";
            this.btnActualizarDoc.Size = new System.Drawing.Size(80, 25);

            this.btnEliminarDoc.Location = new System.Drawing.Point(190, 50);
            this.btnEliminarDoc.Name = "btnEliminarDoc";
            this.btnEliminarDoc.Text = "Eliminar";
            this.btnEliminarDoc.Size = new System.Drawing.Size(80, 25);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.dataGridViewDoctores);
            this.Controls.Add(this.panelControles);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Formdoctores";
            this.Text = "Doctores";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDoctores)).EndInit();
            this.panelControles.ResumeLayout(false);
            this.panelControles.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataGridView dataGridViewDoctores;
        private System.Windows.Forms.Panel panelControles;
        private System.Windows.Forms.TextBox textBoxNombreDoc;
        private System.Windows.Forms.TextBox textBoxApellidoDoc;
        private System.Windows.Forms.Button buttonInsertarDoc;
        private System.Windows.Forms.Button btnActualizarDoc;
        private System.Windows.Forms.Button btnEliminarDoc;
        private System.Windows.Forms.Label labelNombre;
        private System.Windows.Forms.Label labelApellido;

        private System.Windows.Forms.TextBox textBoxEspecialidadDoc;
        private System.Windows.Forms.Label labelEspecialidad;
    }
}