using GestionEstudiantes1.Models;
using GestionEstudiantes1.Infrastructure;
using GestionEstudiantes1.Repositories;
using GestionEstudiantes1.Services;
using GestionEstudiantes1.Validators;

namespace GestionEstudiantes1.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddEstudiantesModule(
            this IServiceCollection services)
        {
            services.AddScoped(typeof(JsonFileService<>));

            services.AddScoped<
                IEstudianteRepository,
                EstudianteRepository>();

            services.AddScoped<EstudianteService>();

            services.AddScoped<
                IValidator<Estudiante>,
                EstudianteValidator>();

            return services;
        }
    }
}