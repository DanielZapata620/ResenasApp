using API.Models.DTOs;
using FluentValidation;

namespace API.Validators
{
    public class RegistroUsuarioValidator : AbstractValidator<RegistroUsuarioDTO>
    {
        public RegistroUsuarioValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede tener mas de 100 caracteres.");

            RuleFor(x => x.Apellido)
                .NotEmpty().WithMessage("El apellido es obligatorio.")
                .MaximumLength(100).WithMessage("El apellido no puede tener mas de 100 caracteres.");

            RuleFor(x => x.NombreUsuario)
                .NotEmpty().WithMessage("El nombre de usuario es obligatorio.")
                .MaximumLength(50).WithMessage("El nombre de usuario no puede tener mas de 50 caracteres.");

            RuleFor(x => x.Contrasena)
                .NotEmpty().WithMessage("La contrasena es obligatoria.")
                .MinimumLength(4).WithMessage("La contrasena debe tener minimo 4 caracteres.");
        }
    }
}
