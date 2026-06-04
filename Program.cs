List<Person> people = new List<Person>()
{
    new Doctor(1,"Krishna","Cardiology"),
    new Nurse(2,"Ravi","General"),
    new Patient(3,"Anu","Fever")
};

foreach(var person in people)
{
    person.GetDetails();
    person.PerformDuty();

    Console.WriteLine();
}
