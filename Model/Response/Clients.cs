namespace PortafolioPideky.Model.Response
{
    public class Clients
    {
        public Data data { get; set; }
        public int status { get; set; }

        public class Data
        {
            public List<Item> Items { get; set; }
            public int totalCount { get; set; }
        }

        public class Item
        {
            public string seller { get; set; }
            public string sellerDesc { get; set; }
            public string salesOrganizationCode { get; set; }
            public string salesOrganizationCodeDesc { get; set; }
            public string modelAttention { get; set; }
            public string quadrant { get; set; }
            public string quadrantDesc { get; set; }
            public object agent { get; set; }
            public object agentName { get; set; }
            public string typePerson { get; set; }
            public string fiscalId { get; set; }
            public string ccuCode { get; set; }
            public string pdvCode { get; set; }
            public string SAPClientCode { get; set; }
            public string channel { get; set; }
            public string subChannel { get; set; }
            public string typology { get; set; }
            public string Segment { get; set; }
            public string currency { get; set; }
            public string currencyDesc { get; set; }
            public string paymentConditionCode { get; set; }
            public string paymentCondition { get; set; }
            public string officeCode { get; set; }
            public string salesOffice { get; set; }
            public string sellerGroup { get; set; }
            public string pricesGroup { get; set; }
            public string necessityCode { get; set; }
            public string necessityDesc { get; set; }
            public object deletionRequest { get; set; }
            public object deletionRequestInd { get; set; }
            public object blokingRequest { get; set; }
            public object blokingDeliveryRequest { get; set; }
            public object blokingDeliveryRequestInd { get; set; }
            public object statusCodeClient { get; set; }
            public object statusCodeDesc { get; set; }
            public string gruopClient5 { get; set; }
            public string documentType { get; set; }
            public string companyName { get; set; }
            public string establishmentName { get; set; }
            public string sourceSystem { get; set; }
            public string language { get; set; }
            public string address { get; set; }
            public string neighborhood { get; set; }
            public string municipality { get; set; }
            public string municipalityDes { get; set; }
            public string department { get; set; }
            public string departmentDesc { get; set; }
            public string country { get; set; }
            public string countryDesc { get; set; }
            public string phone1 { get; set; }
            public string phone2 { get; set; }
            public string email { get; set; }
            public string stratum { get; set; }
            public string interlocutorFuncion { get; set; }
            public string interlocutorFunctionCode { get; set; }
            public string salesmanName { get; set; }
            public string journey { get; set; }
            public string salesmanTel { get; set; }
            public string markets { get; set; }
            public object grocer1 { get; set; }
            public string grocerA { get; set; }
            public string supplierCenter { get; set; }
            public string salesmanEmail { get; set; }
        }
    }
}
