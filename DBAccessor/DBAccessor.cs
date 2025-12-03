using System;
using System.Data;
using System.Data.Common;

namespace DBAccessor
{
    public abstract class DBAccessor
    {
        private readonly string _connectionString;

        public DBAccessor(string connectionString)
        {
            _connectionString = connectionString;
        }

        protected abstract DbConnection CreateConnection();

        private DbCommand PrepareCommand(DbConnection connection, string commandText, DbParameter[] parameters)
        {
            var command = connection.CreateCommand();
            command.CommandText = commandText;

            if (parameters is not null && 0 < parameters.Length)
            {
                command.Parameters.AddRange(parameters);
            }
            return command;
        }

        public DataTable LoadAsDataTable(string commandText, DbParameter[] parameters = null)
        {
            using var connection = CreateConnection();
            connection.Open();

            using var command = PrepareCommand(connection, commandText, parameters);

            using var reader = command.ExecuteReader();

            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        public void ExecuteReader(string commandText, Action<DbDataReader> readAction, DbParameter[] parameters = null)
        {
            using var connection = CreateConnection();
            connection.Open();

            using var command = PrepareCommand(connection, commandText, parameters);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                readAction(reader);
            }
        }

        public int ExecuteNonQuery(string commandText, DbParameter[] parameters = null)
        {
            using var connection = CreateConnection();
            connection.Open();

            using var command = PrepareCommand(connection, commandText, parameters);

            return command.ExecuteNonQuery();
        }

        public object ExecuteScalar(string commandText, DbParameter[] parameters = null)
        {
            using var connection = CreateConnection();
            connection.Open();

            using var command = PrepareCommand(connection, commandText, parameters);

            return command.ExecuteScalar();
        }
    }
}
