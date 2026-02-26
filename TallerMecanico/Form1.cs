using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TallerMecanico
{
    public partial class formMecanico : Form
    {
        List<Vehiculo> listaVehiculos = new List<Vehiculo>();
        Conexion con = new Conexion(); 

        public formMecanico()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvVehiculos.AutoGenerateColumns = true;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.MultiSelect = false;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos())
                    return;

                Vehiculo v = new Vehiculo()
                {
                    Serie = txtSerie.Text,
                    Placas = txtPlacas.Text,
                    Marca = txtMarca.Text,
                    Modelo = txtModelo.Text,
                    Color = txtColor.Text,
                    Km = txtKm.Text,
                    Tipo = txtTipo.Text,
                    Cliente = txtCliente.Text
                };

                listaVehiculos.Add(v);
                RefrescarGrid();
                Limpiar();

                GuardarEnBaseDeDatos(v);

                MessageBox.Show("Vehículo agregado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvVehiculos.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un registro para modificar");
                    return;
                }

                if (!ValidarCampos())
                    return;

                int index = dgvVehiculos.CurrentRow.Index;

                listaVehiculos[index].Serie = txtSerie.Text;
                listaVehiculos[index].Placas = txtPlacas.Text;
                listaVehiculos[index].Marca = txtMarca.Text;
                listaVehiculos[index].Modelo = txtModelo.Text;
                listaVehiculos[index].Color = txtColor.Text;
                listaVehiculos[index].Km = txtKm.Text;
                listaVehiculos[index].Tipo = txtTipo.Text;
                listaVehiculos[index].Cliente = txtCliente.Text;

                RefrescarGrid();
                Limpiar();

                // Actualizar en la base de datos
                ModificarEnBaseDeDatos(listaVehiculos[index]);

                MessageBox.Show("Vehículo modificado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvVehiculos.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un registro para eliminar");
                    return;
                }

                DialogResult resultado = MessageBox.Show(
                    "¿Está seguro de eliminar este vehículo?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (resultado == DialogResult.Yes)
                {
                    int index = dgvVehiculos.CurrentRow.Index;
                    Vehiculo v = listaVehiculos[index];

                    listaVehiculos.RemoveAt(index);
                    RefrescarGrid();
                    Limpiar();

                    EliminarDeBaseDeDatos(v);

                    MessageBox.Show("Vehículo eliminado correctamente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvVehiculos.CurrentRow != null)
            {
                txtSerie.Text = dgvVehiculos.CurrentRow.Cells["Serie"].Value?.ToString();
                txtPlacas.Text = dgvVehiculos.CurrentRow.Cells["Placas"].Value?.ToString();
                txtMarca.Text = dgvVehiculos.CurrentRow.Cells["Marca"].Value?.ToString();
                txtModelo.Text = dgvVehiculos.CurrentRow.Cells["Modelo"].Value?.ToString();
                txtColor.Text = dgvVehiculos.CurrentRow.Cells["Color"].Value?.ToString();
                txtKm.Text = dgvVehiculos.CurrentRow.Cells["Km"].Value?.ToString();
                txtTipo.Text = dgvVehiculos.CurrentRow.Cells["Tipo"].Value?.ToString();
                txtCliente.Text = dgvVehiculos.CurrentRow.Cells["Cliente"].Value?.ToString();
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtSerie.Text) ||
                string.IsNullOrWhiteSpace(txtPlacas.Text) ||
                string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtColor.Text) ||
                string.IsNullOrWhiteSpace(txtKm.Text) ||
                string.IsNullOrWhiteSpace(txtTipo.Text) ||
                string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios");
                return false;
            }

            if (!int.TryParse(txtKm.Text, out _))
            {
                MessageBox.Show("El campo KM debe ser numérico");
                txtKm.Focus();
                return false;
            }

            return true;
        }

        private void RefrescarGrid()
        {
            dgvVehiculos.DataSource = null;
            dgvVehiculos.DataSource = listaVehiculos;
        }

        private void Limpiar()
        {
            txtSerie.Clear();
            txtPlacas.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtColor.Clear();
            txtKm.Clear();
            txtTipo.Clear();
            txtCliente.Clear();
        }

        private void GuardarEnBaseDeDatos(Vehiculo v)
        {
            using (var cn = con.Abrir())
            {
                string sql = @"INSERT INTO vehiculos
                               (Serie, Placas, Marca, Modelo, Color, Km, Tipo, Cliente)
                               VALUES
                               (@Serie, @Placas, @Marca, @Modelo, @Color, @Km, @Tipo, @Cliente)";
                MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@Serie", v.Serie);
                cmd.Parameters.AddWithValue("@Placas", v.Placas);
                cmd.Parameters.AddWithValue("@Marca", v.Marca);
                cmd.Parameters.AddWithValue("@Modelo", v.Modelo);
                cmd.Parameters.AddWithValue("@Color", v.Color);
                cmd.Parameters.AddWithValue("@Km", int.Parse(v.Km));
                cmd.Parameters.AddWithValue("@Tipo", v.Tipo);
                cmd.Parameters.AddWithValue("@Cliente", v.Cliente);
                cmd.ExecuteNonQuery();
            }
        }

        private void ModificarEnBaseDeDatos(Vehiculo v)
        {
            using (var cn = con.Abrir())
            {
                string sql = @"UPDATE vehiculos SET
                               Serie=@Serie, Placas=@Placas, Marca=@Marca, Modelo=@Modelo,
                               Color=@Color, Km=@Km, Tipo=@Tipo, Cliente=@Cliente
                               WHERE Serie=@Serie"; 
                MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@Serie", v.Serie);
                cmd.Parameters.AddWithValue("@Placas", v.Placas);
                cmd.Parameters.AddWithValue("@Marca", v.Marca);
                cmd.Parameters.AddWithValue("@Modelo", v.Modelo);
                cmd.Parameters.AddWithValue("@Color", v.Color);
                cmd.Parameters.AddWithValue("@Km", int.Parse(v.Km));
                cmd.Parameters.AddWithValue("@Tipo", v.Tipo);
                cmd.Parameters.AddWithValue("@Cliente", v.Cliente);
                cmd.ExecuteNonQuery();
            }
        }

        private void EliminarDeBaseDeDatos(Vehiculo v)
        {
            using (var cn = con.Abrir())
            {
                string sql = "DELETE FROM vehiculos WHERE Serie=@Serie";
                MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@Serie", v.Serie);
                cmd.ExecuteNonQuery();
            }
        }
    }
}