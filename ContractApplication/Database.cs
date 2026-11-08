
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace ContractApplication
{
    public class WhereCondition
    {
        public string Field { get; set; }
        public object Value { get; set; }
        public string Operator { get; set; } = "=";     // =, !=, <, >, LIKE, etc.
        public string? LogicalOperator { get; set; } = string.Empty;  // AND, OR

        public WhereCondition(string field, object value)
        {
            Field = field;
            Value = value;
        }

        public WhereCondition(string field, string _operator, object value) : this(field, value) { Operator = _operator; }

        public WhereCondition(string field, string _operator, object value, string logicalOperator) : this(field, _operator, value) { LogicalOperator = logicalOperator; }
    }

    public class Database
    {
        // Tietokanta luokka, joka sisältää metodeja datan muokkaamiseen, lukemiseen ja syöttämiseen.

        /*
            ESIMERKKI: Työntekijän etunimen ja sukunimen muuttaminen
          
            List<WhereCondition> whereConditions = new List<WhereCondition>
            {
                new WhereCondition("employeeNumber", "=", 1002)
            };

            Database.GetDatabase().UpdateWhere("employees", new string[] { "firstName", "lastName" }, new string[] { "John", "Doe" }, whereConditions); 

            kääntyy SQL kieleksi: UPDATE employees SET firstName = "John", lastName = "Doe" WHERE employeeNumber = 1002;
        */

        private MySqlConnectionStringBuilder builder;
        private static Database database;

        private Database()
        {
            builder = new MySqlConnectionStringBuilder
            {
                Server = "localhost",
                UserID = "root",
                Database = "sopimus_db",
                Password = "",
                Port = 3306,
            };
        }

        public static Database GetDatabase()
        {
            if (database == null)
                database = new Database();

            return database;
        }

        public void Insert(string table, string[] fields, object[] values)
        {
            List<string> sqlParams = fields.ToList();
            for (int i = 0; i < sqlParams.Count; i++)
            {
                sqlParams[i] = sqlParams[i].Insert(0, "@");
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(builder.ConnectionString))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = $"INSERT INTO {table} ({string.Join(", ", fields)}) VALUES ({string.Join(", ", sqlParams.ToArray())});";

                        for (int i = 0; i < values.Length; i++)
                        {
                            cmd.Parameters.AddWithValue(sqlParams[i], values[i]);
                        }

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public MySqlDataReader SelectAll(string table)
        {
            MySqlConnection conn = new MySqlConnection(builder.ConnectionString);

            try
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT * FROM {table};";
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }

        public MySqlDataReader Select(string[] fields, string table)
        {
            MySqlConnection conn = new MySqlConnection(builder.ConnectionString);

            try
            {
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT {string.Join(", ", fields)} FROM {table};";

                MySqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                return reader;
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }

        public MySqlDataReader SelectWhere(string[] fields, string table, List<WhereCondition> conditions)
        {
            string whereClause = ConstructWhereClause(conditions);

            MySqlConnection conn = new MySqlConnection(builder.ConnectionString);

            try
            {
                conn.Open();

                var cmd = conn.CreateCommand();
                string sqlCommand = $"SELECT {string.Join(", ", fields)} FROM {table} {whereClause};";
                cmd.CommandText = sqlCommand;

                for (int i = 0; i < conditions.Count; i++)
                {
                    cmd.Parameters.AddWithValue($"@value{i}", conditions[i].Value);
                }

                MySqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                return reader;
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }

        //public MySqlDataReader SelectJoin(string table, string[] fields, List<JoinClause> joinClauses)
        //{

        //}

        public void UpdateWhere(string table, string[] fields, object[] values, List<WhereCondition> conditions)
        {
            string whereClause = ConstructWhereClause(conditions);
            string sql = $"UPDATE {table} SET";

            for (int i = 0; i < fields.Length; i++)
            {
                sql += $" {fields[i]} = @updatedValue{i}";

                if (i < fields.Length - 1)
                    sql += ",";
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(builder.ConnectionString))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = $"{sql} {whereClause}";

                        for (int i = 0; i < values.Length; i++)
                        {
                            string currentField = fields[i];
                            cmd.Parameters.AddWithValue(currentField, values[i]);
                        }

                        for (int i = 0; i < conditions.Count; i++)
                        {
                            cmd.Parameters.AddWithValue($"@value{i}", conditions[i].Value);
                        }

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        public void DeleteWhere(string table, List<WhereCondition> conditions)
        {
            string whereClause = ConstructWhereClause(conditions);
            string sql = $"DELETE FROM {table}";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(builder.ConnectionString))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = $"{sql} {whereClause}";

                        for (int i = 0; i < conditions.Count; i++)
                        {
                            cmd.Parameters.AddWithValue($"@value{i}", conditions[i].Value);
                        }

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        private string ConstructWhereClause(List<WhereCondition> conditions)
        {
            string whereClause = "WHERE ";

            for (int i = 0; i < conditions.Count; i++)
            {
                whereClause += $"{conditions[i].Field} {conditions[i].Operator} @value{i}";

                if (i < conditions.Count - 1)
                    whereClause += $" {conditions[i].LogicalOperator} ";
            }

            return whereClause;
        }
    }
}
