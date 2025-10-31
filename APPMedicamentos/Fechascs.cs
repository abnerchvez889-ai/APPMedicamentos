using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace APPMedicamentos
{
    public partial class Fechascs : Form
    {
        private string cadenaConexion;

        public Fechascs(string conexion)
        {
            InitializeComponent();
            this.cadenaConexion = conexion;
            this.Load += Fechascs_Load;
        }

        private void Fechascs_Load(object sender, EventArgs e)
        {
            InicializarComponentes();
            CargarHistorial(DateTime.Today.AddDays(-30), DateTime.Today, "TODOS");
        }

        private void InicializarComponentes()
        {
            if (dtpDesde != null) dtpDesde.Value = DateTime.Today.AddDays(-30);
            if (dtpHasta != null) dtpHasta.Value = DateTime.Today;

            if (comboBoxTipoRegistro != null)
            {
                comboBoxTipoRegistro.Items.Clear();
                comboBoxTipoRegistro.Items.Add("TODOS");
                comboBoxTipoRegistro.Items.Add("INGRESOS");
                comboBoxTipoRegistro.Items.Add("EGRESOS");
                comboBoxTipoRegistro.SelectedIndex = 0;
            }

            if (dataGridViewHistorial != null)
            {
                dataGridViewHistorial.ReadOnly = true;
                dataGridViewHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridViewHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            if (btnBuscarHistorial != null)
            {
                btnBuscarHistorial.Click -= BtnBuscarHistorial_Click;
                btnBuscarHistorial.Click += BtnBuscarHistorial_Click;
            }
        }

        private void BtnBuscarHistorial_Click(object sender, EventArgs e)
        {
            if (dtpDesde == null || dtpHasta == null || comboBoxTipoRegistro == null) return;

            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);
            string tipo = comboBoxTipoRegistro.SelectedItem.ToString();

            if (desde > hasta)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CargarHistorial(desde, hasta, tipo);
        }

        private void CargarHistorial(DateTime desde, DateTime hasta, string tipo)
        {
            DataTable tabla = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string sqlIngresos = @"
                        SELECT 
                            mi.Fecha_Aumento AS Fecha,
                            'INGRESO' AS Tipo,
                            m.Nombre_Medicamento AS Medicamento,
                            mi.Cantidad_Ingresada AS Cantidad,
                            m.Medida_Medicamento AS Medida,
                            NULL AS Doctor
                        FROM medicamento_ingresado mi
                        JOIN medicamento m ON mi.ID_Medicamento = m.ID_Medicamento
                        WHERE mi.Fecha_Aumento BETWEEN @desde AND @hasta";

                    string sqlEgresos = @"
                        SELECT 
                            me.Fecha_Egreso AS Fecha,
                            'EGRESO' AS Tipo,
                            m.Nombre_Medicamento AS Medicamento,
                            me.Cantidad_Egresada AS Cantidad,
                            m.Medida_Medicamento AS Medida,
                            d.Nombre_Doctor AS Doctor
                        FROM medicamento_egresado me
                        JOIN medicamento m ON me.ID_Medicamento = m.ID_Medicamento
                        LEFT JOIN doctores d ON me.ID_Doctor = d.ID_Doctores 
                        WHERE me.Fecha_Egreso BETWEEN @desde AND @hasta";

                    string consultaFinal = "";

                    if (tipo == "INGRESOS")
                    {
                        consultaFinal = sqlIngresos;
                    }
                    else if (tipo == "EGRESOS")
                    {
                        consultaFinal = sqlEgresos;
                    }
                    else
                    {
                        consultaFinal = $"{sqlIngresos} UNION ALL {sqlEgresos} ORDER BY Fecha DESC";
                    }

                    MySqlCommand comando = new MySqlCommand(consultaFinal, conn);
                    comando.Parameters.AddWithValue("@desde", desde);
                    comando.Parameters.AddWithValue("@hasta", hasta);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
                    adapter.Fill(tabla);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al cargar el historial: " + ex.Message, "Error de DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            if (dataGridViewHistorial != null)
            {
                dataGridViewHistorial.DataSource = tabla;
            }
        }
    }
}