using HMS.Abstarcts;

namespace HMS.Classes
{
    public class Doctor : Staff
    {
        public int OnCallHours { get; set; }

        public Doctor(int id, string name, decimal basicSalary, int onCallHours)
            : base(id, name, basicSalary)
        {
            OnCallHours = onCallHours;
        }

        public override decimal CalculateSalary()
        {
            decimal result;
            result = BasicSalary + (OnCallHours * 50);
            return result;
        }

        public decimal CalculateSalary(decimal extraBounas)
        {
            decimal result;
            result = CalculateSalary() + extraBounas;
            return result;
        }

        public string GetDetails()
        {
            return $"{base.GetDetails()} {CalculateSalary()}, On-Call Hours: {OnCallHours}";
        }
    }
}
