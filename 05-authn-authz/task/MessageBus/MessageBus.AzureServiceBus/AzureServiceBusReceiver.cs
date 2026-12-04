using Azure.Messaging.ServiceBus;
using MessageBus.Core;
using MessageBus.Core.Messages;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace MessageBus.AzureServiceBus;

internal class AzureServiceBusReceiver(ServiceBusReceiver receiver) : IMessageBusReceiver, IAsyncDisposable
{
    private readonly ServiceBusReceiver _receiver = receiver;
    private readonly ConcurrentDictionary<string, ServiceBusReceivedMessage> _messages = new();

    public async IAsyncEnumerable<Message<ProductUpdate>> ReceiveProductUpdatesAsync([EnumeratorCancellation] CancellationToken token)
    {
        await foreach (ServiceBusReceivedMessage sbMessage in _receiver.ReceiveMessagesAsync(token))
        {
            _messages[sbMessage.MessageId] = sbMessage;
            ProductUpdate? productUpdate = sbMessage.Body.ToObjectFromJson<ProductUpdate>();

            if (productUpdate != null)
            {
                Message<ProductUpdate> message = new()
                {
                    MessageId = sbMessage.MessageId,
                    Payload = productUpdate
                };
                yield return message;
            }
        }
    }

    public async Task CompleteMessageAsync(Message message)
    {
        if (_messages.TryGetValue(message.MessageId, out ServiceBusReceivedMessage? sbMessage))
        {
            await _receiver.CompleteMessageAsync(sbMessage);
            _messages.TryRemove(message.MessageId, out _);
        }
    }

    public async Task AbandonMessageAsync(Message message)
    {
        if (_messages.TryGetValue(message.MessageId, out ServiceBusReceivedMessage? sbMessage))
        {
            await _receiver.AbandonMessageAsync(sbMessage);
            _messages.TryRemove(message.MessageId, out _);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _receiver.DisposeAsync();
    }
}
