using System;

namespace ResidenceManagementSystem
{
    public class StudentResident
    {
        private string studentNumber;
        private string fullName;
        private string gender;
        private string residenceName;
        private double baseFee;

        public string StudentNumber { get => studentNumber; set => studentNumber = value; }
        public string FullName { get => fullName; set => fullName = value; }
        public string Gender { get => gender; set => gender = value; }
        public string ResidenceName { get => residenceName; set => residenceName = value; }
        public double BaseFee
        {
            get => baseFee;
            set
            {
                if (value < 0) throw new ArgumentException("Base fee cannot be negative.");
                baseFee = value;
            }
        }

        public StudentResident() { }

        public StudentResident(string id, string name, string gen, string res, double fee)
        {
            StudentNumber = id;
            FullName = name;
            Gender = gen;
            ResidenceName = res;
            BaseFee = fee;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Student Number: {StudentNumber}");
            Console.WriteLine($"Full Name: {FullName}");
            Console.WriteLine($"Gender: {Gender}");
            Console.WriteLine($"Residence: {ResidenceName}");
        }

        public void DisplayInfo(string heading)
        {
            Console.WriteLine($"\n===== {heading} =====");
            DisplayInfo();
        }

        public virtual double CalculateMonthlyFee()
        {
            return BaseFee;
        }
    }
}