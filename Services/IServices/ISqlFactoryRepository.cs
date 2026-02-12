using System.Data;

namespace PortafolioPideky.Services.IServices
{
    public interface ISqlFactoryRepository
    {
        bool BulkInsert(DataTable data, string table);

        bool ExecuteQuery(string query);

        DataTable ExecuteSelect(string Query);
    }
}
