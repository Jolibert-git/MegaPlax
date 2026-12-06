using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request.Validator
{
    public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
    {
        public UpdateProductRequestValidator()
        {
            RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(30);
            RuleFor(x => x.ProductName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Description).MaximumLength(500);

        }
    }
}
