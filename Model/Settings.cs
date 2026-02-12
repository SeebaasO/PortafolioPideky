namespace PortafolioPideky.Model
{
    public class Settings
    {
        public string? Log { get; set; }
        public string? PathClientFile { get; set; }
        public string? ApiKey { get; set; }
        public string[]? tipoProducto { get; set; }
        public string[]? organizacionVentas { get; set; }
        public string? KeyPIM { get; set; }
        public string? ValuePIM { get; set; }
        public string? ValueProductPIM { get; set; }
        public string? urlProductList { get; set; }
        public string? urlProductPasilloList { get; set; }
        public string? urlProduct { get; set; }
        public string? KeyClients { get; set; }
        public string? ValueClients { get; set; }
        public string? urlClients { get; set; }
        public string[]? sellerClients { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? KeySendPortfolio { get; set; }
        public string? ValueSendPortfolio { get; set; }
        public string? urlSendPortfolio { get; set; }        
        public string? PathSourcePortfolio { get; set; }
        public string? PathHistoryPortfolio { get; set; }
        public string? ServerStart { get; set; }
        public string? ServerStop { get; set; }
        public string? ServerUsername { get; set; }
        public string? ServerPassword { get; set; }
        public string? ServerInstance_name { get; set; }
        public string? BucketNameS3 { get; set; }
        public string? UsernameS3 { get; set; }
        public string? AccessKeyIdS3 { get; set; }
        public string? SecretAccessKeyS3 { get; set; }
        public string? PathS3 { get; set; }
        public int? percentageDiskFree { get; set; }
        public string? DiskNotifyEmail { get; set; }
    }
}
