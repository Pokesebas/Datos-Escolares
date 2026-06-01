using Capa_Entidades;
using Capa_Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capa_Presentacion
{
    public partial class Form1 : Form
    {
        private CN_Estudiante negocio = new CN_Estudiante();

        public Form1()
        {
            InitializeComponent();
        }

        // =========================
        // CARGAR DATOS
        // =========================
        private void CargarTodos()
        {
            dgvEstudiantes.DataSource = negocio.ObtenerTodos();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarTodos();
        }

        // =========================
        // LIMPIAR
        // =========================
        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtidest.Clear();
            txtnombre.Clear();
            txtapellidos.Clear();
            txtdireccion.Clear();
            txttelefono.Clear();
            txtemail.Clear();
            txtarea.Clear();
        }

        // =========================
        // SALIR
        // =========================
        private void btnsalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        // =========================
        // RECARGAR
        // =========================
        private void btnrestart_Click(object sender, EventArgs e)
        {
            try
            {
                CargarTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al recargar: " + ex.Message);
            }
        }

        // =========================
        // ELIMINAR
        // =========================
        private void btneliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txteliminar.Text))
                {
                    MessageBox.Show("Debe ingresar el ID del estudiante.");
                    return;
                }

                int id = Convert.ToInt32(txteliminar.Text);
                negocio.Eliminar(id);

                MessageBox.Show("Estudiante eliminado correctamente.");
                CargarTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        // =========================
        // FILTRAR INFORMÁTICOS
        // =========================
        private void btninformatics_Click(object sender, EventArgs e)
        {
            try
            {
                dgvEstudiantes.DataSource = negocio.ObtenerInformaticos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar: " + ex.Message);
            }
        }

        // =========================
        // REGISTRAR / ACTUALIZAR
        // =========================
        private void btnregistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnombre.Text) ||
                string.IsNullOrWhiteSpace(txtapellidos.Text) ||
                string.IsNullOrWhiteSpace(txtarea.Text))
            {
                MessageBox.Show("Complete los campos obligatorios.");
                return;
            }

            Estudiante est = new Estudiante
            {
                Id_Estudiante = string.IsNullOrWhiteSpace(txtidest.Text)
                    ? 0
                    : Convert.ToInt32(txtidest.Text),

                Nombre = txtnombre.Text,
                Apellidos = txtapellidos.Text,
                Direccion = txtdireccion.Text,
                Telefono = txttelefono.Text,
                Email = txtemail.Text,
                Id_Area_Tecnica = Convert.ToInt32(txtarea.Text),
                Estado = true
            };

            try
            {
                bool actualizado = negocio.Guardar_Actualizar(est);

                MessageBox.Show(
                    actualizado
                        ? "Estudiante actualizado correctamente"
                        : "Estudiante registrado correctamente"
                );

                CargarTodos();
                btnlimpiar_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvEstudiantes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Para evitar encabezados
            {
                DataGridViewRow fila = dgvEstudiantes.Rows[e.RowIndex];

                txtnombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtapellidos.Text = fila.Cells["Apellidos"].Value.ToString();
                txtdireccion.Text = fila.Cells["Direccion"].Value.ToString();
                txttelefono.Text = fila.Cells["Telefono"].Value.ToString();
                txtemail.Text = fila.Cells["Email"].Value.ToString();
                txtarea.Text = fila.Cells["id_Area_Tecnica"].Value.ToString();
                txtidest.Text = fila.Cells["id_Estudiante"].Value.ToString();

            }

        }

        private void btnreportes_Click(object sender, EventArgs e)
        {


        }

        private void btnbuscarestudiante_Click(object sender, EventArgs e)
        {
            Form2 formularioSospechoso = new Form2();
            formularioSospechoso.Show();
        }
    }
}
