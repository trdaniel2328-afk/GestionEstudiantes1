using GestionEstudiantes1.Models;
using GestionEstudiantes1.Repositories;
using GestionEstudiantes1.Validators;
using GestionEstudiantes1.Exceptions;

namespace GestionEstudiantes1.Services
{
    public class EstudianteService
    {
        private readonly IEstudianteRepository _repository;
        private readonly IValidator<Estudiante> _validator;

        public EstudianteService(
            IEstudianteRepository repository,
            IValidator<Estudiante> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<List<Estudiante>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Estudiante?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            return await _repository.GetByIdAsync(id);
        }

        public async Task<Estudiante> AgregarAsync(Estudiante nuevo)
        {
            var validationResult = _validator.Validate(nuevo);  

            ///////////////PREG 3.1//////////////////////
            if (!validationResult.IsValid)
            {
                throw new ValidationException(
                    validationResult.GetErrorsSummary());
            }

            // Regla 1: máximo 3 estudiantes destacados
            var estudiantes = await _repository.GetAllAsync();

            var estudiantesDestacados =
                estudiantes.Count(e => e.Promedio > 9.5);

            if (nuevo.Promedio > 9.5 &&
                estudiantesDestacados >= 3)
            {
                throw new BusinessException(
                    "Límite de estudiantes destacados alcanzado (máximo 3)");
            }

            // Regla 2: menores de edad
            if (nuevo.Edad < 18 &&
                nuevo.Promedio < 6)
            {
                throw new BusinessException(
                    "Los estudiantes menores de edad deben tener promedio mínimo 6");
            }

            await _repository.AddAsync(nuevo);

            return nuevo;
        }

        public async Task EliminarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            await _repository.DeleteAsync(id);
        }

        public async Task ActualizarAsync(Estudiante estudiante)
        {
            var validationResult = _validator.Validate(estudiante);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(
                    validationResult.GetErrorsSummary());
            }

            await _repository.UpdateAsync(estudiante);
        }

        public async Task<List<Estudiante>> BuscarAsync(
            string? nombre,
            int? edadMin,
            int? edadMax,
            double? promedioMin)
        {
            var estudiantes =
                await _repository.GetAllAsync();

            var query = estudiantes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                query = query.Where(e =>
                    e.Nombre.Contains(
                        nombre,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (edadMin.HasValue)
            {
                query = query.Where(
                    e => e.Edad >= edadMin.Value);
            }

            if (edadMax.HasValue)
            {
                query = query.Where(
                    e => e.Edad <= edadMax.Value);
            }

            if (promedioMin.HasValue)
            {
                query = query.Where(
                    e => e.Promedio >= promedioMin.Value);
            }

            return query.ToList();
        }

        public async Task<EstadisticasEstudiantes>
            ObtenerEstadisticasAsync()
        {
            var estudiantes =
                await _repository.GetAllAsync();

            if (!estudiantes.Any())
                return new EstadisticasEstudiantes();

            return new EstadisticasEstudiantes
            {
                TotalEstudiantes = estudiantes.Count(),

                PromedioGeneral =
                    estudiantes.Average(
                        e => e.Promedio),

                MejorEstudiante =
                    estudiantes
                    .OrderByDescending(
                        e => e.Promedio)
                    .FirstOrDefault(),

                PeorEstudiante =
                    estudiantes
                    .OrderBy(
                        e => e.Promedio)
                    .FirstOrDefault(),

                Aprobados =
                    estudiantes.Count(
                        e => e.EstaAprobado()),

                Reprobados =
                    estudiantes.Count(
                        e => !e.EstaAprobado())
            };
        }
    }

    public class EstadisticasEstudiantes
    {
        public int TotalEstudiantes { get; set; }

        public double PromedioGeneral { get; set; }

        public Estudiante? MejorEstudiante { get; set; }

        public Estudiante? PeorEstudiante { get; set; }

        public int Aprobados { get; set; }

        public int Reprobados { get; set; }
    }
}