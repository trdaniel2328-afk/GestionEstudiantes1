using GestionEstudiantes1.Models;

namespace GestionEstudiantes1.Repositories
{
    public interface IEstudianteRepository
    {
        Task<List<Estudiante>> GetAllAsync();

        Task<Estudiante?> GetByIdAsync(int id);

        Task AddAsync(Estudiante estudiante);

        Task UpdateAsync(Estudiante estudiante);

        Task DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);

        Task<int> CountAsync();
    }
}