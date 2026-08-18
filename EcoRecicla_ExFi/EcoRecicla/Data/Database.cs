using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EcoRecicla.Data
{
    public class Database
    {
        private readonly string connectionString;

        public Database()
        {
            connectionString = ConfigurationManager.ConnectionStrings["EcoReciclaConnection"].ConnectionString;
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }

        public DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection = CreateConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    adapter.Fill(table);
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("No se pudo consultar la base de datos.", ex);
            }

            return table;
        }

        public int Execute(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection connection = CreateConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("No se pudo guardar el cambio en la base de datos.", ex);
            }
        }

        public object Scalar(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection connection = CreateConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("No se pudo obtener el dato solicitado.", ex);
            }
        }
    }
}
