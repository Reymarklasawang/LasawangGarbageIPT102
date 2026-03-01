using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Framework.Data
{
    public class AppDbContext
    {
        private readonly string _connection;

        public AppDbContext(IConfiguration configuration)
        {
            _connection =
                configuration.GetConnectionString("DefaultConnection");
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_connection);
    }
}
