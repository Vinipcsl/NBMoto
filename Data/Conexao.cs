using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace OficinaMotos.Data
{
    public class Conexao
    {
        private static readonly string _connectionString = ConfigurationManager.ConnectionStrings["OficinaDB"].ConnectionString;

        public static SqlConnection Criar()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
