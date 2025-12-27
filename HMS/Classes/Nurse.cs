using HMS.Abstarcts;

namespace HMS.Classes
{
    public class Nurse: Staff
    {
        public int ShiftCount { get; set; }

        public Nurse(int id, string name, decimal basicSalary, int shiftCount)
            : base(id, name, basicSalary)
        {
            ShiftCount = shiftCount;
        }

        public override decimal CalculateSalary()
        {
            decimal result;
            result = BasicSalary + (ShiftCount * 30);
            return result;
        }
    }
}
