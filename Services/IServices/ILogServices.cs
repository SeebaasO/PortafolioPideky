namespace PortafolioPideky.Services.IServices
{
    public interface ILogServices
    {
        Task CreateLog(string path, string message);
    }
}
