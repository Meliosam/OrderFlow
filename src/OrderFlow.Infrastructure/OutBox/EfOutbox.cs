using System.Text.Json;
using OrderFlow.Application.Abstractions;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Outbox;

public class EfOutbox : IOutbox
{
    private readonly OrdersDbContext _db;

    public EfOutbox(OrdersDbContext db) => _db = db;

    public void Enqueue(object message)
    {
        var type = message.GetType();

        _db.OutboxMessages.Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = type.AssemblyQualifiedName!,
            Payload = JsonSerializer.Serialize(message, type),
            OccurredAt = DateTime.UtcNow
        });
    }
}