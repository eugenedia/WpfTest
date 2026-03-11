using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ApiForDatabase.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CallDatabaseController : Controller
    {
        [HttpGet("OpenConnection")]
        public void OpenConnection()
        {
            string connectionString = "Data Source=eugenepc\\sql;Initial Catalog=Test;Integrated Security=True;Encrypt=False";
            ConnectionInfo.connection = new SqlConnection(connectionString);
            ConnectionInfo.connection.Open();
        }


        [HttpGet("CloseConnection")]
        public void CloseConnection()
        {
            ConnectionInfo.connection?.Dispose();
        }



        [HttpGet("GetSqlVersion")]
        public async Task<string?> GetSqlVersion()
        {
            string queryString = "SELECT @@VERSION";

            SqlCommand command = new SqlCommand(queryString, ConnectionInfo.connection);

            var answer = (string?) await command.ExecuteScalarAsync();
            return answer;
        }
    }
}
