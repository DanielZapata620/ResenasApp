using API.Models.DTOs;
using FluentValidation;

namespace API.Validators
{
    public class LoginValidator : AbstractValidator<LoginDTO>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Usuario)
                .NotEmpty().WithMessage("El usuario es obligatorio.");

            RuleFor(x => x.Contrasena)
                .NotEmpty().WithMessage("La contrasena es obligatoria.");
        }
    }
}
