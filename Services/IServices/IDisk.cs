namespace PortafolioPideky.Services.IServices
{
    public interface IDisk
    {
        Task<bool> DiskSpaceAvailable();
    }
}
