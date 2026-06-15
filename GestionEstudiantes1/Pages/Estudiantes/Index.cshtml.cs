using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GestionEstudiantes1.Models;
using GestionEstudiantes1.Services;
using GestionEstudiantes1.Exceptions;

namespace GestionEstudiantes1.Pages.Estudiantes
{
    public class IndexModel : PageModel
    {
        private readonly EstudianteService _service;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(
            EstudianteService service,
            ILogger<IndexModel> logger)
        {
            _service = service;
            _logger = logger;
        }

        public List<Estudiante> Estudiantes { get; set; } = new();

        public EstadisticasEstudiantes? Estadisticas { get; set; }


        ////////////////////////////MOSTRAR 2 /////////////////////
        [BindProperty]
        public Estudiante NuevoEstudiante { get; set; } = new();

        [BindProperty]
        public bool ModoEdicion { get; set; }

        [BindProperty]
        public int IdEdicion { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? FiltroNombre { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? EdadMinima { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? EdadMaxima { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? CategoriaFiltro { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? EstadoFiltro { get; set; }

        public string? MensajeExito { get; set; }

        public string? MensajeError { get; set; }

        //////////////PREG 5
        public async Task OnGetAsync()
        {
            await CargarDatosAsync();
        }

        public async Task<IActionResult> OnGetEditAsync(int id)
        {
            var estudiante =
                await _service.ObtenerPorIdAsync(id);

            if (estudiante == null)
            {
                MensajeError = "Estudiante no encontrado";

                await CargarDatosAsync();

                return Page();
            }

            await CargarDatosAsync();

            NuevoEstudiante = estudiante;

            IdEdicion = estudiante.Id;

            ModoEdicion = true;

            return Page();
        }

        
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await CargarDatosAsync();
                return Page();
            }

            try
            {
                var nuevo =
                    await _service.AgregarAsync(  
                        NuevoEstudiante);

                MensajeExito =
                    $"Estudiante '{nuevo.Nombre}' agregado correctamente";

                NuevoEstudiante = new Estudiante();
                ModelState.Clear();

                await CargarDatosAsync();

                return Page();
            }
            catch (ValidationException ex)
            {
                MensajeError = ex.Message;
                _logger.LogWarning(ex,
                    "Error de validación");
            }
            catch (BusinessException ex)
            {
                MensajeError = ex.Message;
                _logger.LogWarning(ex,
                    "Error de negocio");
            }
            catch (Exception ex)
            {
                MensajeError =
                    "Ocurrió un error inesperado";

                _logger.LogError(ex,
                    "Error al agregar estudiante");
            }

            await CargarDatosAsync();

            return Page();
        }

        ///////////////MOSTRAR PREG. 2.2
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                await _service.EliminarAsync(id);

                MensajeExito =
                    "Estudiante eliminado correctamente";
            }

            //////////MOSTRAR PREG. 2.3
            catch (NotFoundException ex)
            {
                MensajeError = ex.Message;
            }
            catch (Exception ex)
            {
                MensajeError =
                    "Error al eliminar el estudiante";

                _logger.LogError(ex,
                    "Error al eliminar estudiante {Id}",
                    id);
            }

            await CargarDatosAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            try
            {
                NuevoEstudiante.Id = IdEdicion;

                await _service.ActualizarAsync(
                    NuevoEstudiante);

                MensajeExito =
                    "Estudiante actualizado correctamente";

                ModoEdicion = false;

                IdEdicion = 0;

                NuevoEstudiante = new Estudiante();

                ModelState.Clear();
            }

            /////PREG 3.3
            catch (Exception ex)
            {
                MensajeError = ex.Message;
            }

            await CargarDatosAsync();

            return Page();
        }


        //private async Task CargarDatosAsync()
        //{
        //    try
        //    {
        //        Estudiantes =
        //            await _service.ObtenerTodosAsync();

        //        Estadisticas =
        //            await _service.ObtenerEstadisticasAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        MensajeError = ex.ToString();

        //        _logger.LogError(ex,
        //            "Error al agregar estudiante");
        //    }
        //}
        private async Task CargarDatosAsync()
        {
            Estudiantes = await _service.ObtenerTodosAsync();

            // Filtro por nombre
            if (!string.IsNullOrWhiteSpace(FiltroNombre))
            {
                Estudiantes = Estudiantes
                    .Where(e => e.Nombre.Contains(
                        FiltroNombre,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Edad mínima
            if (EdadMinima.HasValue)
            {
                Estudiantes = Estudiantes
                    .Where(e => e.Edad >= EdadMinima.Value)
                    .ToList();
            }

            // Edad máxima
            if (EdadMaxima.HasValue)
            {
                Estudiantes = Estudiantes
                    .Where(e => e.Edad <= EdadMaxima.Value)
                    .ToList();
            }

            // Categoría
            if (!string.IsNullOrEmpty(CategoriaFiltro))
            {
                Estudiantes = Estudiantes
                    .Where(e =>
                        e.ObtenerCategoria() == CategoriaFiltro)
                    .ToList();
            }

            // Estado
            if (!string.IsNullOrEmpty(EstadoFiltro))
            {
                bool aprobado =
                    EstadoFiltro == "Aprobado";

                Estudiantes = Estudiantes
                    .Where(e =>
                        e.EstaAprobado() == aprobado)
                    .ToList();
            }

            Estadisticas =
                await _service.ObtenerEstadisticasAsync();
        }

    }
}