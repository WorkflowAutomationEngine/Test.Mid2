using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Models;
using Test.Mid2.Enums;

namespace Test.Mid2.Models
{
    public class EmployeeSalary
    {
        public Employee Employee { get; set; } = null!;

        public decimal Basic { get; set; }

        public decimal? DearnessAllowance { get; set; }

        public decimal? HouseRentAllowance { get; set; }

        public decimal? Bonus { get; set; }

        public string Currency { get; set; } = "INR";

        public SalaryFrequency Frequency { get; set; } = SalaryFrequency.Monthly;

        public DateOnly EffectiveFrom { get; set; }

        public DateOnly? EffectiveTo { get; set; }
    }
}
