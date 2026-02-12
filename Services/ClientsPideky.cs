using Microsoft.Extensions.Options;
using PortafolioPideky.Model;
using PortafolioPideky.Model.Response;
using PortafolioPideky.Services.IServices;
using System.Data;
using System.Text;
using System.Text.Json;

namespace PortafolioPideky.Services
{
    public class ClientsPideky : IClientsPideky
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ISqlFactoryRepository _sqlFactoryRepository;
        private readonly ILogger<PIMProduct> _logger;
        private readonly Settings _settings;

        public ClientsPideky(IHttpClientFactory httpClientFactory,
            ISqlFactoryRepository sqlFactoryRepository,
            ILogger<PIMProduct> logger,
            IOptionsSnapshot<Settings> settings)
        {
            _httpClientFactory = httpClientFactory;
            _sqlFactoryRepository = sqlFactoryRepository;
            _logger = logger;
            _settings = settings.Value;
        }

        List<string> clientsFailed = new();

        #region "GetClients"
        public async Task<bool> GetClients()
        {
            bool result = false;

            try
            {
                List<string> clients = GetClientsDB();

                for (int i = 0; i < clients.Count; i += 50)
                {
                    List<string> clientslot = clients.GetRange(i, Math.Min(50, clients.Count - i));
                    Clients clientList = await GetClientsAsync(clientslot);

                    if (clientList.data != null)
                    {
                        InsertTable(clientList, "ClientTMP");
                        _sqlFactoryRepository.ExecuteQuery("EXEC Clients_Ins");
                    }
                }

                if (clientsFailed.Count > 0)
                {
                    for (int i = 0; i < clientsFailed.Count; i += 50)
                    {
                        List<string> clientslot = clientsFailed.GetRange(i, Math.Min(50, clientsFailed.Count - i));
                        Clients clientList = await GetClientsAsyncFailed(clientslot);

                        if (clientList.data != null)
                        {
                            InsertTable(clientList, "ClientTMP");
                            _sqlFactoryRepository.ExecuteQuery("EXEC Clients_Ins");
                        }
                    }
                }

                _sqlFactoryRepository.ExecuteQuery("INSERT INTO Log (Proceso, Estado) VALUES ('Clientes','Correcto')");
                result = true;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return result;
        }

        private List<string> GetClientsDB()
        {
            List<string> clients = new List<string>();

            try
            {
                var DataTable = _sqlFactoryRepository.ExecuteSelect("SELECT CodigoERP FROM ClientList WHERE Depurar = '' GROUP BY CodigoERP");

                foreach (DataRow Row in DataTable.Rows)
                {
                    clients.Add(Row["CodigoERP"].ToString());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return clients;
        }

        private async Task<Clients> GetClientsAsync(List<string> clients)
        {
            Clients clientList = new();

            var body = new
            {
                seller = _settings.sellerClients,
                operation = "ACTIVACION",
                SAPClientCode = clients
            };
            
            StringContent content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add(_settings.KeyClients, _settings.ValueClients);
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.PostAsync(_settings.urlClients, content);
                string responseString = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();
                clientList = JsonSerializer.Deserialize<Clients>(responseString);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                clientsFailed.AddRange(clients);                
            }
            return clientList;
        }

        private async Task<Clients> GetClientsAsyncFailed(List<string> clients)
        {
            Clients clientList = new();

            var body = new
            {
                seller = _settings.sellerClients,
                operation = "ACTIVACION",
                SAPClientCode = clients
            };

            string json = JsonSerializer.Serialize(body);

            StringContent content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add(_settings.KeyClients, _settings.ValueClients);
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.PostAsync(_settings.urlClients, content);
                string responseString = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();
                clientList = JsonSerializer.Deserialize<Clients>(responseString);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return clientList;
        }

        private bool InsertTable(Clients clients, string table)
        {
            bool result = false;
            var clientDataTable = new DataTable();

            clientDataTable.Columns.Add("seller", typeof(string));
            clientDataTable.Columns.Add("sellerDesc", typeof(string));
            clientDataTable.Columns.Add("salesOrganizationCode", typeof(string));
            clientDataTable.Columns.Add("salesOrganizationCodeDesc", typeof(string));
            clientDataTable.Columns.Add("modelAttention", typeof(string));
            clientDataTable.Columns.Add("quadrant", typeof(string));
            clientDataTable.Columns.Add("quadrantDesc", typeof(string));
            clientDataTable.Columns.Add("agent", typeof(string));
            clientDataTable.Columns.Add("agentName", typeof(string));
            clientDataTable.Columns.Add("typePerson", typeof(string));
            clientDataTable.Columns.Add("fiscalId", typeof(string));
            clientDataTable.Columns.Add("ccuCode", typeof(string));
            clientDataTable.Columns.Add("pdvCode", typeof(string));
            clientDataTable.Columns.Add("SAPClientCode", typeof(string));
            clientDataTable.Columns.Add("channel", typeof(string));
            clientDataTable.Columns.Add("subChannel", typeof(string));
            clientDataTable.Columns.Add("typology", typeof(string));
            clientDataTable.Columns.Add("Segment", typeof(string));
            clientDataTable.Columns.Add("currency", typeof(string));
            clientDataTable.Columns.Add("currencyDesc", typeof(string));
            clientDataTable.Columns.Add("paymentConditionCode", typeof(string));
            clientDataTable.Columns.Add("paymentCondition", typeof(string));
            clientDataTable.Columns.Add("officeCode", typeof(string));
            clientDataTable.Columns.Add("salesOffice", typeof(string));
            clientDataTable.Columns.Add("sellerGroup", typeof(string));
            clientDataTable.Columns.Add("pricesGroup", typeof(string));
            clientDataTable.Columns.Add("necessityCode", typeof(string));
            clientDataTable.Columns.Add("necessityDesc", typeof(string));
            clientDataTable.Columns.Add("deletionRequest", typeof(string));
            clientDataTable.Columns.Add("deletionRequestInd", typeof(string));
            clientDataTable.Columns.Add("blokingRequest", typeof(string));
            clientDataTable.Columns.Add("blokingDeliveryRequest", typeof(string));
            clientDataTable.Columns.Add("blokingDeliveryRequestInd", typeof(string));
            clientDataTable.Columns.Add("statusCodeClient", typeof(string));
            clientDataTable.Columns.Add("statusCodeDesc", typeof(string));
            clientDataTable.Columns.Add("gruopClient5", typeof(string));
            clientDataTable.Columns.Add("documentType", typeof(string));
            clientDataTable.Columns.Add("companyName", typeof(string));
            clientDataTable.Columns.Add("establishmentName", typeof(string));
            clientDataTable.Columns.Add("sourceSystem", typeof(string));
            clientDataTable.Columns.Add("language", typeof(string));
            clientDataTable.Columns.Add("address", typeof(string));
            clientDataTable.Columns.Add("neighborhood", typeof(string));
            clientDataTable.Columns.Add("municipality", typeof(string));
            clientDataTable.Columns.Add("municipalityDes", typeof(string));
            clientDataTable.Columns.Add("department", typeof(string));
            clientDataTable.Columns.Add("departmentDesc", typeof(string));
            clientDataTable.Columns.Add("country", typeof(string));
            clientDataTable.Columns.Add("countryDesc", typeof(string));
            clientDataTable.Columns.Add("phone1", typeof(string));
            clientDataTable.Columns.Add("phone2", typeof(string));
            clientDataTable.Columns.Add("email", typeof(string));
            clientDataTable.Columns.Add("stratum", typeof(string));
            clientDataTable.Columns.Add("interlocutorFuncion", typeof(string));
            clientDataTable.Columns.Add("interlocutorFunctionCode", typeof(string));
            clientDataTable.Columns.Add("salesmanName", typeof(string));
            clientDataTable.Columns.Add("journey", typeof(string));
            clientDataTable.Columns.Add("salesmanTel", typeof(string));
            clientDataTable.Columns.Add("markets", typeof(string));
            clientDataTable.Columns.Add("grocer1", typeof(string));
            clientDataTable.Columns.Add("grocerA", typeof(string));
            clientDataTable.Columns.Add("supplierCenter", typeof(string));
            clientDataTable.Columns.Add("salesmanEmail", typeof(string));

            try
            {
                foreach (var client in clients.data.Items)
                {
                    DataRow dataRow = clientDataTable.NewRow();
                    
                    dataRow[0] = client.seller;
                    dataRow[1] = client.sellerDesc;
                    dataRow[2] = client.salesOrganizationCode;
                    dataRow[3] = client.salesOrganizationCodeDesc;
                    dataRow[4] = client.modelAttention;
                    dataRow[5] = client.quadrant;
                    dataRow[6] = client.quadrantDesc;
                    dataRow[7] = client.agent;
                    dataRow[8] = client.agentName;
                    dataRow[9] = client.typePerson;
                    dataRow[10] = client.fiscalId;
                    dataRow[11] = client.ccuCode;
                    dataRow[12] = client.pdvCode;
                    dataRow[13] = client.SAPClientCode;
                    dataRow[14] = client.channel;
                    dataRow[15] = client.subChannel;
                    dataRow[16] = client.typology;
                    dataRow[17] = client.Segment;
                    dataRow[18] = client.currency;
                    dataRow[19] = client.currencyDesc;
                    dataRow[20] = client.paymentConditionCode;
                    dataRow[21] = client.paymentCondition;
                    dataRow[22] = client.officeCode;
                    dataRow[23] = client.salesOffice;
                    dataRow[24] = client.sellerGroup;
                    dataRow[25] = client.pricesGroup;
                    dataRow[26] = client.necessityCode;
                    dataRow[27] = client.necessityDesc;
                    dataRow[28] = client.deletionRequest;
                    dataRow[29] = client.deletionRequestInd;
                    dataRow[30] = client.blokingRequest;
                    dataRow[31] = client.blokingDeliveryRequest;
                    dataRow[32] = client.blokingDeliveryRequestInd;
                    dataRow[33] = client.statusCodeClient;
                    dataRow[34] = client.statusCodeDesc;
                    dataRow[35] = client.gruopClient5;
                    dataRow[36] = client.documentType;
                    dataRow[37] = client.companyName;
                    dataRow[38] = client.establishmentName;
                    dataRow[39] = client.sourceSystem;
                    dataRow[40] = client.language;
                    dataRow[41] = client.address;
                    dataRow[42] = client.neighborhood;
                    dataRow[43] = client.municipality;
                    dataRow[44] = client.municipalityDes;
                    dataRow[45] = client.department;
                    dataRow[46] = client.departmentDesc;
                    dataRow[47] = client.country;
                    dataRow[48] = client.countryDesc;
                    dataRow[49] = client.phone1;
                    dataRow[50] = client.phone2;
                    dataRow[51] = client.email;
                    dataRow[52] = client.stratum;
                    dataRow[53] = client.interlocutorFuncion;
                    dataRow[54] = client.interlocutorFunctionCode;
                    dataRow[55] = client.salesmanName;
                    dataRow[56] = client.journey;
                    dataRow[57] = client.salesmanTel;
                    dataRow[58] = client.markets;
                    dataRow[59] = client.grocer1;
                    dataRow[60] = client.grocerA;
                    dataRow[61] = client.supplierCenter;
                    dataRow[62] = client.salesmanEmail;

                    clientDataTable.Rows.Add(dataRow);
                }

                result = _sqlFactoryRepository.BulkInsert(clientDataTable, table);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return result;
        }

        #endregion

        #region "GetSalesAgent"
        public async Task<bool> GetSalesAgent()
        {
            bool result = false;

            try
            {
                List<string> clients = GetSalesAgentDB();

                for (int i = 0; i < clients.Count; i += 50)
                {
                    List<string> clientslot = clients.GetRange(i, Math.Min(50, clients.Count - i));
                    Clients clientList = await GetClientsAsync(clientslot);

                    if (clientList.data != null)
                    {
                        InsertTable(clientList, "SalesAgentTMP");
                        _sqlFactoryRepository.ExecuteQuery("EXEC SalesAgent_Ins");
                    }
                }

                _sqlFactoryRepository.ExecuteQuery("INSERT INTO Log (Proceso, Estado) VALUES ('Agentes Comerciales','Correcto')");
                result = true;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return result;
        }

        private List<string> GetSalesAgentDB()
        {
            List<string> clients = new List<string>();

            try
            {
                var DataTable = _sqlFactoryRepository.ExecuteSelect("SELECT Agent FROM Clients WHERE Agent IS NOT NULL GROUP BY Agent");

                foreach (DataRow Row in DataTable.Rows)
                {
                    clients.Add(Row["Agent"].ToString());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return clients;
        }
        #endregion

    }
}
