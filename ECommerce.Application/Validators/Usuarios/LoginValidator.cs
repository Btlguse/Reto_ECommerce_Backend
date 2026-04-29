using FluentValidation;
using ECommerce.Application.DTOs.Usuarios;

namespace ECommerce.Application.Validators.Usuarios;

/// <summary>
/// Validador para LoginDto
/// </summary>
public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.NombreUsuario)
            .NotEmpty().WithMessage("El nombre de usuario es requerido.")
            .NotNull().WithMessage("El nombre de usuario no puede ser nulo.")
            .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres.")
            .MaximumLength(50).WithMessage("El nombre de usuario no puede exceder 50 caracteres.");

        RuleFor(x => x.Clave)
            .NotEmpty().WithMessage("La contraseña es requerida.")
            .NotNull().WithMessage("La contraseña no puede ser nula.")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.")
            .MaximumLength(100).WithMessage("La contraseña no puede exceder 100 caracteres.");
    }
}
