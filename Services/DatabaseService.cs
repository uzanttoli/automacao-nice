using PyxisNice.Interfaces;
using Microsoft.Data.SqlClient;

public class DatabaseService : IDatabaseService
{
    private static readonly string _connectionString = "Server=MG0000BD2007\\INSTANCE2007;Database=PNC;User Id=app_user_pnc_sistemas;Password=!2020#pnc@008;TrustServerCertificate=True;";
    public async Task ExecuteProcedureAsync(string procedureName, string? parameterKey = null, string? parameterValue = null)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandTimeout = 180;

                    if (parameterValue != null && parameterKey != null)
                    {
                        command.Parameters.AddWithValue(parameterKey, parameterValue);
                    }
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao executar PROCEDURE: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");

            //throw new Exception($"Falha ao executar a procedure {procedureName}", ex);
        }
    }

    public static async Task<string> ExecuteFunctionAsync(string functionName, string? parameterKey = null, string? parameterValue = null)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandType = System.Data.CommandType.Text;

                    if (parameterValue != null && parameterKey != null)
                    {
                        command.CommandText = $"SELECT * FROM {functionName}(@{parameterKey})";
                        command.Parameters.AddWithValue(parameterKey, parameterValue);
                    }
                    else
                    {
                        command.CommandText = $"SELECT {functionName}()";
                    }

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        List<string> results = new List<string>();

                        while (await reader.ReadAsync())
                        {
                            results.Add(reader[0].ToString());
                        }

                        return string.Join("\n", results); // Retorna todas as linhas separadas por quebra de linha
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao executar FUNÇÃO: {ex.Message}");
            return string.Empty;
        }
    }
}