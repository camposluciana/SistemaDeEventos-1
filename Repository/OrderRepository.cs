using SistemaDeEventos.Models;
using System.Threading.Tasks;
using System.Linq;
namespace SistemaDeEventos;


public class OrderRepository : IOrderRepository
{
        private readonly List<Order> _orders = new List<Order>();
        private readonly List<User> _users = new List<User>();
        private readonly List<Ticket> _tickets = new List<Ticket>();
    public async Task<OrderResponseDTO> CreateOrderAsync(Order order)
    {
        _orders.Add(order);

        var response = new OrderResponseDTO
        {
            OrderId = order.Id,
            UserId = order.UserId,
            TicketId = order.TicketId,
            Quantity = order.Quantity,
            Status = "Created"
        };
        return response;
    }
}

