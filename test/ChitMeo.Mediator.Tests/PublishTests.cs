using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;

namespace ChitMeo.Mediator.Tests;

public class PublishTests
{
    public class Ping : INotification
    {
        public string? Message { get; set; }
    }

    public class PongHandler : INotificationHandler<Ping>
    {
        private readonly ConcurrentQueue<string> _handled;

        public PongHandler(ConcurrentQueue<string> handled)
        {
            _handled = handled;
        }

        public Task HandleAsync(Ping notification, CancellationToken cancellationToken)
        {
            _handled.Enqueue($"PongHandler received: {notification.Message}");
            return Task.CompletedTask;
        }
    }

    public class PungHandler : INotificationHandler<Ping>
    {
        private readonly ConcurrentQueue<string> _handled;

        public PungHandler(ConcurrentQueue<string> handled)
        {
            _handled = handled;
        }

        public Task HandleAsync(Ping notification, CancellationToken cancellationToken)
        {
            _handled.Enqueue($"PungHandler received: {notification.Message}");
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task PublishAsync_Should_Invoke_All_Notification_Handlers()
    {
        var handled = new ConcurrentQueue<string>();
        var services = new ServiceCollection();

        services.AddMediator();
        services.AddSingleton(handled);
        services.AddScoped<INotificationHandler<Ping>, PongHandler>();
        services.AddScoped<INotificationHandler<Ping>, PungHandler>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        await mediator.PublishAsync(new Ping { Message = "Ping" });

        Assert.Equal(
            new[]
            {
                "PongHandler received: Ping",
                "PungHandler received: Ping"
            },
            handled.ToArray());
    }
}