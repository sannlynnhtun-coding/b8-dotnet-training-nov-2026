using Nov2026.ConsoleApp.Services;
using Nov2026.ConsoleApp;
using Nov2026.ConsoleApp.Dtos;

KbzPayWallet wallet = new("09980736056", 10000);
wallet.Withdraw(1000); // 9000
wallet.Deposit(10000); // 19000

Console.ReadLine();

Company company = new();
company.Information();

Staff staff = new();
string value = staff.DoWork();

Product product = new(); // object create / instance
product.ProductId = 1;
product.ProductName = "apple";
product.Price = 6000;
product.Quantity = 10;
product.SetCreatedDateTime(DateTime.Now);

Product product2 = new(2, "mango", 8000, 30);
product.ProductName = "mango";

string fruit = "apple";
for (int i = 1; i <= 100; i++)
{
    if (i == 9)
    {
        fruit = "banana";
        //break;
    }
    if (fruit == "banana")
    {
        Console.WriteLine(fruit + i.ToString());
        continue;
    }
    if (i == 100)
    {
        goto exit;
    }
    Console.WriteLine(fruit + i.ToString());
}
exit: // exist

login:
Console.Write("Enter your name: ");
string name = Console.ReadLine()!;

Console.Write("Enter your password: ");
string password = Console.ReadLine()!;

Console.Write("Save username? (y/n): ");
string isSaveInput = Console.ReadLine()!;
bool isSave = isSaveInput.ToLower() == "y";

StudentService studentService = new StudentService();
//bool isSuccess = studentService.Login(name, password);
//bool isSuccess = studentService.Login(name, password, isSave);
//bool isSuccess = studentService.Login(password: password, isSave: isSave, username: ref name);
string outputUsername = "";
bool isSuccess = studentService.Login(name, password, ref outputUsername, isSave);

if (!isSuccess)
{
    goto login;
}

home:
Console.WriteLine("1. View Profile");
Console.WriteLine("2. Edit Profile");
Console.WriteLine("3. Logout");

Console.Write("Enter your choice: ");
string choice = Console.ReadLine()!;
switch (choice)
{
    case "1":
        Console.WriteLine("View Profile selected.");
        break;
    case "2":
        Console.WriteLine("Edit Profile selected.");
        break;
    case "3":
        Console.WriteLine("Logout selected.");
        goto login;
    //break;
    default:
        Console.WriteLine("Invalid choice.");
        goto home;
}

//Console.Write("Press any key to continue...");
Console.ReadLine();

public class Product // CompanyOne
{
    public int ProductId; // read/write
    public string ProductName;
    public decimal Price;
    public int Quantity;
    private DateTime CreatedDateTime;

    protected void SpecialMethod()
    {

    }

    // int = 0
    // datetime = 01-01-0001 12:00 AM C# // mssql 01-01-1900 12:00 AM // null
    // decimal = 0
    // long = 0
    // bool = false

    public Product() // special method
    {
        ProductName = "no name";
    }

    public Product(int productId, string productName, decimal price, int quantity) // special method
    {
        this.ProductId = productId;
        ProductName = productName;
        Price = price;
        Quantity = quantity;
    }

    public void SetCreatedDateTime(DateTime createdDateTime)
    {
        CreatedDateTime = createdDateTime;
    }
}

internal class Company
{
    protected string Authorize()
    {
        return "Success";
    }

    public void Information()
    {

    }
}

internal class Staff : Company
{
    public string DoWork()
    {
        return Authorize();
    }
}

public class KbzPayWallet
{
    private decimal balance; // field
    public decimal Balance   // property
    {
        get { return balance; }
        set
        {
            // before - 10000 // Hein Htet
            System.Console.WriteLine("Before balance: " + balance);
            balance = value; // Mg Mg
            // after - 9000
            System.Console.WriteLine("After balance: " + balance);
        }
    }

    public string MobileNo { get; set; }

    public KbzPayWallet(string mobileNo, decimal balance)
    {
        this.MobileNo = mobileNo;
        this.balance = balance;
    }

    public void Withdraw(decimal amount)
    {
        Balance -= amount;
    }

    public void Deposit(decimal amount)
    {
        Balance += amount;
    }
}

// DTO - Data Transfer Object