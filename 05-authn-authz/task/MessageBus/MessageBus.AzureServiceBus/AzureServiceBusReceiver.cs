using Azure.Messaging.ServiceBus;
using MessageBus.Core;
using MessageBus.Core.Messages;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace MessageBus.AzureServiceBus;

internal class AzureServiceBusReceiver(ServiceBusReceiver receiver, ServiceBusSender retrySender)
    : IMessageBusReceiver, IAsyncDisposable
{
    private const string RetryCountProperty = "RetryCount";

    private readonly ServiceBusReceiver _receiver = receiver;
    private readonly ServiceBusSender _retrySender = retrySender;
    private readonly ConcurrentDictionary<string, ServiceBusReceivedMessage> _messages = new();

    public async IAsyncEnumerable<Message<ProductUpdate>> ReceiveProductUpdatesAsync([EnumeratorCancellation] CancellationToken token)
    {
        await foreach (ServiceBusReceivedMessage sbMessage in _receiver.ReceiveMessagesAsync(token))
        {
            _messages[sbMessage.MessageId] = sbMessage;
            ProductUpdate? productUpdate = sbMessage.Body.ToObjectFromJson<ProductUpdate>();

            if (productUpdate != null)
            {
                int retryCount = sbMessage.ApplicationProperties.TryGetValue(RetryCountProperty, out object? value) && value is int count
                    ? count
                    : 0;

                Message<ProductUpdate> message = new()
                {
                    MessageId = sbMessage.MessageId,
                    Payload = productUpdate,
                    RetryCount = retryCount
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

    public async Task ScheduleRetryAsync(Message message, TimeSpan delay, CancellationToken token = default)
    {
        if (!_messages.TryGetValue(message.MessageId, out ServiceBusReceivedMessage? sbMessage))
        {
            return;
        }

        ServiceBusMessage retryMessage = new(sbMessage.Body)
        {
            ContentType = sbMessage.ContentType,
            Subject = sbMessage.Subject
        };

        foreach (KeyValuePair<string, object> property in sbMessage.ApplicationProperties)
        {
            retryMessage.ApplicationProperties[property.Key] = property.Value;
        }

        retryMessage.ApplicationProperties[RetryCountProperty] = message.RetryCount + 1;

        await _retrySender.ScheduleMessageAsync(retryMessage, DateTimeOffset.UtcNow.Add(delay), token);
        await _receiver.CompleteMessageAsync(sbMessage, token);
        _messages.TryRemove(message.MessageId, out _);
    }

    public async Task DeadLetterMessageAsync(Message message, string reason, CancellationToken token = default)
    {
        if (_messages.TryGetValue(message.MessageId, out ServiceBusReceivedMessage? sbMessage))
        {
            await _receiver.DeadLetterMessageAsync(sbMessage, deadLetterReason: reason, cancellationToken: token);
            _messages.TryRemove(message.MessageId, out _);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _receiver.DisposeAsync();
        await _retrySender.DisposeAsync();
    }
}
