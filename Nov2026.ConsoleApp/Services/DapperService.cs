using Dapper;
using Microsoft.Data.SqlClient;
using Nov2026.ConsoleApp.Dtos;
using System.Data;

namespace Nov2026.ConsoleApp.Services;

internal class DapperService
{
    SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
    {
        DataSource = ".",
        InitialCatalog = "Nov2026Db",
        UserID = "sa",
        Password = "sasa@123",
        TrustServerCertificate = true
    };

    public void Read()
    {
        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();

        List<StudentDto> lst = db.Query<StudentDto>("select * from TblStudent").ToList();

        int rowNo = 0;
        foreach (StudentDto student in lst)
        {
            Console.WriteLine("Student Name: " + (++rowNo) + ". " + student.StudentName);
        }

        for (int i = 0; i < lst.Count; i++)
        {
            StudentDto student = lst[i];
            Console.WriteLine("Student Name: " + (++rowNo) + ". " + student.StudentName);
        }
    }

    public void Create()
    {
        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();

        string query = @"INSERT INTO [dbo].[TblStudent]
(
    [StudentName],
    [Address],
    [DateOfBirth],
    [Gender],
    [MobileNo],
    [Email],
    [FatherName],
    [CreatedDateTime],
    [CreatedBy],
    [ModifiedDateTime],
    [ModifiedBy],
    [DeleteFlag]
)
VALUES
(
    N'Mg Aung Kyaw',
    N'No. 125, Bogyoke Road, Kamayut, Yangon',
    '2005-03-15',
    'Male',
    '09123456789',
    'aungkyaw@example.com',
    N'U Kyaw Win',
    GETDATE(),
    'admin',
    NULL,
    NULL,
    0
)";

        int result = db.Execute(query);
        string message = result > 0 ? "Data inserted successfully." : "Data insertion failed.";
        Console.WriteLine(message);
    }

    public void Edit()
    {
        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();

        StudentDto? item = db
            .Query<StudentDto>("select * from TblStudent where StudentId = 1")
            .FirstOrDefault();

        //if(item is null)
        if (item == null)
        {
            Console.WriteLine("Student not found!");
            return;
        }

        Console.WriteLine("Student Name: " + item.StudentName);
    }

    public void Update()
    {

    }

    public void Delete()
    {

    }
}

