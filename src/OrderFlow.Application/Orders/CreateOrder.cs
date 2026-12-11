using MediatR;
using OrderFlow.Application.Abstractions;
using OrderFlow.Contracts;
using OrderFlow.Domain;

namespace OrderFlow.Application.Orders;

public record OrderItemInput(Guid ProductId, int Quantity, decimal UnitPrice);

public record CreateOrderCommand(Guid CustomerId, List<OrderItemInput> Items) : IRequest<Guid>;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;
    private readonly IOutbox _outbox;

    public CreateOrderHandler(IOrderRepository repository, IOutbox outbox)
    {
        _repository = repository;
        _outbox = outbox;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var items = request.Items.Select(i => new OrderItem(i.ProductId, i.Quantity, i.UnitPrice));
        var order = Order.Create(request.CustomerId, items);

        await _repository.AddAsync(order, ct);

        // evento vai para a tabela outbox, na MESMA transação do pedido
        _outbox.Enqueue(new OrderCreatedEvent(
            Guid.NewGuid(), order.Id, order.CustomerId, order.Total, DateTime.UtcNow));

        await _repository.SaveChangesAsync(ct);

        return order.Id;
    }
}