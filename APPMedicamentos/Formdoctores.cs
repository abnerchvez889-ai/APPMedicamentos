using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace APPMedicamentos
{
    public partial class Formdoctores : Form
    {
        private string cadenaConexion;
        private int idDoctorSeleccionado = -1;

        public Formdoctores(string conexion)
        {
            InitializeComponent();
            this.cadenaConexion = conexion;
            this.Load += Formdoctores_Load;

            if (buttonInsertarDoc != null) buttonInsertarDoc.Click += ButtonInsertarDoc_Click;
            if (btnActualizarDoc != null) btnActualizarDoc.Click += BtnActualizarDoc_Click;
            if (btnEliminarDoc != null) btnEliminarDoc.Click += BtnEliminarDoc_Click;
            if (dataGridViewDoctores != null) dataGridViewDoctores.SelectionChanged += DataGridViewDoctores_SelectionChanged;
        }

        private void Formdoctores_Load(object sender, EventArgs e)
        {
            CargarDoctores();
            if (dataGridViewDoctores != null)
            {
                dataGridViewDoctores.ReadOnly = true;
                dataGridViewDoctores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridViewDoctores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void CargarDoctores()
        {
            DataTable tabla = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string consulta = "SELECT ID_Doctores, Nombre_Doctor, Apellido_Doctor FROM doctores ORDER BY Nombre_Doctor";
                    MySqlCommand comando = new MySqlCommand(consulta, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
                    adapter.Fill(tabla);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al cargar doctores: " + ex.Message, "Error de DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            if (dataGridViewDoctores != null)
            {
                dataGridViewDoctores.DataSource = tabla;
                if (dataGridViewDoctores.Columns.Contains("ID_Doctores"))
                {
                    dataGridViewDoctores.Columns["ID_Doctores"].Name = "ID_Doctor";
                }
            }
        }

        private void ButtonInsertarDoc_Click(object sender, EventArgs e)
        {
            if (textBoxNombreDoc == null || textBoxApellidoDoc == null) return;

            if (string.IsNullOrWhiteSpace(textBoxNombreDoc.Text) || string.IsNullOrWhiteSpace(textBoxApellidoDoc.Text))
            {
                MessageBox.Show("Complete el nombre y el apellido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string consulta = "INSERT INTO doctores (Nombre_Doctor, Apellido_Doctor) VALUES (@nombre, @apellido)";
                    MySqlCommand comando = new MySqlCommand(consulta, conn);
                    comando.Parameters.AddWithValue("@nombre", textBoxNombreDoc.Text);
                    comando.Parameters.AddWithValue("@apellido", textBoxApellidoDoc.Text);
                    comando.ExecuteNonQuery();

                    MessageBox.Show("Doctor insertado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxNombreDoc.Clear();
                    textBoxApellidoDoc.Clear();
                    CargarDoctores();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al insertar doctor: " + ex.Message, "Error de DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnActualizarDoc_Click(object sender, EventArgs e)
        {
            if (idDoctorSeleccionado == -1)
            {
                MessageBox.Show("Seleccione un doctor para actualizar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (textBoxNombreDoc == null || textBoxApellidoDoc == null) return;

            if (string.IsNullOrWhiteSpace(textBoxNombreDoc.Text) || string.IsNullOrWhiteSpace(textBoxApellidoDoc.Text))
            {
                MessageBox.Show("Complete el nombre y el apellido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string consulta = "UPDATE doctores SET Nombre_Doctor = @nombre, Apellido_Doctor = @apellido WHERE ID_Doctores = @id";
                    MySqlCommand comando = new MySqlCommand(consulta, conn);
                    comando.Parameters.AddWithValue("@nombre", textBoxNombreDoc.Text);
                    comando.Parameters.AddWithValue("@apellido", textBoxApellidoDoc.Text);
                    comando.Parameters.AddWithValue("@id", idDoctorSeleccionado);
                    comando.ExecuteNonQuery();

                    MessageBox.Show("Doctor actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDoctores();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al actualizar doctor: " + ex.Message, "Error de DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEliminarDoc_Click(object sender, EventArgs e)
        {
            if (idDoctorSeleccionado == -1)
            {
                MessageBox.Show("Seleccione un doctor para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este doctor? (Puede afectar registros de egreso)", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string consulta = "DELETE FROM doctores WHERE ID_Doctores = @id";
                    MySqlCommand comando = new MySqlCommand(consulta, conn);
                    comando.Parameters.AddWithValue("@id", idDoctorSeleccionado);
                    comando.ExecuteNonQuery();

                    MessageBox.Show("Doctor eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    idDoctorSeleccionado = -1;
                    if (textBoxNombreDoc != null) textBoxNombreDoc.Clear();
                    if (textBoxApellidoDoc != null) textBoxApellidoDoc.Clear();
                    CargarDoctores();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al eliminar doctor: " + ex.Message, "Error de DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DataGridViewDoctores_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewDoctores != null && dataGridViewDoctores.SelectedRows.Count > 0)
            {
                try
                {
                    DataGridViewRow filaSeleccionada = dataGridViewDoctores.SelectedRows[0];
                    idDoctorSeleccionado = Convert.ToInt32(filaSeleccionada.Cells["ID_Doctor"].Value);

                    if (textBoxNombreDoc != null) textBoxNombreDoc.Text = filaSeleccionada.Cells["Nombre_Doctor"].Value.ToString();
                    if (textBoxApellidoDoc != null) textBoxApellidoDoc.Text = filaSeleccionada.Cells["Apellido_Doctor"].Value.ToString();

                }
                catch (Exception)
                {
                    idDoctorSeleccionado = -1;
                }
            }
            else
            {
                idDoctorSeleccionado = -1;
            }
        }
    }
}