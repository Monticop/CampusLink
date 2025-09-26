using System;
using System.Collections.Generic;
using System.Linq; // For sorting

public class Program
{
    // Instance of the StudentManager to handle all business logic
    private static readonly StudentManager manager = new StudentManager(); 

    public static void Main(string[] args)
    {
        Console.WriteLine("--- CampusLink Student Management System ---");
        // Pre-populate for testing
        manager.Add(new Student(InputValidator.GenerateNewId(), "Atwine Alice", "Female", 20));
        manager.Add(new Student(InputValidator.GenerateNewId(), "Bwogi Ben", "Male", 22));

        bool isRunning = true;
        while (isRunning)
        {
            DisplayMenu();
            Console.Write("Enter your choice: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RegisterStudent();
                    break;
                case "2":
                    ViewStudentRoster();
                    break;
                case "3":
                    EditStudentDetails();
                    break;
                case "4":
                    DeleteStudentRecord();
                    break;
                case "5":
                    isRunning = false;
                    Console.WriteLine("\n👋 Exiting CampusLink. Goodbye!");
                    break;
                default:
                    Console.WriteLine("\n⚠️ Invalid choice. Please select an option from 1 to 5.");
                    break;
            }
            if(isRunning)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("\n--- Main Menu ---");
        Console.WriteLine("1. 📝 Student Registration");
        Console.WriteLine("2. 📋 View Student Roster");
        Console.WriteLine("3. ✏️ Edit Student Details");
        Console.WriteLine("4. 🗑️ Delete Student Record");
        Console.WriteLine("5. 🚪 Exit Application");
        Console.WriteLine("-----------------");
    }
    
    // --- Core Functionality Methods ---

    // 1. Student Registration
    private static void RegisterStudent()
    {
        Console.WriteLine("\n--- Student Registration ---");

        var studentId = InputValidator.GenerateNewId();
        Console.WriteLine($"Generated Student ID: {studentId}");

        Console.Write("Enter Name: ");
        var name = Console.ReadLine();

        // Use helper methods for robust input
        var gender = InputValidator.ReadGender();
        var age = InputValidator.ReadAge();

        var newStudent = new Student(studentId, name, gender, age);
        manager.Add(newStudent);

        Console.WriteLine($"\n✅ Student '{name}' registered successfully with ID: {studentId}");
    }

    // 2. View Student Roster (with Optional Sorting)
    private static void ViewStudentRoster()
    {
        var roster = manager.List();
        if (roster.Count == 0)
        {
            Console.WriteLine("\n😢 The student roster is currently empty.");
            return;
        }
        
        // Optional Advanced Concept: Sorting
        Console.Write("Sort by (1: Name, 2: Age, Any other: None): ");
        var sortChoice = Console.ReadLine();
        IEnumerable<Student> sortedRoster = roster; 

        if (sortChoice == "1")
        {
            sortedRoster = roster.OrderBy(s => s.Name);
            Console.WriteLine("\n📋 Student Roster (Sorted by Name):");
        }
        else if (sortChoice == "2")
        {
            sortedRoster = roster.OrderBy(s => s.Age);
            Console.WriteLine("\n📋 Student Roster (Sorted by Age):");
        }
        else
        {
            Console.WriteLine("\n📋 Student Roster (Unsorted):");
        }

        Console.WriteLine("--------------------------------------------------------------------------------");
        Console.WriteLine("ID         | Name                 | Gender   | Age");
        Console.WriteLine("--------------------------------------------------------------------------------");

        foreach (var student in sortedRoster)
        {
            // Uses the overridden ToString() for clean display
            Console.WriteLine(student.ToString()); 
        }
        Console.WriteLine("--------------------------------------------------------------------------------");
    }

    // 3. Edit Student Details (Error Handling)
    private static void EditStudentDetails()
    {
        Console.WriteLine("\n--- Edit Student Details ---");
        Console.Write("Enter Student ID to edit: ");
        var idToEdit = Console.ReadLine();

        var studentToUpdate = manager.GetById(idToEdit);

        // Error Handling: Check if student exists
        if (studentToUpdate == null)
        {
            Console.WriteLine($"\n❌ Error: Student ID '{idToEdit}' not found.");
            return;
        }

        Console.WriteLine($"\nEditing record for: {studentToUpdate.Name} (ID: {studentToUpdate.StudentID})");

        // Read and update new values (user can leave blank to keep old value)
        Console.Write($"Enter New Name (Current: {studentToUpdate.Name}): ");
        var newName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newName))
        {
            studentToUpdate.Name = newName.Trim();
        }

        Console.WriteLine($"Enter New Gender (Current: {studentToUpdate.Gender}). Enter nothing to keep.");
        var newGenderInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newGenderInput))
        {
             // Re-use validation logic, but we need a slightly different helper or logic
             // to allow the user to keep the old value by pressing Enter.
             // For simplicity, we'll quickly validate here:
             if (newGenderInput.Equals("Male", StringComparison.OrdinalIgnoreCase) || newGenderInput.Equals("Female", StringComparison.OrdinalIgnoreCase))
             {
                 studentToUpdate.Gender = char.ToUpper(newGenderInput[0]) + newGenderInput.Substring(1).ToLower();
             }
             else
             {
                 Console.WriteLine("⚠️ Gender not updated. Must be 'Male' or 'Female'. Keeping old value.");
             }
        }

        Console.WriteLine($"Enter New Age (Current: {studentToUpdate.Age}). Enter nothing to keep.");
        var newAgeInput = Console.ReadLine();
        if (int.TryParse(newAgeInput, out int newAge) && newAge >= 18 && newAge <= 99)
        {
            studentToUpdate.Age = newAge;
        }
        else if (!string.IsNullOrWhiteSpace(newAgeInput))
        {
             Console.WriteLine("⚠️ Age not updated. Must be a number between 18 and 99. Keeping old value.");
        }

        // We use the Edit method for completeness, though in this case 
        // studentToUpdate is a reference to the object in the list, so changes are already reflected.
        // In a real-world app, this would be crucial for updating a database.
        manager.Edit(studentToUpdate); 
        Console.WriteLine("\n✅ Student details updated successfully!");
    }

    // 4. Delete Student Record (Error Handling)
    private static void DeleteStudentRecord()
    {
        Console.WriteLine("\n--- Delete Student Record ---");
        Console.Write("Enter Student ID to delete: ");
        var idToDelete = Console.ReadLine();

        // Error Handling: Check if delete was successful
        if (manager.Delete(idToDelete))
        {
            Console.WriteLine($"\n✅ Student with ID '{idToDelete}' has been successfully deleted.");
        }
        else
        {
            Console.WriteLine($"\n❌ Error: Student ID '{idToDelete}' not found. No record was deleted.");
        }
    }
}