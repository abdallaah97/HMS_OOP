using HMS.Abstarcts;
using HMS.Classes;

Staff doctor = new Doctor(1, "Dr. John Smith", 8000m, 20);
Staff nurse = new Nurse(2, "Nurse Jane Doe", 5000m, 15);

Doctor doc = (Doctor)doctor;

Console.WriteLine(doc.CalculateSalary(400m));