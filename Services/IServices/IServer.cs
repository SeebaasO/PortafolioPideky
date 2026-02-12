namespace PortafolioPideky.Services.IServices
{
    public interface IServer
    {
        Task<bool> StartServer();

        Task<bool> StopServer();
    }
}
