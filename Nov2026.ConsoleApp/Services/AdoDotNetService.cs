using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nov2026.ConsoleApp.Services;

internal class AdoDotNetService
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
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();

        SqlCommand cmd = new SqlCommand("select * from TblStudent", connection);
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        sqlDataAdapter.Fill(dt); // execute the query and fill the DataTable with the results

        connection.Close();

        // DataSet
        // DataTable
        // DataRow
        // DataColumn

        int rowNo = 0;
        foreach (DataRow dr in dt.Rows)
        {
            //rowNo++;
            Console.WriteLine("Student Name: " + (++rowNo) + ". " + dr["StudentName"]);
        }
    }

    public void Create()
    {
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();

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
        SqlCommand cmd = new SqlCommand(query, connection);
        int result = cmd.ExecuteNonQuery();
        string message = result > 0 ? "Data inserted successfully." : "Data insertion failed.";
        Console.WriteLine(message);

        connection.Close();
    }

    public void Edit()
    {
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();

        connection.Close();
    }

    public void Update()
    {
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();

        connection.Close();
    }

    public void Delete()
    {
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();

        connection.Close();
    }
}
