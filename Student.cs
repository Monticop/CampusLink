public class Student : Person
{
    // Unique identifier for the student
    public string StudentID { get; private set; } 
    // Private setter ensures it can only be set during creation

    // Constructor chains to the base class constructor
    public Student(string studentID, string name, string gender, int age) 
        : base(name, gender, age)
    {
        StudentID = studentID;
    }

    // A clean way to display student information
    public override string ToString()
    {
        return $"ID: {StudentID,-10} | Name: {Name,-20} | Gender: {Gender,-8} | Age: {Age}";
    }
}