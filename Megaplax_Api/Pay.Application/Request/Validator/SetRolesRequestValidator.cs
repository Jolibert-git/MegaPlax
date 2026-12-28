using FluentValidation;
using Pay.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request.Validator
{
    public class SetRolesRequestValidator : AbstractValidator<SetRolesRequest>
    {
        public SetRolesRequestValidator()
        {
            RuleFor(r => r.Roles).NotEmpty();
            RuleForEach(r => r.Roles).Must(r => AppRoles.All.Contains(r)).WithMessage("Rol no válido: {PropertyValue}.");
        }
    }
}
