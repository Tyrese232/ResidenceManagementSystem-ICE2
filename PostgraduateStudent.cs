using System;

namespace ResidenceManagementSystem
{
    public class PostgraduateStudent : StudentResident
    {
        public double ResearchFee { get; set; }

        public PostgraduateStudent(string id, string name, string gen, string res, double fee, double research)
            : base(id, name, gen, res, fee)
        {
            ResearchFee = research;
        }

        public override double CalculateMonthlyFee()
        {
            return BaseFee + ResearchFee;
        }
    }
}