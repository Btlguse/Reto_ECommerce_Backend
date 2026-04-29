using FluentValidation;
using ECommerce.Application.DTOs.Ordenes;

namespace ECommerce.Application.Validators.Ordenes;

/// <summary>
/// Validador para CreateOrdenDto
/// </summary>
public class CreateOrdenValidator : AbstractValidator<CreateOrdenDto>
{
    public CreateOrdenValidator()
    {
        RuleFor(x => x.IdCarrito)
            .GreaterThan(0).WithMessage("El ID del carrito debe ser mayor a 0.");
    }
}
