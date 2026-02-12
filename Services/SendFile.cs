using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Transfer;
using Microsoft.Extensions.Options;
using PortafolioPideky.Model;
using PortafolioPideky.Model.Response;
using PortafolioPideky.Services.IServices;
using System.Text;
using System.Text.Json;

namespace PortafolioPideky.Services
{
    public class SendFile : ISendFile
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<SendFile> _logger;
        private readonly ILogServices _log;
        private readonly ISqlFactoryRepository _sqlFactoryRepository;
        private readonly Settings _settings;

        public SendFile(
            IHttpClientFactory httpClientFactory,
            ILogger<SendFile> logger,
            ILogServices log,
            ISqlFactoryRepository sqlFactoryRepository,
            IOptionsSnapshot<Settings> settings)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _log = log;
            _sqlFactoryRepository = sqlFactoryRepository;
            _settings = settings.Value;
        }

        #region "SendPortafolio"
        public async Task<bool> SendPortafolio()
        {
            bool result = false;

            try
            {
                if(_settings.PathSourcePortfolio != null)
                {
                    string[] files = Directory.GetFiles(_settings.PathSourcePortfolio);

                    foreach (string file in files)
                    {
                        string newName = $"precios_portafolio_cw_hist_{DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff")}.csv";

                        if (RenameFile(newName, file))
                        {
                            string URLTemp = await GetURLAsync(newName);
                            if (await SentFile(file, URLTemp.ToString(), newName))
                            {
                                _sqlFactoryRepository.ExecuteQuery($"INSERT INTO LogUrl (OrgVentas, Nombre, Url) VALUES ('{Path.GetFileNameWithoutExtension (file)}', '{newName}', '{URLTemp}')");
                                if(await SendS3(newName))
                                    File.Delete($"{_settings.PathSourcePortfolio}{newName}");
                                else
                                    MoveFile(newName);
                            }                                                           
                        }
                    }
                    result = true;
                }
                               
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return result;
        }

        private bool RenameFile(string newName, string oldName)
        {
            bool result = false;
            try
            {
                File.Move(oldName, $"{_settings.PathSourcePortfolio}{newName}");
                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return result;
        }

        private async Task<string> GetURLAsync(string NameFile)
        {
            SendPortafolio responseURL = new SendPortafolio();
            var urlTemp = string.Empty;

            var body = new
            {
                namefile = NameFile.Replace(".csv", ""),
                extension = "csv",
                path = "engineering/dataexterna/cw"
            };

            StringContent content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add(_settings.KeySendPortfolio, _settings.ValueSendPortfolio);
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.PostAsync(_settings.urlSendPortfolio, content);
                string responseString = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();                
                responseURL = JsonSerializer.Deserialize<SendPortafolio>(responseString);                                   
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return responseURL.uploadUrl.ToString();
        }

        private async Task<bool> SentFile(string file, string url, string nameFile)
        {
            bool result = false;

            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                using (var fileStream = File.OpenRead($"{_settings.PathSourcePortfolio}{nameFile}"))
                using (var streamContent = new StreamContent(fileStream))
                using (var request = new HttpRequestMessage(HttpMethod.Put, url))
                {
                    request.Content = streamContent;
                    using (var response = await httpClient.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode();                        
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

        private async Task<bool> SendS3(string file)
        {
            bool result = false;

            try
            {
                BasicAWSCredentials credentials = new BasicAWSCredentials(_settings.AccessKeyIdS3, _settings.SecretAccessKeyS3);
                using (AmazonS3Client s3Client = new AmazonS3Client(credentials, RegionEndpoint.USEast1))
                {
                    var transferUtility = new TransferUtility(s3Client);
                    await transferUtility.UploadAsync($"{_settings.PathSourcePortfolio}{file}", _settings.BucketNameS3, $"{_settings.PathS3}{file}");
                }

                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return result;
        }

        private bool MoveFile(string file)
        {
            bool result = false;

            try
            {
                File.Move($"{_settings.PathSourcePortfolio}{file}", $"{_settings.PathHistoryPortfolio}{file}");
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
