using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using PortafolioPideky.Model;
using PortafolioPideky.Services.IServices;
using System.Data;

namespace PortafolioPideky.Services
{
    public class SqlFactoryRepository : ISqlFactoryRepository
    {
        private readonly ConnectionStrings _connectionStrings;
        private readonly ILogger<SqlFactoryRepository> _logger;

        public SqlFactoryRepository(
            IOptionsSnapshot<ConnectionStrings> connectionStrings,
            ILogger<SqlFactoryRepository> logger)
        {
            _connectionStrings = connectionStrings.Value;
            _logger = logger;
        }

        public bool BulkInsert(DataTable data, string table)
        {
            bool result = false;
            try
            {
                using (SqlConnection sqlConnection = new(_connectionStrings.DefaultConnection))
                {
                    using (SqlBulkCopy sqlBulkCopy = new(sqlConnection.ConnectionString, SqlBulkCopyOptions.TableLock))
                    {
                        sqlBulkCopy.BatchSize = data.Rows.Count;
                        sqlBulkCopy.DestinationTableName = table;
                        sqlConnection.Open();
                        sqlBulkCopy.BulkCopyTimeout = 600;
                        sqlBulkCopy.WriteToServer(data);
                        sqlConnection.Close();
                        sqlBulkCopy.Close();
                    }                    
                }

                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return result;
        }

        public bool ExecuteQuery(string Query)
        {
            bool result = false;
            try
            {
                using (SqlConnection sqlConnection = new(_connectionStrings.DefaultConnection))
                {
                    using (SqlCommand sqlCommand = new(Query, sqlConnection))
                    {
                        sqlConnection.Open();
                        sqlCommand.ExecuteNonQuery();                        
                    }
                }

                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return result;
        }

        public DataTable ExecuteSelect(string Query)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (SqlConnection sqlConnection = new(_connectionStrings.DefaultConnection))
                {
                    using (SqlCommand sqlCommand = new(Query, sqlConnection))
                    using (SqlDataAdapter sqlDataAdapter = new(sqlCommand))
                    {
                        sqlDataAdapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return dataTable;
        }
    }
}
