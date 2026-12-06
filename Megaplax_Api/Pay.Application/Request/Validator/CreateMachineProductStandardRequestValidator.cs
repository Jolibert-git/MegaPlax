using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request.Validator
{
    public class CreateMachineProductStandardRequestValidator : AbstractValidator<CreateMachineProductStandardRequest>
    {
        public CreateMachineProductStandardRequestValidator()
        {
            RuleFor(x => x.CuttingMachineId).GreaterThan(0);
            RuleFor(x => x.ProductId).GreaterThan(0);
            RuleFor(x => x.StandardPoundsPerHour).GreaterThan(0);
            RuleFor(x => x.StandardPoundsPerHour).Must(value => decimal.Round(value, 2) == value);
        }
    }
}
