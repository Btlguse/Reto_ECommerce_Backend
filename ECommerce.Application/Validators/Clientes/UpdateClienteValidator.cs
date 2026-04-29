using FluentValidation;
using ECommerce.Application.DTOs.Clientes;

namespace ECommerce.Application.Validators.Clientes;

/// <summary>
/// Validador para UpdateClienteDto
/// </summary>
public class UpdateClienteValidator : AbstractValidator<UpdateClienteDto>
{
    public UpdateClienteValidator()
    {
        RuleFor(x => x.Nombres)
            .NotEmpty().WithMessage("Los nombres son requeridos.")
            .NotNull().WithMessage("Los nombres no pueden ser nulos.")
            .MinimumLength(3).WithMessage("Los nombres deben tener al menos 3 caracteres.")
            .MaximumLength(100).WithMessage("Los nombres no pueden exceder 100 caracteres.");

        RuleFor(x => x.Apellidos)
            .NotEmpty().WithMessage("Los apellidos son requeridos.")
            .NotNull().WithMessage("Los apellidos no pueden ser nulos.")
            .MinimumLength(3).WithMessage("Los apellidos deben tener al menos 3 caracteres.")
            .MaximumLength(100).WithMessage("Los apellidos no pueden exceder 100 caracteres.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es requerido.")
            .NotNull().WithMessage("El teléfono no puede ser nulo.")
            .Matches(@"^\+?[0-9]{7,20}$").WithMessage("El teléfono debe tener entre 7 y 20 dígitos.");

        RuleFor(x => x.Direccion)
            .NotEmpty().WithMessage("La dirección es requerida.")
            .NotNull().WithMessage("La dirección no puede ser nula.")
            .MinimumLength(10).WithMessage("La dirección debe tener al menos 10 caracteres.")
            .MaximumLength(200).WithMessage("La dirección no puede exceder 200 caracteres.");
    }
}
