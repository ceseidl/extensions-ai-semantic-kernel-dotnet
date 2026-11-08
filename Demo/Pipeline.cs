using Microsoft.Extensions.AI;

namespace Demo;

public static class Pipeline
{
    public static IChatClient Build(IChatClient inner, Action<string> log) =>
        new ChatClientBuilder(inner)
            .UseOpenTelemetry(sourceName: "demo.ai")
            .UseFunctionInvocation()
            .Use(next => new AuditChatClient(next, log))
            .Build();
}

// Our own middleware, the same idea as ASP.NET Core middleware.
public sealed class AuditChatClient(IChatClient inner, Action<string> log)
    : DelegatingChatClient(inner)
{
    int round;

    public override Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        round++;
        log($"audit: model call {round}, tools offered: " +
            $"{options?.Tools?.Count ?? 0}");
        return base.GetResponseAsync(messages, options, cancellationToken);
    }
}
