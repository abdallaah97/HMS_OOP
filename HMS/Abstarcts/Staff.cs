namespace HMS.Abstarcts
{
    public abstract class Staff
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal BasicSalary { get; set; }

        public Staff(int id, string name, decimal basicSalary)
        {
            Id = id;
            Name = name;
            BasicSalary = basicSalary;
        }

        public string GetDetails()
        {
            return $"ID: {Id}, Name: {Name}, Basic Salary: ";
        }

        public abstract decimal CalculateSalary();
    }
}
