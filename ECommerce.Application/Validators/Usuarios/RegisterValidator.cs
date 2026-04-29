using FluentValidation;
using ECommerce.Application.DTOs.Usuarios;

namespace ECommerce.Application.Validators.Usuarios;

/// <summary>
/// Validador para RegisterDto
/// </summary>
public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.NombreUsuario)
            .NotEmpty().WithMessage("El nombre de usuario es requerido.")
            .NotNull().WithMessage("El nombre de usuario no puede ser nulo.")
            .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres.")
            .MaximumLength(50).WithMessage("El nombre de usuario no puede exceder 50 caracteres.")
            .Matches(@"^[a-zA-Z0-9_-]+$").WithMessage("El nombre de usuario solo puede contener letras, números, guiones y guiones bajos.");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("El correo es requerido.")
            .NotNull().WithMessage("El correo no puede ser nulo.")
            .EmailAddress().WithMessage("El correo debe ser una dirección de correo válida.")
            .MaximumLength(100).WithMessage("El correo no puede exceder 100 caracteres.");

        RuleFor(x => x.Clave)
            .NotEmpty().WithMessage("La contraseña es requerida.")
            .NotNull().WithMessage("La contraseña no puede ser nula.")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.")
            .MaximumLength(100).WithMessage("La contraseña no puede exceder 100 caracteres.");

        RuleFor(x => x.ConfirmarClave)
            .NotEmpty().WithMessage("La confirmación de contraseña es requerida.")
            .Equal(x => x.Clave).WithMessage("Las contraseñas no coinciden.");

        RuleFor(x => x.IdRol)
            .GreaterThan(0).When(x => x.IdRol.HasValue).WithMessage("El ID del rol debe ser mayor a 0.");
    }
}
