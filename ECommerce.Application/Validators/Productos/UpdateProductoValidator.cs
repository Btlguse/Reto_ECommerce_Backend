using FluentValidation;
using ECommerce.Application.DTOs.Productos;

namespace ECommerce.Application.Validators.Productos;

/// <summary>
/// Validador para UpdateProductoDto
/// </summary>
public class UpdateProductoValidator : AbstractValidator<UpdateProductoDto>
{
    public UpdateProductoValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del producto es requerido.")
            .NotNull().WithMessage("El nombre del producto no puede ser nulo.")
            .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida.")
            .NotNull().WithMessage("La descripción no puede ser nula.")
            .MinimumLength(10).WithMessage("La descripción debe tener al menos 10 caracteres.")
            .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres.");

        RuleFor(x => x.Precio)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.")
            .PrecisionScale(12, 2, true).WithMessage("El precio no puede tener más de 12 dígitos y 2 decimales.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo.")
            .LessThanOrEqualTo(999999).WithMessage("El stock no puede exceder 999999 unidades.");

        RuleFor(x => x.IdCategoria)
            .GreaterThan(0).WithMessage("El ID de la categoría debe ser mayor a 0.");

        RuleFor(x => x.CodigoSku)
            .NotEmpty().WithMessage("El código SKU es requerido.")
            .NotNull().WithMessage("El código SKU no puede ser nulo.")
            .MinimumLength(3).WithMessage("El código SKU debe tener al menos 3 caracteres.")
            .MaximumLength(50).WithMessage("El código SKU no puede exceder 50 caracteres.")
            .Matches(@"^[A-Z0-9-]+$").WithMessage("El código SKU solo puede contener letras mayúsculas, números y guiones.");

        RuleFor(x => x.EsActivo)
            .NotNull().WithMessage("El estado del producto no puede ser nulo.");
    }
}
