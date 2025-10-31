using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace APPMedicamentos
{
    public partial class Form1 : Form
    {
        static string conexionDB = "Server=localhost;Database=farmacia;Uid=root;Pwd=;Convert Zero Datetime=True;Allow Zero Datetime=True;";

        private int idMedicamentoSeleccionado = -1;
        private string nombreMedicamentoSeleccionado = "";
        private Form formularioActivo = null;

        private readonly int anchoMenuExpandido = 220;
        private readonly int anchoMenuContraido = 50;

        public Form1()
        {
            InitializeComponent();

            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;

            ConfigurarEstilosMenu();

            panelMenuLateral.Width = anchoMenuContraido;
            btnMenuToggle.Text = "☰";

            this.Load += (sender, e) => BtnAdministrarMedicamentos_Click(sender, e);
        }

        private void ConfigurarEstilosMenu()
        {
            btnMenuToggle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            btnMenuToggle.ForeColor = Color.White;
            btnMenuToggle.Cursor = Cursors.Hand;
            btnMenuToggle.BackColor = Color.FromArgb(0, 120, 110);

            Button[] botones = { btnAdministrarMedicamentos, btnRevisarFechas, btnDoctores };
            foreach (var btn in botones)
            {
                btn.BackColor = Color.FromArgb(0, 150, 136);
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                btn.Cursor = Cursors.Hand;

                btn.MouseEnter += (s, e) => { ((Button)s).BackColor = Color.FromArgb(0, 120, 110); };
                btn.MouseLeave += (s, e) => { ((Button)s).BackColor = Color.FromArgb(0, 150, 136); };
            }
        }

        public DataTable Informacion_grid()
        {
            DataTable tabla = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(conexionDB))
            {
                try
                {
                    conn.Open();
                    string consulta = @"
                    SELECT 
                        m.ID_Medicamento, 
                        m.Nombre_Medicamento, 
                        m.Medida_Medicamento,
                        COALESCE((SELECT SUM(mi.Cantidad_Ingresada) FROM medicamento_ingresado mi WHERE mi.ID_Medicamento = m.ID_Medicamento), 0) AS Total_Ingresado,
                        COALESCE((SELECT SUM(me.Cantidad_Egresada) FROM medicamento_egresado me WHERE me.ID_Medicamento = m.ID_Medicamento), 0) AS Total_Egresado,
                        m.Cantidad_Existente
                    FROM 
                        medicamento m
                    ORDER BY 
                        m.Nombre_Medicamento";

                    MySqlCommand comando = new MySqlCommand(consulta, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
                    adapter.Fill(tabla);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al cargar datos del grid: " + ex.Message, "Error de DB",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return tabla;
        }

        public void InsertarMedicamento(DataGridView dataGridView)
        {
            if (string.IsNullOrWhiteSpace(textBoxNombreM.Text) || !int.TryParse(textBoxCantidadM.Text, out int cantidadInicial) || cantidadInicial < 0 || comboBoxEleccion.SelectedIndex < 0)
            {
                MessageBox.Show("Rellene todos los campos correctamente.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexionDB))
                {
                    conn.Open();
                    string consultaInsertar = "INSERT INTO medicamento (Nombre_Medicamento, Medida_Medicamento, Cantidad_Existente, Fecha_Insercion) VALUES (@nombre, @medida, @cantidad, @fecha)";
                    MySqlCommand comandoInsertar = new MySqlCommand(consultaInsertar, conn);
                    comandoInsertar.Parameters.AddWithValue("@nombre", textBoxNombreM.Text);
                    comandoInsertar.Parameters.AddWithValue("@medida", comboBoxEleccion.Text);
                    comandoInsertar.Parameters.AddWithValue("@cantidad", cantidadInicial);
                    comandoInsertar.Parameters.AddWithValue("@fecha", DateTime.Now.Date);
                    comandoInsertar.ExecuteNonQuery();
                    MessageBox.Show("Medicamento insertado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxNombreM.Clear(); textBoxCantidadM.Clear(); comboBoxEleccion.SelectedIndex = -1;
                    dataGridView1.DataSource = Informacion_grid();
                }
            }
            catch (MySqlException ex) { MessageBox.Show("Error al insertar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void IngresarMedicamento()
        {
            if (idMedicamentoSeleccionado == -1 || !int.TryParse(textBoxAgregarCM.Text, out int cantidadIngreso) || cantidadIngreso <= 0)
            {
                MessageBox.Show("Seleccione medicamento e ingrese cantidad positiva.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            using (MySqlConnection conn = new MySqlConnection(conexionDB))
            {
                MySqlTransaction transaccion = null;
                try
                {
                    conn.Open(); transaccion = conn.BeginTransaction();
                    string consultaIngreso = "INSERT INTO medicamento_ingresado (Cantidad_Ingresada, Fecha_Aumento, ID_Medicamento) VALUES (@cantidad, @fecha, @idMedicamento)";
                    MySqlCommand comandoIngreso = new MySqlCommand(consultaIngreso, conn, transaccion);
                    comandoIngreso.Parameters.AddWithValue("@cantidad", cantidadIngreso);
                    comandoIngreso.Parameters.AddWithValue("@fecha", DateTime.Now);
                    comandoIngreso.Parameters.AddWithValue("@idMedicamento", idMedicamentoSeleccionado);
                    comandoIngreso.ExecuteNonQuery();

                    string consultaActualizar = "UPDATE medicamento SET Cantidad_Existente = Cantidad_Existente + @cantidad WHERE ID_Medicamento = @idMedicamento";
                    MySqlCommand comandoActualizar = new MySqlCommand(consultaActualizar, conn, transaccion);
                    comandoActualizar.Parameters.AddWithValue("@cantidad", cantidadIngreso);
                    comandoActualizar.Parameters.AddWithValue("@idMedicamento", idMedicamentoSeleccionado);
                    comandoActualizar.ExecuteNonQuery();

                    transaccion.Commit(); MessageBox.Show("Medicamento ingresado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxAgregarCM.Clear(); dataGridView1.DataSource = Informacion_grid();
                }
                catch (MySqlException ex) { transaccion?.Rollback(); MessageBox.Show("Error al ingresar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void QuitarMedicamento()
        {
            if (idMedicamentoSeleccionado == -1 || !int.TryParse(textBoxQuitarCM.Text, out int cantidadQuitar) || cantidadQuitar <= 0)
            {
                MessageBox.Show("Seleccione medicamento e ingrese cantidad positiva.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            using (MySqlConnection conn = new MySqlConnection(conexionDB))
            {
                MySqlTransaction transaccion = null;
                try
                {
                    conn.Open(); transaccion = conn.BeginTransaction();
                    string consultaEgreso = "INSERT INTO medicamento_egresado (Cantidad_Egresada, Fecha_Egreso, ID_Medicamento, ID_Doctor) VALUES (@cantidad, @fecha, @idMedicamento, 1)";
                    MySqlCommand comandoEgreso = new MySqlCommand(consultaEgreso, conn, transaccion);
                    comandoEgreso.Parameters.AddWithValue("@cantidad", cantidadQuitar);
                    comandoEgreso.Parameters.AddWithValue("@fecha", DateTime.Now);
                    comandoEgreso.Parameters.AddWithValue("@idMedicamento", idMedicamentoSeleccionado);
                    comandoEgreso.ExecuteNonQuery();

                    string consultaActualizar = "UPDATE medicamento SET Cantidad_Existente = GREATEST(Cantidad_Existente - @cantidad, 0) WHERE ID_Medicamento = @idMedicamento";
                    MySqlCommand comandoActualizar = new MySqlCommand(consultaActualizar, conn, transaccion);
                    comandoActualizar.Parameters.AddWithValue("@cantidad", cantidadQuitar);
                    comandoActualizar.Parameters.AddWithValue("@idMedicamento", idMedicamentoSeleccionado);
                    comandoActualizar.ExecuteNonQuery();

                    transaccion.Commit(); MessageBox.Show("Cantidad quitada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxQuitarCM.Clear(); dataGridView1.DataSource = Informacion_grid();
                }
                catch (MySqlException ex) { transaccion?.Rollback(); MessageBox.Show("Error al quitar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Informacion_grid();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];
                    idMedicamentoSeleccionado = Convert.ToInt32(filaSeleccionada.Cells["ID_Medicamento"].Value);
                    nombreMedicamentoSeleccionado = filaSeleccionada.Cells["Nombre_Medicamento"].Value.ToString();
                }
                catch (Exception)
                {
                    idMedicamentoSeleccionado = -1;
                    nombreMedicamentoSeleccionado = "";
                }
            }
        }

        private void BtnMenuToggle_Click(object sender, EventArgs e)
        {
            if (panelMenuLateral.Width == anchoMenuContraido)
            {
                panelMenuLateral.Width = anchoMenuExpandido;
                btnMenuToggle.Text = "✕";
            }
            else
            {
                panelMenuLateral.Width = anchoMenuContraido;
                btnMenuToggle.Text = "☰";
            }
        }

        private void BtnAdministrarMedicamentos_Click(object sender, EventArgs e)
        {
            formularioActivo?.Close();
            formularioActivo = null;

            if (panel3 != null)
            {
                panel3.Visible = true;
                panel3.Dock = DockStyle.Fill;
                panel3.Parent = panelContenido;
                panel3.BringToFront();
            }
        }

        private void BtnRevisarFechas_Click(object sender, EventArgs e)
        {
            MostrarFormularioEnContenido(new Fechascs(conexionDB));
        }

        private void BtnDoctores_Click(object sender, EventArgs e)
        {
            MostrarFormularioEnContenido(new Formdoctores(conexionDB));
        }

        private void MostrarFormularioEnContenido(Form formHijo)
        {
            formularioActivo?.Close();

            if (panelContenido != null)
            {
                panel3.Visible = false;

                formularioActivo = formHijo;
                formHijo.TopLevel = false;
                formHijo.FormBorderStyle = FormBorderStyle.None;
                formHijo.Dock = DockStyle.Fill;

                panelContenido.Controls.Add(formHijo);
                formHijo.BringToFront();
                formHijo.Show();
            }
        }

        private void buttonInsertarM_Click(object sender, EventArgs e)
        {
            InsertarMedicamento(dataGridView1);
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            IngresarMedicamento();
        }

        private void buttonQuitar_Click_1(object sender, EventArgs e)
        {
            QuitarMedicamento();
        }

        private void TimerMenu_Tick(object sender, EventArgs e) { }
        private void panel1_Paint_1(object sender, PaintEventArgs e) { }
        private void textBoxNombreM_TextChanged(object sender, EventArgs e) { }
        private void buttonAdministrarM_Click(object sender, EventArgs e) { }
        private void comboBoxEleccion_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBoxCantidadM_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void textBoxAgregarCM_TextChanged(object sender, EventArgs e) { }
        private void textBoxQuitarCM_TextChanged(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void button_RevisarFechas_Click(object sender, EventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
        private void textBoxQuitarCM_TextChanged_1(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel5_Paint(object sender, PaintEventArgs e) { }
        private void buttonQuitar_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
    }
}