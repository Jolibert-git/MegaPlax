using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request.Validator
{
    public class CreateCuttingMachineRequestValidator : AbstractValidator<CreateCuttingMachineRequest>
    {
        public CreateCuttingMachineRequestValidator()
        {
            RuleFor(x => x.MachineCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.MachineName).NotEmpty().MaximumLength(100);
        }
    }
}
