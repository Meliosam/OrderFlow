namespace OrderFlow.Payments;

public class Payment
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}

public class ProcessedMessage
{
    public Guid EventId { get; set; }
    public DateTime ProcessedAt { get; set; }
}