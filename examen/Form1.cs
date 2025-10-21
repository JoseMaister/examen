using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace examen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CargarPersonas();
            CargarCoches();
        }

        private void CargarPersonas()
        {
            dgvPersonas.DataSource = null;
            List<Persona> lista = Funciones.ObtenerPersonas();
            dgvPersonas.DataSource = lista;
        }





        private void CargarPropietariosCombo()
        {
            cmbPropietario.DataSource = null;
            cmbPropietario.DataSource = Funciones.ObtenerPersonas();
            cmbPropietario.DisplayMember = "NombreCompleto";
            cmbPropietario.ValueMember = "PersonaID";
        }

        private void CargarCoches()
        {
            dgvCoches.DataSource = null;
            List<Coche> lista = Funciones.ObtenerCoches();
            dgvCoches.DataSource = lista;
            CargarPropietariosCombo();
        }




        private void dgvCoches_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCoches.CurrentRow != null)
            {
                Coche c = (Coche)dgvCoches.CurrentRow.DataBoundItem;
                txtVIN.Text = c.VIN;
                txtModelo.Text = c.Modelo;
                txtMarca.Text = c.Marca;
                cmbPropietario.SelectedValue = c.PersonaID;
            }
        }

        private void btnAgregarPersona_Click_1(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido))
            {
                MessageBox.Show("Ingrese nombre y apellido.");
                return;
            }

            bool exito = Funciones.AgregarPersona(nombre, apellido);
            if (!exito)
            {
                MessageBox.Show("La persona ya existe.");
                return;
            }

            txtNombre.Clear();
            txtApellido.Clear();
            CargarPersonas();
            CargarPropietariosCombo();
        }

        private void btnEditarPersona_Click_1(object sender, EventArgs e)
        {
            if (dgvPersonas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una persona para editar.");
                return;
            }

            Persona p = (Persona)dgvPersonas.CurrentRow.DataBoundItem;
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido))
            {
                MessageBox.Show("Ingrese nombre y apellido.");
                return;
            }

            try
            {
                Conexion c = new Conexion();
                c.Abrir();
                string update = "UPDATE Persona SET nombre=@nombre, apellido=@apellido WHERE id=@id";
                var cmd = new MySql.Data.MySqlClient.MySqlCommand(update, c.ObtenerConexion());
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido", apellido);
                cmd.Parameters.AddWithValue("@id", p.PersonaID);
                cmd.ExecuteNonQuery();
                c.Cerrar();

                MessageBox.Show("Persona actualizada correctamente.");
                CargarPersonas();
                CargarPropietariosCombo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnAgregarCoche_Click_1(object sender, EventArgs e)
        {
            string vin = txtVIN.Text.Trim();
            string marca = txtMarca.Text.Trim();
            string modelo = txtModelo.Text.Trim();

            if (cmbPropietario.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un propietario.");
                return;
            }

            int personaId = (int)cmbPropietario.SelectedValue;

            if (string.IsNullOrEmpty(vin) || string.IsNullOrEmpty(modelo))
            {
                MessageBox.Show("Ingrese VIN y modelo.");
                return;
            }

            bool exito = Funciones.AgregarCoche(marca, modelo, vin, personaId);
            if (!exito)
            {
                MessageBox.Show("El coche con ese VIN ya existe.");
                return;
            }

            txtVIN.Clear();
            txtModelo.Clear();
            CargarCoches();
        }

        private void btnEditarCoche_Click_1(object sender, EventArgs e)
        {
            if (dgvCoches.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un coche para editar.");
                return;
            }

            Coche c = (Coche)dgvCoches.CurrentRow.DataBoundItem;
            string vin = txtVIN.Text.Trim();
            string modelo = txtModelo.Text.Trim();
            string marca = txtMarca.Text.Trim();
            int personaId = (int)cmbPropietario.SelectedValue;

            if (string.IsNullOrEmpty(vin) || string.IsNullOrEmpty(modelo))
            {
                MessageBox.Show("Ingrese VIN y modelo.");
                return;
            }

            try
            {
                Conexion conn = new Conexion();
                conn.Abrir();
                string update = "UPDATE coche SET vin=@vin, marca=@marca, Modelo=@modelo WHERE id=@id";
                var cmd = new MySql.Data.MySqlClient.MySqlCommand(update, conn.ObtenerConexion());
                cmd.Parameters.AddWithValue("@vin", vin);
                cmd.Parameters.AddWithValue("@modelo", modelo);
                cmd.Parameters.AddWithValue("@marca", marca);
                cmd.Parameters.AddWithValue("@id", c.CocheID);
                cmd.ExecuteNonQuery();
                string update2 = "UPDATE propietario_coche SET persona_id=@persona_id WHERE coche_id=@coche_id";
                var cmd2 = new MySql.Data.MySqlClient.MySqlCommand(update, conn.ObtenerConexion());
                cmd.Parameters.AddWithValue("@persona_id", personaId);
                cmd.Parameters.AddWithValue("@coche_id", c.CocheID);
                cmd.ExecuteNonQuery();
                conn.Cerrar();

                MessageBox.Show("Coche actualizado correctamente.");
                CargarCoches();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void dgvPersonas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow row = dgvPersonas.Rows[e.RowIndex];

                
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtApellido.Text = row.Cells["Apellido"].Value.ToString();

            }
        }

        private void dgvCoches_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCoches.Rows[e.RowIndex];
                Coche c = row.DataBoundItem as Coche;
                if (c == null) return;

                txtVIN.Text = c.VIN ?? "";
                txtModelo.Text = c.Modelo ?? "";
                txtMarca.Text = c.Marca ?? "";

                // Asignar el propietario al ComboBox de forma segura
                if (c.PersonaID != 0 && cmbPropietario.Items.Count > 0)
                {
                    var existe = cmbPropietario.Items.Cast<Persona>()
                                 .Any(p => p.PersonaID == c.PersonaID);
                    cmbPropietario.SelectedValue = existe ? c.PersonaID : -1;
                }
                else
                {
                    cmbPropietario.SelectedIndex = -1; // No hay propietario asignado
                }
            }
        }

        private void dgvCoches_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
