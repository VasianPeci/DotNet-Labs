using Microsoft.Data.SqlClient;

Console.WriteLine($"Runtime version: {Environment.Version}");

string connectionString = @"Server=.\SQLEXPRESS01;Database=StudentDB;Integrated Security=True;TrustServerCertificate=True;";

using SqlConnection connection = new(connectionString);

connection.Open();

using SqlCommand command = new(
    "SELECT COUNT(*) FROM Studentet",
    connection
);

Console.WriteLine($"Numri i studenteve: {command.ExecuteScalar()}");