using Microsoft.Extensions.Options;
using PortafolioPideky.Model;
using PortafolioPideky.Services.IServices;
using System.Text;
using System.Text.Json;

namespace PortafolioPideky.Services
{
    public class Server : IServer
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<Server> _logger;
        private readonly Settings _settings;

        public Server(IHttpClientFactory httpClientFactory,
            ILogger<Server> logger,
            IOptionsSnapshot<Settings> settings)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _settings = settings.Value;
        }

        #region "Start Server"
        public async Task<bool> StartServer()
        {
            bool result = false;

            result = await StartServerAsync();

            return result;
        }

        private async Task<bool> StartServerAsync()
        {
            bool result = false;

            var body = new
            {
                username = _settings.ServerUsername,
                password = _settings.ServerPassword,
                instance_name = _settings.ServerInstance_name
            };

            StringContent content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.PostAsync(_settings.ServerStart, content);                
                response.EnsureSuccessStatusCode();
                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return result;
        }
        #endregion

        #region "Stop Server"
        public async Task<bool> StopServer()
        {
            bool result = false;

            result = await StopServerAsync();

            return result;
        }

        private async Task<bool> StopServerAsync()
        {
            bool result = false;

            var body = new
            {
                username = _settings.ServerUsername,
                password = _settings.ServerPassword,
                instance_name = _settings.ServerInstance_name
            };

            StringContent content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.PostAsync(_settings.ServerStop, content);                
                response.EnsureSuccessStatusCode();
                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return result;
        }
        #endregion

    }
}
