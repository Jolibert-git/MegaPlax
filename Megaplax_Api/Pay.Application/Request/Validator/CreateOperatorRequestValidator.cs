using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request.Validator
{
    public class CreateOperatorRequestValidator : AbstractValidator<CreateOperatorRequest>
    {
        public CreateOperatorRequestValidator()
        {
            RuleFor(x => x.EmployeeCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        }
    }

}
