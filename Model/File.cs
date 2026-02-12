namespace PortafolioPideky.Model
{
    public class FileClient
    {
        public string? Name { get; set; }

        public string? Extension { get; set; }

        public IFormFile? DocumentFile { get; set; }
    }
}
