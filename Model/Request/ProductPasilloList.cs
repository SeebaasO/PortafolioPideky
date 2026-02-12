namespace PortafolioPideky.Model.Request
{
    public class ProductPasilloList
    {               
        public int status { get; set; }
        public Data data { get; set; }
    }    

    public class Data
    {
        public string NextToken { get; set; }
        public string QueryExecutionId { get; set; }
        public List<Items> Items { get; set; }
    }

    public class Items
    {
        public string material { get; set; }
        public string cod_pais_nivel_1 { get; set; }
        public string cod_pim_nivel_1 { get; set; }
    }
}
