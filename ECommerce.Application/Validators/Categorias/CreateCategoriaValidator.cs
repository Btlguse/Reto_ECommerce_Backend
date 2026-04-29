using FluentValidation;
using ECommerce.Application.DTOs.Categorias;

namespace ECommerce.Application.Validators.Categorias;

/// <summary>
/// Validador para CreateCategoriaDto
/// </summary>
public class CreateCategoriaValidator : AbstractValidator<CreateCategoriaDto>
{
    public CreateCategoriaValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la categoría es requerido.")
            .NotNull().WithMessage("El nombre de la categoría no puede ser nulo.")
            .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres.")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres.");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida.")
            .NotNull().WithMessage("La descripción no puede ser nula.")
            .MinimumLength(10).WithMessage("La descripción debe tener al menos 10 caracteres.")
            .MaximumLength(300).WithMessage("La descripción no puede exceder 300 caracteres.");
    }
}
