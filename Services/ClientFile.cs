using Microsoft.Extensions.Options;
using PortafolioPideky.Model;
using PortafolioPideky.Services.IServices;
using System.Data;
using System.Text;

namespace PortafolioPideky.Services
{
    public class ClientFile : IClientFile
    {
        private readonly ILogger<ClientFile> _logger;
        private readonly ISqlFactoryRepository _sqlFactoryRepository;
        private readonly Settings _settings;

        public ClientFile(ILogger<ClientFile> logger, ISqlFactoryRepository sqlFactoryRepository, IOptionsSnapshot<Settings> settings)
        {
            _logger = logger;
            _sqlFactoryRepository = sqlFactoryRepository;
            _settings = settings.Value;
        }

        #region "SaveClientFile"
        public async Task<bool> SaveClientFile(FileClient file)
        {
            bool result = false;

            try
            {                
                if (!Directory.Exists(_settings.PathClientFile))
                    Directory.CreateDirectory(_settings.PathClientFile);


                using (FileStream fileStream = File.Create($"{_settings.PathClientFile}{file.Name}.{file.Extension}"))
                {
                    await file.DocumentFile.OpenReadStream().CopyToAsync(fileStream);
                    fileStream.Flush();
                }
                
                using (var stream = file.DocumentFile.OpenReadStream())
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    var records = new List<string[]>();

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var values = line.Split(';');
                        records.Add(values);
                    }

                    result = InsClientList(records);
                }                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return result;
        }

        private bool InsClientList(List<string[]> records)
        {
            var result = false;

            var clientDataTable = new DataTable();

            clientDataTable.Columns.Add("CodigoERP", typeof(string));
            clientDataTable.Columns.Add("Seller", typeof(string));
            clientDataTable.Columns.Add("Depurar", typeof(string));

            records.RemoveAt(0);

            foreach (var record in records)
            {
                DataRow dataRow = clientDataTable.NewRow();

                dataRow[0] = record[0];
                dataRow[1] = record[1];
                dataRow[2] = record[2];

                clientDataTable.Rows.Add(dataRow);
            }

            if (_sqlFactoryRepository.ExecuteQuery("TRUNCATE TABLE ClientList"))
                result = _sqlFactoryRepository.BulkInsert(clientDataTable, "ClientList");

            return result;
        }

        #endregion
    }
}
