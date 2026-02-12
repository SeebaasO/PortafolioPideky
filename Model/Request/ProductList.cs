using static PortafolioPideky.Model.Response.ProductPIM;

namespace PortafolioPideky.Model.Request
{
    public class ProductList
    {
        public string? NextToken { get; set; }
        public string? QueryExecutionId { get; set; }
        public List<Product>? product { get; set; }
        public int? status { get; set; }
    }

    public class Product
    {
        public string? sku { get; set; }

        public string? tipo_material { get; set; }

        public string[]? organizacion_ventas { get; set; }

        public string? tipo_produto { get; set; }

        public string? fecha_modificacion { get; set; }

        public string? fecha_creacion { get; set; }

    }
}
