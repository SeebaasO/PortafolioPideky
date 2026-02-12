namespace PortafolioPideky.Services.IServices
{
    public interface INotification
    {
        Task<bool> NotificationDefault(string subject, string message, string emails);
    }
}
