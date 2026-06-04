public class Nurse : Person
{
    public string Department { get; set; }

    public Nurse(
        int id,
        string name,
        string department)
        : base(id, name)
    {
        Department = department;
    }

    public override void PerformDuty()
    {
        Console.WriteLine(
            $"Nurse {Name} is assisting doctors.");
    }
}