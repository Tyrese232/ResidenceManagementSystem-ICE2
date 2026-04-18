using System;

namespace ResidenceManagementSystem
{
    public class UndergraduateStudent : StudentResident
    {
        public int YearOfStudy { get; set; }
        public double MealPlanFee { get; set; }

        public UndergraduateStudent(string id, string name, string gen, string res, double fee, int year, double meal)
            : base(id, name, gen, res, fee)
        {
            YearOfStudy = year;
            MealPlanFee = meal;
        }

        public override double CalculateMonthlyFee()
        {
            return BaseFee + MealPlanFee;
        }
    }
}