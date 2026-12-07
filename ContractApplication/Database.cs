
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
using SqlKata;
using SqlKata.Execution;
using SqlKata.Compilers;

namespace ContractApplication
{
    public class Database
    {
        private static readonly Database instance = new Database();
        public static Database Instance { get => instance; }

        private readonly string _connectionString;
        private readonly MySqlCompiler _compiler = new MySqlCompiler();

        private Database()
        {
            _connectionString = new MySqlConnectionStringBuilder
            {
                Server = Environment.GetEnvironmentVariable("SOPIMUS_DB_SERVER") ?? "localhost",
                Port = uint.TryParse(Environment.GetEnvironmentVariable("SOPIMUS_DB_PORT"), out var port) ? port : 3306,
                UserID = Environment.GetEnvironmentVariable("SOPIMUS_DB_USER") ?? "root",
                Password = Environment.GetEnvironmentVariable("SOPIMUS_DB_PASSWORD") ?? "",
                Database = "sopimus_db",
            }.ConnectionString;
        }

        public QueryFactory Create() =>
            new QueryFactory(new MySqlConnection(_connectionString), _compiler);

        public Query Query(string table) => Create().Query(table);
    }
}
