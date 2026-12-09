using MediatR;
using OrderFlow.Application.Abstractions;
using OrderFlow.Domain;

namespace OrderFlow.Application.Orders;

public record OrderItemInput(Guid ProductId, int Quantity, decimal UnitPrice);

public record CreateOrderCommand(Guid CustomerId, List<OrderItemInput> Items) : IRequest<Guid>;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;

    public CreateOrderHandler(IOrderRepository repository) => _repository = repository;

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var items = request.Items.Select(i => new OrderItem(i.ProductId, i.Quantity, i.UnitPrice));
        var order = Order.Create(request.CustomerId, items);

        await _repository.AddAsync(order, ct);
        await _repository.SaveChangesAsync(ct);

        return order.Id;
    }
}