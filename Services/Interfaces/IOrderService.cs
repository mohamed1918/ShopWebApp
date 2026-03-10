using System.Threading.Tasks;

namespace YoussefWebApp.Services.Interfaces
{
    public interface IOrderService
    {
        Task<int> CreateOrderAsync(string userId, string city, string street, string phone);
        Task<IEnumerable<object>> GetUserOrdersAsync(string userId);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
        Task<IEnumerable<object>> GetAllOrdersForAdminAsync();
    }
}
