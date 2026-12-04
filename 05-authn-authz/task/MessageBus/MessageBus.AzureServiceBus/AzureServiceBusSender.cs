using Azure.Messaging.ServiceBus;
using MessageBus.Core;
using MessageBus.Core.Messages;
using Microsoft.Extensions.Logging;

namespace MessageBus.AzureServiceBus;

internal class AzureServiceBusSender(ServiceBusSender sender, ILogger<ServiceBusSender> logger) : IMessageBusSender, IAsyncDisposable
{
    private readonly ServiceBusSender _sender = sender;

    public async Task SendProductUpdateAsync(ProductUpdate update)
    {
        var message = new ServiceBusMessage(new BinaryData(update));
        try
        {
            await _sender.SendMessageAsync(message);
        }
        catch (ServiceBusException ex)
        {
            logger.LogError(ex, "Failed to send product update message for product {ProductID}.",
                update.ProductId);
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _sender.DisposeAsync();
    }
}
