using System.ComponentModel.DataAnnotations;

namespace GestionEstudiantes1.Validators
{
    public interface IValidator<T>
    {
        ValidationResult Validate(T entity);

        bool IsValid(T entity);
    }
}