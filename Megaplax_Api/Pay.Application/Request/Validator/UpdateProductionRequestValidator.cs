using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request.Validator
{
    public class UpdateProductionRequestValidator : AbstractValidator<UpdateProductionRequest>
    {
        public UpdateProductionRequestValidator()
        {
            RuleFor(x => x.OperatorId).GreaterThan(0);
            RuleFor(x => x.CuttingMachineId).GreaterThan(0);
            RuleFor(x => x.ProductId).GreaterThan(0);

            RuleFor(x => x.ProductionDate)
                .NotEqual(default(DateOnly)).WithMessage("ProductionDate es requerida.")
                .Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("ProductionDate no puede ser una fecha futura.");

            RuleFor(x => x.ShiftCode).MaximumLength(10);

            RuleFor(x => x.PlannedRolls).GreaterThanOrEqualTo(0);
            RuleFor(x => x.ActualRolls).GreaterThanOrEqualTo(0);

            RuleFor(x => x.EndTime)
                .GreaterThan(x => x.StartTime)
                .When(x => x.StartTime.HasValue && x.EndTime.HasValue)
                .WithMessage("EndTime debe ser mayor que StartTime.");

            RuleFor(x => x.Notes).MaximumLength(500);
        }
    }
}
