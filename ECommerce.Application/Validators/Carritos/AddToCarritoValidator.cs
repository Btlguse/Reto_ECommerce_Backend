using FluentValidation;
using ECommerce.Application.DTOs.Carritos;

namespace ECommerce.Application.Validators.Carritos;

/// <summary>
/// Validador para AddToCarritoDto
/// </summary>
public class AddToCarritoValidator : AbstractValidator<AddToCarritoDto>
{
    public AddToCarritoValidator()
    {
        RuleFor(x => x.IdProducto)
            .GreaterThan(0).WithMessage("El ID del producto debe ser mayor a 0.");

        RuleFor(x => x.Cantidad)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.")
            .LessThanOrEqualTo(1000).WithMessage("La cantidad no puede exceder 1000 unidades.");
    }
}
