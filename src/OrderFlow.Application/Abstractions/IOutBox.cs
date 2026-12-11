namespace OrderFlow.Application.Abstractions;

public interface IOutbox
{
    void Enqueue(object message);
}