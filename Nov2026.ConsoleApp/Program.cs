using Microsoft.Data.SqlClient;
using System.Data;

// Ctrl + /

Console.WriteLine("Hello, World!");

SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
sqlConnectionStringBuilder.DataSource = "."; // Server Name
sqlConnectionStringBuilder.InitialCatalog = "Nov2026Db"; // Database Name
sqlConnectionStringBuilder.UserID = "sa"; // User ID
sqlConnectionStringBuilder.Password = "sasa@123"; // Password
sqlConnectionStringBuilder.TrustServerCertificate = true;

SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
connection.Open();

// Query, Execute

#region Read

//SqlCommand cmd = new SqlCommand("select * from TblStudent", connection);
//SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
//DataTable dt = new DataTable();
//sqlDataAdapter.Fill(dt); // execute the query and fill the DataTable with the results

#endregion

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
int result = cmd.ExecuteNonQuery(); // execute the query
//string message = "";
//if(result > 0)
//{
//    message = "Data inserted successfully.";
//}
//else
//{
//    message = "Data insertion failed.";
//}
string message = result > 0 ? "Data inserted successfully." : "Data insertion failed.";
Console.WriteLine(message);

connection.Close();

Console.Write("Press any key to exit...");
Console.ReadKey();

// Client (CLI - Console App) => Server (Db)

// CRUD
// Create
// Read
// Update
// Delete