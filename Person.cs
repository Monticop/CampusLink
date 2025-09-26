public class Person
{
    // Encapsulation: Using properties for controlled access
    public string Name { get; set; }
    public string Gender { get; set; }
    public int Age { get; set; }

    public string Nationality { get; set; }

    // Constructor


    public Person(string name, string gender, int age, string nationality)
    {
        Name = name;
        Gender = gender;
        Age = age;
        Nationality = nationality;
    
    

    }
}