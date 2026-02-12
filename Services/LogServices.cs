using Microsoft.Extensions.Options;
using PortafolioPideky.Model;
using PortafolioPideky.Services.IServices;

namespace PortafolioPideky.Services
{
    public class LogServices : ILogServices
    {
        private readonly Settings _settings;
        public LogServices(IOptionsSnapshot<Settings> settings)
        {
            _settings = settings.Value;
        }
        public async Task CreateLog(string path, string message)
        {
            if (!Path.Exists(Path.GetDirectoryName($"{path}.txt")))
                Directory.CreateDirectory(Path.GetDirectoryName($"{path}.txt"));

            using (StreamWriter writer = new StreamWriter($"{path}.txt", append: true))
            {
                await writer.WriteAsync(message);
            }
        }
    }
}
