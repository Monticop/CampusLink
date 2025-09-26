using System.Collections.Generic;

public interface IManageStudents<T>
{
    // Add: T is the type being added (e.g., Student)
    void Add(T item); 

    // Edit: T is the updated item
    bool Edit(T item); 

    // Delete: We'll delete by ID, so T is an identifier (e.g., string/int)
    bool Delete(string studentId); 
    
    // List: Returns all items
    List<T> List();

    // Optional: A helper method to find a student by ID
    T GetById(string studentId); 
}