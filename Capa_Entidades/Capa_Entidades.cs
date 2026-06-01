using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidades
{
    // =========================
    // ESTUDIANTE
    // =========================
    public class Estudiante
    {
        public int Id_Estudiante { get; set; }     // ID (PK)
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public int Id_Area_Tecnica { get; set; }
        public bool Estado { get; set; }
    }

    // =========================
    // ÁREA TÉCNICA
    // =========================
    public class Area_Tecnica
    {
        public int Id_Area_Tecnica { get; set; }
        public string Nom_Area { get; set; }
    }

    // =========================
    // MATERIA
    // =========================
    public class Materia
    {
        public int Id_Materia { get; set; }
        public string Nombre_Materia { get; set; }
        public bool Estado { get; set; }
    }

    // =========================
    // ESTUDIANTE - MATERIA
    // =========================
    public class Estudiante_Materia
    {
        public int Id_Estudiante { get; set; }
        public int Id_Materia { get; set; }
    }
}