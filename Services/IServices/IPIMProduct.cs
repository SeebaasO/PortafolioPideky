namespace PortafolioPideky.Services.IServices
{
    public interface IPIMProduct
    {
        Task<bool> GetProductList();

        Task<bool> GetProduct();
    }
}
