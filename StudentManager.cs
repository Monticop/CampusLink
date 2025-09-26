using System;
using System.Collections.Generic;
using System.Linq; // Needed for Where, Select, OrderBy, etc.

public class StudentManager : IManageStudents<Student>
{
    // Private field to hold all student records (in-memory)
    private readonly List<Student> _studentRoster = new List<Student>();
    // Optional: Counter for simple sequential IDs. 
    // private int _nextId = 1000; 

    // Helper method to generate unique IDs using GUIDs
    private string GenerateUniqueId()
    {
        // Use a short, unique identifier for readability
        return Guid.NewGuid().ToString().Substring(0, 8).ToUpper(); 
    }

    // --- IManageStudents Implementation ---

    // 1. Student Registration (Add)
    public void Add(Student student)
    {
        // For the full application, we'll create the ID inside the UI input, 
        // but for a clean manager, let's ensure the ID is set.
        if (string.IsNullOrEmpty(student.StudentID))
        {
            // Set the unique ID if it's not already set
            var uniqueId = GenerateUniqueId(); 
            // In a real scenario, you'd use a factory or a method to create the Student 
            // object with the ID already assigned. For this structure, we'll rely on 
            // the UI to pass a Student object *with* the ID.
            // For simplicity and adherence to the interface, we'll assume the 
            // 'Student' object passed already has its ID or we're adding logic here.
            // Since the Student class has a private set on StudentID, this is tricky. 
            // Let's adjust: We'll take *all* details in Add, create the object here, and return the new ID.
            // HOWEVER, to stick to the interface contract IManageStudents<T>.Add(T item), 
            // let's assume a student object is fully formed *before* calling Add.
            // The UI layer will handle ID generation then.
        }
        _studentRoster.Add(student);
    }

    // 2. View Student Roster (List)
    public List<Student> List()
    {
        return _studentRoster;
    }

    // 3. Edit Student Details (Edit)
    public bool Edit(Student updatedStudent)
    {
        var existingStudent = GetById(updatedStudent.StudentID);
        if (existingStudent == null)
        {
            return false; // Student ID not found
        }

        // Update the properties of the existing object (Encapsulation allows this)
        existingStudent.Name = updatedStudent.Name;
        existingStudent.Gender = updatedStudent.Gender;
        existingStudent.Age = updatedStudent.Age;
        return true;
    }

    // 4. Delete Student Record (Delete)
    public bool Delete(string studentId)
    {
        var studentToRemove = GetById(studentId);
        if (studentToRemove == null)
        {
            return false; // Student ID not found
        }

        _studentRoster.Remove(studentToRemove);
        return true;
    }

    // Helper method (Part of the interface)
    public Student GetById(string studentId)
    {
        // Linq: Find the first student matching the ID or return null
        return _studentRoster.FirstOrDefault(s => s.StudentID.Equals(studentId, StringComparison.OrdinalIgnoreCase));
    }
}