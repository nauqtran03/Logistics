namespace Logistics.Service.Interfaces
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(int userId, string message);
    }
}
