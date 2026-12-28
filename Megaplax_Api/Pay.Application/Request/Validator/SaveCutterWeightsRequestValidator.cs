using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request.Validator
{
    public class SaveCutterWeightsRequestValidator : AbstractValidator<SaveCutterWeightsRequest>
    {
        public SaveCutterWeightsRequestValidator()
        {
            RuleFor(r => r.CuttingMachineId).GreaterThan(0);
            RuleFor(r => r.EmployeeId).GreaterThan(0);
            RuleFor(r => r.Shift).IsInEnum();

            RuleFor(r => r.WeightDate)
                .Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("La fecha no puede ser futura.");

            RuleFor(r => r.Lines)
                .NotEmpty().WithMessage("Debe enviar al menos un producto.");

            RuleForEach(r => r.Lines).SetValidator(new WeightBaleLineRequestValidator());
        }
    }

    public class WeightBaleLineRequestValidator : AbstractValidator<WeightBaleLineRequest>
    {
        public WeightBaleLineRequestValidator()
        {
            RuleFor(l => l.ProductDescription)
                .NotEmpty().WithMessage("La descripción del producto es obligatoria.")
                .MaximumLength(200);

            RuleFor(l => l.StandardWeight)
                .GreaterThan(0).WithMessage("El estándar debe ser mayor que cero.");

            RuleFor(l => l.StartHour).InclusiveBetween(1, 12);

            RuleFor(l => l.EndHour)
                .InclusiveBetween(1, 12)
                .GreaterThanOrEqualTo(l => l.StartHour)
                .WithMessage("La hora final no puede ser menor que la inicial.");

            RuleFor(l => l.Hours)
                .NotEmpty().WithMessage("Cada producto debe tener al menos un peso.");

            RuleForEach(l => l.Hours).ChildRules(h =>
            {
                h.RuleFor(x => x.HourNumber).InclusiveBetween(1, 12);
                h.RuleFor(x => x.Weight).GreaterThan(0);
                h.RuleFor(x => x.BaleNumber).GreaterThan(0).When(x => x.BaleNumber.HasValue);
            });

            RuleFor(l => l.Hours)
                .Must(hs => hs.Select(h => h.HourNumber).Distinct().Count() == hs.Count)
                .WithMessage("Hay horas repetidas en un mismo producto.");

            RuleFor(l => l)
                .Must(l => l.Hours.All(h => h.HourNumber >= l.StartHour && h.HourNumber <= l.EndHour))
                .WithMessage("Todas las horas deben estar dentro del rango de inicio y fin del producto.");
        }
    }
}

