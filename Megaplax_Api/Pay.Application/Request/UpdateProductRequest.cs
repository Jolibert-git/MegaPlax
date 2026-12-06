using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Request
{
    public class UpdateProductRequest
    {
        public string ProductCode { get; set; } = null!;

        public string ProductName { get; set; } = null!;

        public string? Description { get; set; }

        public decimal? AverageRollWeightLb { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
