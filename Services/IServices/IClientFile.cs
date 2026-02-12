using PortafolioPideky.Model;

namespace PortafolioPideky.Services.IServices
{
    public interface IClientFile
    {
        Task<bool> SaveClientFile(FileClient file);

    }
}
