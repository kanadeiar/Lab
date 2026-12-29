using Microsoft.Data.SqlClient;
using System.Data;

namespace ConsoleAppTestDatabase;

public class DatabaseLab
{
    public static async Task ReadAllTableFromDatabaseSample()
    {
        string connectionString = "Data Source = ASUTP\\SQLEXPRESS; Database = Sample; Integrated Security = True; Trust Server Certificate = True;";

        using var connection = new SqlConnection(connectionString);

        try
        {
            // Открываем подключение
            await connection.OpenAsync();
            Console.WriteLine("Подключение открыто");

            var sql = "SELECT id, name, age FROM Table_1 ORDER BY id";
            using var command = new SqlCommand(sql, connection);
            var reader = await command.ExecuteReaderAsync();

            if (reader.HasRows) // если есть данные
            {
                string columnName1 = reader.GetName(0);
                string columnName2 = reader.GetName(1);
                string columnName3 = reader.GetName(2);

                Console.WriteLine($"{columnName1}\t{columnName2}\t{columnName3}");

                while (await reader.ReadAsync())
                {
                    object id = reader.GetValue(0);
                    object name = reader.GetValue(1);
                    object age = reader.GetValue(2);

                    Console.WriteLine($"{id} \t{name} \t{age}");
                }
            }

            await reader.CloseAsync();

        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            // если подключение открыто
            if (connection.State == ConnectionState.Open)
            {
                // закрываем подключение
                await connection.CloseAsync();
                Console.WriteLine("Подключение закрыто...");
            }
        }
    }

    public static async Task InsertOnesValuesSample()
    {
        string connectionString = "Data Source = ASUTP\\SQLEXPRESS; Database = Sample; Integrated Security = True; Trust Server Certificate = True;";

        using var connection = new SqlConnection(connectionString);

        try
        {
            // Открываем подключение
            await connection.OpenAsync();
            Console.WriteLine("Подключение открыто");

            var sql = "INSERT INTO Table_1 (name, age) VALUES (@name, @age)";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@name", "and");
            command.Parameters.AddWithValue("@age", 111);

            var result = await command.ExecuteNonQueryAsync();

            Console.WriteLine($"Вставлено: {result} записей");
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            // если подключение открыто
            if (connection.State == ConnectionState.Open)
            {
                // закрываем подключение
                await connection.CloseAsync();
                Console.WriteLine("Подключение закрыто...");
            }
        }
    }

    public static async Task CountValuesSample() 
    {
        string connectionString = "Data Source = ASUTP\\SQLEXPRESS; Database = Sample; Integrated Security = True; Trust Server Certificate = True;";

        using var connection = new SqlConnection(connectionString);

        try
        {
            // Открываем подключение
            await connection.OpenAsync();
            Console.WriteLine("Подключение открыто");

            var sql = "SELECT Count(*) FROM Table_1";

            using var command = new SqlCommand(sql, connection);

            var count = await command.ExecuteScalarAsync();

            Console.WriteLine($"В таблице {count} значений");
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);            
        }
        finally
        {
            // если подключение открыто
            if (connection.State == ConnectionState.Open)
            {
                // закрываем подключение
                await connection.CloseAsync();
                Console.WriteLine("Подключение закрыто...");
            }
        }
    }

    public static async Task DeleteOneValueSample()
    {
        string connectionString = "Data Source = ASUTP\\SQLEXPRESS; Database = Sample; Integrated Security = True; Trust Server Certificate = True;";

        using var connection = new SqlConnection(connectionString);

        try
        {
            // Открываем подключение
            await connection.OpenAsync();
            Console.WriteLine("Подключение открыто");

            var sql = "DELETE FROM Table_1 WHERE name = @name";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@name", "and");

            var result = await command.ExecuteNonQueryAsync();

            Console.WriteLine($"Удалено: {result} записей");
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            // если подключение открыто
            if (connection.State == ConnectionState.Open)
            {
                // закрываем подключение
                await connection.CloseAsync();
                Console.WriteLine("Подключение закрыто...");
            }
        }
    }
}
