using Capa_Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;


namespace Capa_Datos
{
    // =========================
    // CONEXIÓN
    // =========================
    public class Conexion
    {
        private readonly string cadenaConexion =
            "Server=POKEPC\\SQLEXPRESS;Database=Gestion_escolar;Integrated Security=True;";

        protected SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }

    // =========================
    // ESTUDIANTE
    // =========================
    public class CD_Estudiante : Conexion
    {
        // INSERTAR
        public void Insertar(Estudiante est)
        {
            using (SqlConnection cn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Insertar_Estudiante", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", est.Nombre);
                cmd.Parameters.AddWithValue("@Apellidos", est.Apellidos);
                cmd.Parameters.AddWithValue("@Direccion", est.Direccion);
                cmd.Parameters.AddWithValue("@Telefono", est.Telefono);
                cmd.Parameters.AddWithValue("@Email", est.Email);
                cmd.Parameters.AddWithValue("@id_Area_Tecnica", est.Id_Area_Tecnica);
                cmd.Parameters.AddWithValue("@Estado", est.Estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // LISTAR TODOS ✅ (ERROR SOLUCIONADO AQUÍ)
        public DataTable ListarTodos()
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM dbo.Estudiantes", cn))
            {
                da.Fill(dt);
            }

            return dt;
        }

        // FILTRAR INFORMÁTICOS
        public DataTable EstudiantesInformaticos()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Estudiantes_Informaticos", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(tabla);
                }
            }

            return tabla;
        }

        // ELIMINAR
        public void Eliminar(int id)
        {
            using (SqlConnection cn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Eliminar_Estudiante", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Estudiante", id);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // INSERTAR / ACTUALIZAR
        public bool Guardar_Actualizar(Estudiante est)
        {
            using (SqlConnection cn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Insertar_Estudiante", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@id_Estudiante",
                    est.Id_Estudiante == 0 ? (object)DBNull.Value : est.Id_Estudiante
                );

                cmd.Parameters.AddWithValue("@Nombre", est.Nombre);
                cmd.Parameters.AddWithValue("@Apellidos", est.Apellidos);
                cmd.Parameters.AddWithValue("@Direccion", est.Direccion);
                cmd.Parameters.AddWithValue("@Telefono", est.Telefono);
                cmd.Parameters.AddWithValue("@Email", est.Email);
                cmd.Parameters.AddWithValue("@id_Area_Tecnica", est.Id_Area_Tecnica);
                cmd.Parameters.AddWithValue("@Estado", est.Estado);

                SqlParameter actualizado = new SqlParameter("@Actualizado", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };

                cmd.Parameters.Add(actualizado);

                cn.Open();
                cmd.ExecuteNonQuery();

                return Convert.ToBoolean(actualizado.Value);
            }
        }
    }


    // =========================
    // MATERIA
    // =========================
    public class CD_Materia : Conexion
    {
        public void Actualizar(string nombreMateria)
        {
            using (SqlConnection cn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Actualizar_Materia", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre_Materia", nombreMateria);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

