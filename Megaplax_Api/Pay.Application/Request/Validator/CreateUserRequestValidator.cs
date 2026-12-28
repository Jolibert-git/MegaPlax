using FluentValidation;
using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request.Validator
{
    public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(r => r.EmployeeId).GreaterThan(0);
            RuleFor(r => r.Password).MinimumLength(4).WithMessage("La contraseña debe tener al menos 4 caracteres.");
            RuleFor(r => r.Roles).NotEmpty().WithMessage("Asigna al menos un rol.");
            RuleForEach(r => r.Roles).Must(r => AppRoles.All.Contains(r)).WithMessage("Rol no válido: {PropertyValue}.");
        }
    }
}
