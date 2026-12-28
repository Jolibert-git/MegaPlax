using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request.Validator
{
    internal class CreateEmployeeRequestValidator : AbstractValidator<CreateEmployeeRequest>
    {
        public CreateEmployeeRequestValidator()
        {
            RuleFor(r => r.EmployeeCode).NotEmpty().MaximumLength(20)
                .Matches("^[A-Za-z0-9._-]+$").WithMessage("El código solo admite letras, números, punto, guion y guion bajo.");
            RuleFor(r => r.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(r => r.LastName).NotEmpty().MaximumLength(100);
        }
    }
}
