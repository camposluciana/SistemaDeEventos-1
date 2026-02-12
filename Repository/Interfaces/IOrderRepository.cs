using SistemaDeEventos.Models;
using System.Threading.Tasks;
namespace SistemaDeEventos;

public interface IOrderRepository
{
    Task<OrderResponseDTO> CreateOrderAsync(Order order);
    Task<User?> GetUserByIdAsync(int userId);
    Task<Ticket?> GetTicketByIdAsync(int ticketId);
    Task<Order?> GetOrderByIdAsync(int orderId);
    }
