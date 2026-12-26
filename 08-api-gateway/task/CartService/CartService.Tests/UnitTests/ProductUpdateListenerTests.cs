using System.Runtime.CompilerServices;
using CartService.BLL;
using CartService.DAL;
using CartService.DAL.Models;
using MessageBus.Core;
using MessageBus.Core.Messages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CartService.Tests.UnitTests;

public class ProductUpdateListenerTests
{
    [Fact]
    public async Task ExecuteAsync_SchedulesRetryWithExponentialBackoff_WhenProcessingFailsAndRetriesRemain()
    {
        var message = new Message<ProductUpdate>
        {
            MessageId = "msg-1",
            RetryCount = 2,
            Payload = new ProductUpdate { ProductId = 1 }
        };
        var receiver = new RetryTrackingReceiver(message);
        ProductUpdateListener listener = CreateListener(receiver);

        await listener.StartAsync(CancellationToken.None);
        await receiver.RetryScheduled.WaitAsync(TimeSpan.FromSeconds(5));
        await listener.StopAsync(CancellationToken.None);

        Assert.Same(message, receiver.ScheduledMessage);
        Assert.Equal(TimeSpan.FromSeconds(5 * Math.Pow(2, message.RetryCount)), receiver.ScheduledDelay);
        Assert.Null(receiver.DeadLetteredMessage);
    }

    [Fact]
    public async Task ExecuteAsync_DeadLettersMessage_WhenMaxRetryCountReached()
    {
        var message = new Message<ProductUpdate>
        {
            MessageId = "msg-2",
            RetryCount = 5,
            Payload = new ProductUpdate { ProductId = 1 }
        };
        var receiver = new RetryTrackingReceiver(message);
        ProductUpdateListener listener = CreateListener(receiver);

        await listener.StartAsync(CancellationToken.None);
        await receiver.MessageDeadLettered.WaitAsync(TimeSpan.FromSeconds(5));
        await listener.StopAsync(CancellationToken.None);

        Assert.Same(message, receiver.DeadLetteredMessage);
        Assert.Null(receiver.ScheduledMessage);
    }

    private static ProductUpdateListener CreateListener(IMessageBusReceiver receiver)
    {
        var services = new ServiceCollection();
        services.AddScoped(_ => new CartManager(new FailingCartRepository()));
        ServiceProvider serviceProvider = services.BuildServiceProvider();

        return new ProductUpdateListener(
            NullLogger<ProductUpdateListener>.Instance,
            new FakeMessageBusClient(receiver),
            serviceProvider);
    }

    private sealed class FailingCartRepository : ICartRepository
    {
        public Task<IList<Cart>> GetAllCartsAsync() => throw new InvalidOperationException("Simulated cart retrieval failure.");

        public Task<Cart?> GetCartAsync(string key) => throw new NotSupportedException();

        public Task<bool> SaveCartAsync(Cart cart) => throw new NotSupportedException();
    }

    private sealed class FakeMessageBusClient(IMessageBusReceiver receiver) : IMessageBusClient
    {
        public IMessageBusSender CreateSender() => throw new NotSupportedException();

        public IMessageBusReceiver CreateReceiver() => receiver;
    }

    private sealed class RetryTrackingReceiver(Message<ProductUpdate> message) : IMessageBusReceiver
    {
        private readonly TaskCompletionSource _retryScheduled = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource _messageDeadLettered = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task RetryScheduled => _retryScheduled.Task;
        public Task MessageDeadLettered => _messageDeadLettered.Task;

        public Message? ScheduledMessage { get; private set; }
        public TimeSpan? ScheduledDelay { get; private set; }
        public Message? DeadLetteredMessage { get; private set; }

        public async IAsyncEnumerable<Message<ProductUpdate>> ReceiveProductUpdatesAsync(
            [EnumeratorCancellation] CancellationToken token = default)
        {
            yield return message;
            await Task.Delay(Timeout.Infinite, token);
        }

        public Task CompleteMessageAsync(Message message) => Task.CompletedTask;

        public Task AbandonMessageAsync(Message message) => Task.CompletedTask;

        public Task ScheduleRetryAsync(Message message, TimeSpan delay, CancellationToken token = default)
        {
            ScheduledMessage = message;
            ScheduledDelay = delay;
            _retryScheduled.TrySetResult();
            return Task.CompletedTask;
        }

        public Task DeadLetterMessageAsync(Message message, string reason, CancellationToken token = default)
        {
            DeadLetteredMessage = message;
            _messageDeadLettered.TrySetResult();
            return Task.CompletedTask;
        }
    }
}
