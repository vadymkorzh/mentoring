using MessageBus.Core.Messages;

namespace MessageBus.Core;

public interface IMessageBusReceiver
{
    IAsyncEnumerable<Message<ProductUpdate>> ReceiveProductUpdatesAsync(CancellationToken token = default);
    Task CompleteMessageAsync(Message message);
    Task AbandonMessageAsync(Message message);
    Task ScheduleRetryAsync(Message message, TimeSpan delay, CancellationToken token = default);
    Task DeadLetterMessageAsync(Message message, string reason, CancellationToken token = default);
}
