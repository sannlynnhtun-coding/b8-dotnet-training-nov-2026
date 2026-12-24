namespace Nov2026.ConsoleApp.Services;

public class StudentService
{
    // Ctrl + R, R
    public bool Login(string username, string password, ref string outputUsername, bool isSave = false)
    {
        System.Console.WriteLine("Hello from test method.");
        Console.WriteLine("I just got executed!");
        Console.WriteLine($"Username is {username}");

        if (username == "mgmg" && password == "mgmg@123")
        {
            if (isSave)
            {
                Console.WriteLine("Username saved.");
            }
            Console.WriteLine("Login successful!");

            outputUsername = username.ToUpper();
            return true;
        }
        else
        {
            Console.WriteLine("Invalid credentials.");
            return false;
        }
    }
}
