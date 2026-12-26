using CartService.DAL.Models;
using MessageBus.Core;
using MessageBus.Core.Messages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CartService.BLL;

public class ProductUpdateListener : BackgroundService
{
    private const int MaxRetryCount = 5;
    private static readonly TimeSpan BaseRetryDelay = TimeSpan.FromSeconds(5);

    private readonly ILogger<ProductUpdateListener> _logger;
    private readonly IMessageBusReceiver _receiver;
    private readonly IServiceProvider _serviceProvider;

    public ProductUpdateListener(
        ILogger<ProductUpdateListener> logger,
        IMessageBusClient messageBusClient,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _receiver = messageBusClient.CreateReceiver();
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Product update listener started.");

        try
        {
            await foreach (Message<ProductUpdate> message in _receiver.ReceiveProductUpdatesAsync(stoppingToken)
                .WithCancellation(stoppingToken))
            {
                try
                {
                    using IServiceScope scope = _serviceProvider.CreateScope();
                    var cartManager = scope.ServiceProvider.GetRequiredService<CartManager>();

                    IList<Cart> carts = await cartManager.GetAllCartsAsync();
                    foreach (Cart cart in carts)
                    {
                        await UpdateCart(cartManager, cart, message.Payload);
                    }

                    await _receiver.CompleteMessageAsync(message);
                }
                catch (Exception ex)
                {
                    if (message.RetryCount >= MaxRetryCount)
                    {
                        _logger.LogError(ex,
                            "Error processing catalog update message {MessageId} after {RetryCount} retries, dead-lettering it",
                            message.MessageId, message.RetryCount);
                        await _receiver.DeadLetterMessageAsync(message, ex.Message);
                    }
                    else
                    {
                        TimeSpan delay = BaseRetryDelay * Math.Pow(2, message.RetryCount);
                        _logger.LogError(ex,
                            "Error processing catalog update message {MessageId}, retrying in {Delay} (attempt {RetryCount} of {MaxRetryCount})",
                            message.MessageId, delay, message.RetryCount + 1, MaxRetryCount);
                        await _receiver.ScheduleRetryAsync(message, delay);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Product update listener stopped.");
        }
    }

    private static async Task UpdateCart(CartManager manager, Cart cart, ProductUpdate productUpdate)
    {
        int productId = productUpdate.ProductId;
        foreach (CartItem item in cart.GetItems())
        {
            if (item.Id == productId)
            {
                CartItem updatedItem = new()
                {
                    Id = item.Id,
                    Image = item.Image,
                    Name = productUpdate.Name ?? item.Name,
                    Price = productUpdate.Price ?? item.Price,
                    Quantity = productUpdate.Amount ?? item.Quantity
                };
                await manager.UpdateCartItemAsync(cart.Key, updatedItem);
            }
        }
    }
}
