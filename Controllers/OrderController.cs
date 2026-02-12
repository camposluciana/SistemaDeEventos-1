using Microsoft.AspNetCore.Mvc;
using SistemaDeEventos.Models;
namespace SistemaDeEventos.Controllers
{
    [ApiController]
[Route("[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }
    [HttpGet]
    public ActionResult<IEnumerable<OrderResponseDTO>> GetOrders()
    {
        var orders = _orderService.GetOrders();
        return Ok(orders);
    }
}
}
    
