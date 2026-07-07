using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Models;
using Test.Mid2.Enums;

namespace Test.Mid2.Models
{
    public class EmployeeSalary
    {
        public Employee Employee { get; init; } = null!;

        public decimal Basic { get; init; }

        public decimal? DearnessAllowance { get; init; }

        public decimal? HouseRentAllowance { get; init; }

        public decimal? Bonus { get; init; }

        public string Currency { get; init; } = "INR";

        public SalaryFrequency Frequency { get; init; } = SalaryFrequency.Monthly;

        public DateOnly EffectiveFrom { get; init; }

        public DateOnly? EffectiveTo { get; init; }
    }
}
