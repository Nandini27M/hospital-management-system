public class Patient : Person
{
    private string Disease;

    public Patient(
        int id,
        string name,
        string disease)
        : base(id, name)
    {
        Disease = disease;
    }

    public override void PerformDuty()
    {
        Console.WriteLine(
            $"Patient {Name} is receiving treatment.");
    }
}