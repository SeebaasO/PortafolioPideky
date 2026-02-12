using Microsoft.Extensions.Options;
using PortafolioPideky.Model;
using PortafolioPideky.Model.Request;
using PortafolioPideky.Model.Response;
using PortafolioPideky.Services.IServices;
using System.Data;
using System.Net;
using System.Text;
using System.Text.Json;

namespace PortafolioPideky.Services
{
    public class PIMProduct : IPIMProduct
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ISqlFactoryRepository _sqlFactoryRepository;
        private readonly ILogger<PIMProduct> _logger;
        private readonly Settings _settings;

        public PIMProduct(IHttpClientFactory clientFactory,
            ISqlFactoryRepository sqlFactoryRepository,
            ILogger<PIMProduct> logger,
            IOptionsSnapshot<Settings> settings)
        {
            _httpClientFactory = clientFactory;
            _sqlFactoryRepository = sqlFactoryRepository;
            _logger = logger;
            _settings = settings.Value;
        }

        #region "ProductList"
        public async Task<bool> GetProductList()
        {
            bool result = false;

            try
            {
                ProductPasilloList productPasilloList = await GetListPIMPasilloAsync();

                if (productPasilloList != null)
                {
                    InsertProductPasilloList(productPasilloList.data.Items);

                    if (productPasilloList.data.NextToken != null && productPasilloList.data.QueryExecutionId != null)
                    {
                        bool paginated = true;
                        while (paginated)
                        {
                            productPasilloList = await GetListPIMPasilloPaginatedAsync(productPasilloList.data.NextToken, productPasilloList.data.QueryExecutionId);
                            if (productPasilloList.status == 200)
                                InsertProductPasilloList(productPasilloList.data.Items);

                            if (productPasilloList.data.NextToken == null && productPasilloList.data.QueryExecutionId == null)
                                paginated = false;
                        }
                    }
                }

                ProductList productList = await GetListProductsAsync();

                if (productList != null)
                {
                    InsertProductList(productList);

                    if (productList.NextToken != null && productList.QueryExecutionId != null)
                    {
                        bool paginated = true;
                        while (paginated)
                        {
                            productList = await GetListProductsAsync(productList.NextToken, productList.QueryExecutionId);
                            if (productList.status == 200)
                                InsertProductList(productList);

                            if (productList.NextToken == null && productList.QueryExecutionId == null)
                                paginated = false;
                        }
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

        private async Task<ProductPasilloList> GetListPIMPasilloAsync()
        {
            ProductPasilloList listProduct = null;

            var body = new
            {
                hierarchie = "Pideky",
                delta = new
                {
                    start_date = DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"),
                    end_date = DateTime.Now.ToString("yyyy-MM-dd")
                }
            };

            StringContent content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add(_settings.KeyPIM, _settings.ValuePIM);
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.PostAsync(_settings.urlProductPasilloList, content);
                string responseString = await response.Content.ReadAsStringAsync();
                if (response.StatusCode != HttpStatusCode.NotFound)
                {
                    response.EnsureSuccessStatusCode();
                    listProduct = JsonSerializer.Deserialize<ProductPasilloList>(responseString);
                }                                    
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return listProduct;
        }

        private async Task<ProductPasilloList> GetListPIMPasilloPaginatedAsync(string NextToken, string QueryExecutionId)
        {
            ProductPasilloList listProduct = new ProductPasilloList();

            var body = new
            {
                hierarchie = "Pideky",
                delta = new
                {
                    start_date = DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"),
                    end_date = DateTime.Now.ToString("yyyy-MM-dd")
                },
                NextToken = NextToken,
                QueryExecutionId = QueryExecutionId

            };

            StringContent content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add(_settings.KeyPIM, _settings.ValuePIM);
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.PostAsync(_settings.urlProductPasilloList, content);
                string responseString = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();
                listProduct = JsonSerializer.Deserialize<ProductPasilloList>(responseString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return listProduct;
        }

        private bool InsertProductPasilloList(List<Items> items)
        {
            bool result = false;
            var DataTable = new DataTable();

            try
            {
                DataTable.Columns.Add("material", typeof(string));
                DataTable.Columns.Add("cod_pim_nivel_1", typeof(string));

                foreach (var item in items)
                {
                    DataRow dataRow = DataTable.NewRow();

                    dataRow[0] = item.material;
                    dataRow[1] = item.cod_pim_nivel_1;

                    DataTable.Rows.Add(dataRow);
                }

                _sqlFactoryRepository.ExecuteQuery("TRUNCATE TABLE PIM_ProductPasilloListTMP");
                _sqlFactoryRepository.BulkInsert(DataTable, "PIM_ProductPasilloListTMP");
                result = _sqlFactoryRepository.ExecuteQuery("EXEC PIM_InsProductPasilloList");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return result;
        }

        private async Task<ProductList> GetListProductsAsync()
        {
            ProductList productList = null;
            var body = new
            {
                organizacion_ventas = _settings.organizacionVentas,
                tipo_material = _settings.tipoProducto,
                delta = new
                {
                    inicio = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
                    fin = DateTime.Now.ToString("yyyy-MM-dd"),
                    inicio_fecha_envio_dataLake = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
                    fin_fecha_envio_dataLake = DateTime.Now.ToString("yyyy-MM-dd")
                }
            };
            StringContent content = new(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add(_settings.KeyPIM, _settings.ValuePIM);
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.PostAsync(_settings.urlProductList, content);
                string responseString = await response.Content.ReadAsStringAsync();
                if(response.StatusCode != HttpStatusCode.NotFound){
                    response.EnsureSuccessStatusCode();
                    productList = JsonSerializer.Deserialize<ProductList>(responseString);
                }                
            }
            catch (Exception ex)
            {                
                _logger.LogError(ex.ToString());
            }
            return productList;
        }

        private async Task<ProductList> GetListProductsAsync(string NextToken, string QueryExecutionId)
        {
            ProductList productList = null;
            var body = new
            {
                organizacion_ventas = _settings.organizacionVentas,
                tipo_material = _settings.tipoProducto,
                NextToken = NextToken,
                QueryExecutionId = QueryExecutionId,
                delta = new
                {
                    inicio = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
                    fin = DateTime.Now.ToString("yyyy-MM-dd"),
                    inicio_fecha_envio_dataLake = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
                    fin_fecha_envio_dataLake = DateTime.Now.ToString("yyyy-MM-dd")
                }
            };

            try
            {
                StringContent content = new(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add(_settings.KeyPIM, _settings.ValuePIM);
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.PostAsync(_settings.urlProductList, content);
                response.EnsureSuccessStatusCode();
                productList = JsonSerializer.Deserialize<ProductList>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return productList;
        }

        private bool InsertProductList(ProductList productList)
        {
            bool result = false;
            DataTable listDataTable = new DataTable();

            listDataTable.Columns.Add("Codigo", typeof(string));
            try
            {
                foreach (var product in productList.product)
                {
                    listDataTable.Rows.Add(
                        product.sku
                        );
                }

                _sqlFactoryRepository.ExecuteQuery("TRUNCATE TABLE PIM_ProductListTMP");
                _sqlFactoryRepository.BulkInsert(listDataTable, "PIM_ProductListTMP");
                result = _sqlFactoryRepository.ExecuteQuery("EXEC PIM_InsProductList");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return result;
        }
        #endregion

        #region "GetProduct"

        DataTable productDataTable = new DataTable();
        DataTable salesOrgDataTable = new DataTable();
        DataTable unitsDataTable = new DataTable();
        DataTable taxesDataTable = new DataTable();

        List<string> productsFailedRequest = new List<string>();

        public async Task<bool> GetProduct()
        {
            bool result = false;

            try
            {
                List<string> list = GetProducts();

                if (list.Count > 0)
                {
                    #region "DataTable"
                    productDataTable.Columns.Add("sku", typeof(string));
                    productDataTable.Columns.Add("codigo_categoria", typeof(string));
                    productDataTable.Columns.Add("codigo_sector", typeof(string));
                    productDataTable.Columns.Add("codigo_marca", typeof(string));
                    productDataTable.Columns.Add("codigo_linea", typeof(string));
                    productDataTable.Columns.Add("codigo_subcategoria", typeof(string));
                    productDataTable.Columns.Add("codigo_sublinea", typeof(string));
                    productDataTable.Columns.Add("centro_inactivo", typeof(string));
                    productDataTable.Columns.Add("cod_portafolio_indirecta", typeof(string));

                    salesOrgDataTable.Columns.Add("sku", typeof(string));
                    salesOrgDataTable.Columns.Add("codigo_centro", typeof(string));
                    salesOrgDataTable.Columns.Add("codigo_organizacion_ventas", typeof(string));
                    salesOrgDataTable.Columns.Add("cod_pais_suministrador_material", typeof(string));
                    salesOrgDataTable.Columns.Add("codigo_codigo_grupo_materiales1_portafolio", typeof(string));
                    salesOrgDataTable.Columns.Add("cod_clas_fiscal_material_1", typeof(string));
                    salesOrgDataTable.Columns.Add("umv", typeof(string));
                    salesOrgDataTable.Columns.Add("codigo_grupo_materiales4", typeof(string));
                    salesOrgDataTable.Columns.Add("codigo_canal", typeof(string));
                    salesOrgDataTable.Columns.Add("codigo_status_material_especifico_cadena_distrib", typeof(string));
                    salesOrgDataTable.Columns.Add("codigo_grupo_tipos_posicion", typeof(string));
                    salesOrgDataTable.Columns.Add("codigo_grupo_materiales3_tipo_producto", typeof(string));
                    salesOrgDataTable.Columns.Add("cod_tipo_de_impuesto_1", typeof(string));
                    salesOrgDataTable.Columns.Add("descripcion_tipo_de_impuesto_2", typeof(string));
                    salesOrgDataTable.Columns.Add("cod_clas_fiscal_material_2", typeof(string));
                    salesOrgDataTable.Columns.Add("codigo_grupo_materiales2", typeof(string));

                    unitsDataTable.Columns.Add("sku", typeof(string));
                    unitsDataTable.Columns.Add("cantidad_umb", typeof(string));
                    unitsDataTable.Columns.Add("codigo_umb", typeof(string));
                    unitsDataTable.Columns.Add("cantidad_uma", typeof(string));
                    unitsDataTable.Columns.Add("codigo_uma", typeof(string));

                    taxesDataTable.Columns.Add("Sku", typeof(string));
                    taxesDataTable.Columns.Add("AplicaICUI", typeof(string));
                    taxesDataTable.Columns.Add("AplicaIBUA", typeof(string));
                    taxesDataTable.Columns.Add("IBUA", typeof(string));
                    #endregion

                    foreach (var sku in list)
                    {
                        ProductPIM productPIM = await GetProductAsync(sku);

                        if (productPIM != null)
                            GetProductDataTable(productPIM);
                    }

                    foreach (var sku in productsFailedRequest)
                    {
                        ProductPIM productPIM = await GetProductFailedAsync(sku);

                        if (productPIM != null)
                            GetProductDataTable(productPIM);

                    }

                    result = SaveProducts();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return result;
        }

        private List<string> GetProducts()
        {
            List<string> products = new List<string>();

            try
            {
                DataTable dataTable = _sqlFactoryRepository.ExecuteSelect("SELECT DISTINCT TOP 5000 P.material " +
                    "FROM PIM_ProductList P INNER JOIN PIM_ProductPasilloList P2 ON P.material = P2.material " +
                    "WHERE CAST(P.Date AS date) = CAST(GETDATE() AS date)");

                foreach (DataRow Row in dataTable.Rows)
                {
                    products.Add(Row["material"].ToString());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return products;
        }

        private async Task<ProductPIM> GetProductAsync(string sku)
        {
            ProductPIM responseProduct = null;
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add(_settings.KeyPIM, _settings.ValueProductPIM);
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.GetAsync($"{_settings.urlProduct}{sku}");
                response.EnsureSuccessStatusCode();
                responseProduct = JsonSerializer.Deserialize<ProductPIM>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                productsFailedRequest.Add(sku);
                _logger.LogError($"{sku} - {ex.Message}");
            }
            return responseProduct;
        }

        private async Task<ProductPIM> GetProductFailedAsync(string sku)
        {
            ProductPIM responseProduct = null;
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add(_settings.KeyPIM, _settings.ValueProductPIM);
                httpClient.Timeout = TimeSpan.FromSeconds(180);
                HttpResponseMessage response = await httpClient.GetAsync($"{_settings.urlProduct}{sku}");
                response.EnsureSuccessStatusCode();
                responseProduct = JsonSerializer.Deserialize<ProductPIM>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError($"{sku} - {ex.Message}");
            }
            return responseProduct;
        }

        private bool GetProductDataTable(ProductPIM product)
        {
            bool result = false;
            try
            {
                productDataTable.Rows.Add(
                    product.product.sku,
                    product.product.codigo_categoria,
                    product.product.codigo_sector,
                    product.product.codigo_marca,
                    product.product.codigo_linea,
                    product.product.codigo_subcategoria,
                    product.product.codigo_sublinea,
                    product.product.pricat.centro_inactivo == null ? null : product.product.pricat.centro_inactivo,
                    product.product.cod_portafolio_indirecta
                    );

                foreach (var organizacion in product.product.organizacion_ventas)
                {

                    StringBuilder sb = new StringBuilder();

                    if (organizacion.centros != null)
                    {
                        foreach (var centro in organizacion.centros)
                        {
                            sb.Append($"{centro.codigo_centro},");
                        }
                    }
                    string codigo_centro = sb.ToString();

                    salesOrgDataTable.Rows.Add(
                        product.product.sku,
                        codigo_centro,
                        organizacion.codigo_organizacion_ventas,
                        organizacion.cod_pais_suministrador_material,
                        organizacion.codigo_codigo_grupo_materiales1_portafolio,
                        organizacion.cod_clas_fiscal_material_1,
                        organizacion.umv,
                        organizacion.codigo_grupo_materiales4,
                        organizacion.codigo_canal,
                        organizacion.codigo_status_material_especifico_cadena_distrib,
                        organizacion.codigo_grupo_tipos_posicion,
                        organizacion.codigo_grupo_materiales3_tipo_producto,
                        organizacion.cod_tipo_de_impuesto_1,
                        organizacion.descripcion_tipo_de_impuesto_2,
                        organizacion.cod_clas_fiscal_material_2,
                        organizacion.codigo_grupo_materiales2
                        );
                }

                foreach (var unidad in product.product.unidades_medidas_alternativas)
                {
                    unitsDataTable.Rows.Add(
                        product.product.sku,
                        unidad.cantidad_umb,
                        unidad.codigo_umb,
                        unidad.cantidad_uma,
                        unidad.codigo_uma
                        );
                }

                taxesDataTable.Rows.Add(
                    product.product.sku,
                    product.product.Reforma_tributaria.descripcion_aplica_icui,
                    product.product.Reforma_tributaria.descripcion_aplica_ibua_en_ventas,
                    product.product.Reforma_tributaria.descripcion_calculo_valor_ibua
                    );

                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return result;
        }

        private bool SaveProducts()
        {
            bool result = false;
            try
            {
                _sqlFactoryRepository.ExecuteSelect(
                    "TRUNCATE TABLE PIM_Product; " +
                    "TRUNCATE TABLE PIM_SalesOrg; " +
                    "TRUNCATE TABLE PIM_Centers; " +
                    "TRUNCATE TABLE PIM_Units; " +
                    "TRUNCATE TABLE PIM_Taxes; ");

                _sqlFactoryRepository.BulkInsert(productDataTable, "PIM_Product");
                _sqlFactoryRepository.BulkInsert(salesOrgDataTable, "PIM_SalesOrg");
                _sqlFactoryRepository.BulkInsert(unitsDataTable, "PIM_Units");
                _sqlFactoryRepository.BulkInsert(taxesDataTable, "PIM_Taxes");
                _sqlFactoryRepository.ExecuteQuery("EXEC Sp_PIM_Producto");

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
