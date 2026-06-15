namespace GestionEstudiantes1.Models
{
    public class Estudiante
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public int Edad { get; set; }

        public double Promedio { get; set; }

        // Aprobado si promedio >= 6
        public bool EstaAprobado()
        {
            return Promedio >= 6;
        }

        // Categoría según promedio
        public string ObtenerCategoria()
        {
            if (Promedio >= 9)
                return "Excelente";

            if (Promedio >= 7)
                return "Bueno";

            if (Promedio >= 6)
                return "Suficiente";

            return "Insuficiente";
        }

        // Menor de edad
        public bool EsMenorDeEdad()
        {
            return Edad < 18;
        }

        // Promedio con 2 decimales
        public string PromedioFormateado()
        {
            return Promedio.ToString("F2");
        }

        // ToString
        public override string ToString()
        {
            return $"{Nombre} - {Promedio} ({ObtenerCategoria()})";
        }
    }
}