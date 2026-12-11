using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Contracts;

namespace OrderFlow.Payments;

public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly PaymentsDbContext _db;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(PaymentsDbContext db, ILogger<OrderCreatedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var message = context.Message;
        var ct = context.CancellationToken;

        // Idempotência: se já processamos este evento, ignora
        var alreadyProcessed = await _db.ProcessedMessages
            .AnyAsync(p => p.EventId == message.EventId, ct);

        if (alreadyProcessed)
        {
            _logger.LogWarning("Duplicate event {EventId} for order {OrderId}. Skipping.",
                message.EventId, message.OrderId);
            return;
        }

        // Pagamento simulado: sempre aprovado (na Etapa 3 vamos simular falhas)
        _db.Payments.Add(new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = message.OrderId,
            Amount = message.Total,
            Status = "Approved",
            CreatedAt = DateTime.UtcNow
        });

        _db.ProcessedMessages.Add(new ProcessedMessage
        {
            EventId = message.EventId,
            ProcessedAt = DateTime.UtcNow
        });

        // Pagamento + marca de "processado" na mesma transação
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Payment approved for order {OrderId}: {Amount}",
            message.OrderId, message.Total);
    }
}