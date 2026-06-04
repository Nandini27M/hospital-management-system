public class Doctor : Person
{
    public string Department { get; set; }

    public Doctor(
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
            $"Doctor {Name} is treating patients.");
    }
}