using SistemaDeEventos;
using SistemaDeEventos.Models;
using SistemaDeEventosDTO;

public async Task<OrderResponseDTO> CreateOrder(
    Guid userId,
    decimal value,
    string paymentType)
{
    if (value <= 0)
        throw new Exception("Valor deve ser maior que zero.");

    var order = new Order
    {
        Id = Guid.NewGuid(),
        UserId = userId,
        Created = DateTime.UtcNow,
        PaymentType = paymentType,
        Status = "Created",
        Value = value
    };

    await IOrderRepository.AddAsync(order);

    return new OrderResponseDTO
    {
        Id = order.Id,
        UserId = order.UserId,
        Created = order.Created,
        PaymentType = order.PaymentType,
        Status = order.Status,
        Value = order.Value
    };
}
