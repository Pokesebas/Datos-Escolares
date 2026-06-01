using Capa_Datos;
using Capa_Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Capa_Negocio
{
    public class CN_Estudiante
    {
        private CD_Estudiante datos = new CD_Estudiante();

        public void Insertar(Estudiante e)
        {
            datos.Insertar(e);
        }

        public DataTable ObtenerTodos()
        {
            return datos.ListarTodos();
        }

        public DataTable ObtenerInformaticos()
        {
            return datos.EstudiantesInformaticos();
        }

        public void Eliminar(int id)
        {
            datos.Eliminar(id);
        }

        public bool Guardar_Actualizar(Estudiante est)
        {
            return datos.Guardar_Actualizar(est);
        }
    }

    public class CN_Materia
    {
        private CD_Materia datos = new CD_Materia();

        public void Actualizar(string nombre)
        {
            datos.Actualizar(nombre);
        }
    }
}
