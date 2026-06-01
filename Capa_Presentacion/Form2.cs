using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Capa_Presentacion
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Cadena de conexión (ajústala a tu servidor y base de datos)
            string connectionString = "Server=POKEPC\\SQLEXPRESS;Database=Gestion_escolar;Integrated Security=True;";

            // Consulta SQL: solo materia y profesor
            string query = "SELECT Materia, Apellido + ', ' + Nombre AS Profesor FROM Profesores";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Asignar al DataGridView
                dataGridView1.DataSource = dt;
            }

        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            string connectionString = "Server=POKEPC\\SQLEXPRESS;Database=Gestion_escolar;Integrated Security=True;";

            // Tomar valores de los TextBox
            string nombreEstudiante = txtNombreEstudiante.Text;
            string areaTecnica = txtAreaTecnica.Text;

            // Consulta SQL (la misma que probaste en SQL Server, pero con parámetros)
            string query = @"SELECT e.Nombre + ' ' + e.Apellidos AS Estudiante,
                            a.Nom_Area AS Area_Tecnica,
                            p.Materia,
                            p.Apellido + ', ' + p.Nombre AS Profesores
                     FROM Estudiantes e
                     INNER JOIN Area_Tecnica a ON e.id_Area_Tecnica = a.id_Area_Tecnica
                     INNER JOIN EstudiantesProfesores ep ON e.id_Estudiante = e.id_Estudiante 
                     INNER JOIN Profesores p ON ep.ProfesorID = p.ProfesorID
                     WHERE e.Nombre LIKE @nombre AND a.Nom_Area LIKE @area";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@nombre", "%" + nombreEstudiante + "%");
                da.SelectCommand.Parameters.AddWithValue("@area", "%" + areaTecnica + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                // Mostrar resultados en el DataGridView
                dataGridView1.DataSource = dt;
            }



        }

    }
}
