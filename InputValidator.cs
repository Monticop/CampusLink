public static class InputValidator
{
    // Helper to read and validate Age (must be numeric)
    public static int ReadAge()
    {
        int age;
        while (true)
        {
            Console.Write("Enter Age (18-99): ");
            var input = Console.ReadLine();
            if (int.TryParse(input, out age) && age >= 18 && age <= 99)
            {
                return age;
            }
            Console.WriteLine("🛑 Invalid input. Age must be a number between 18 and 99.");
        }
    }

    // Helper to read and validate Gender (must be Male or Female)
    public static string ReadGender()
    {
        while (true)
        {
            Console.Write("Enter Gender (Male/Female): ");
            var gender = Console.ReadLine()?.Trim();
            if (gender != null && (gender.Equals("Male", StringComparison.OrdinalIgnoreCase) || gender.Equals("Female", StringComparison.OrdinalIgnoreCase)))
            {
                // Return consistent casing
                return char.ToUpper(gender[0]) + gender.Substring(1).ToLower();
            }
            Console.WriteLine("🛑 Invalid input. Gender must be 'Male' or 'Female'.");
        }
    }

    // Helper for auto-generating Student ID
    public static string GenerateNewId()
    {
        return Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
    }
}