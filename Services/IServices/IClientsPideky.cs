namespace PortafolioPideky.Services.IServices
{
    public interface IClientsPideky
    {
        Task<bool> GetClients();

        Task<bool> GetSalesAgent();
    }
}
