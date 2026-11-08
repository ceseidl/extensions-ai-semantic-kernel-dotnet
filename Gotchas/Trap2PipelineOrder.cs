using Demo;
using Microsoft.Extensions.AI;

static class Trap2PipelineOrder
{
    public static Task Before() => Run(b => b
        .Use(next => new AuditChatClient(next, Console.WriteLine))
        .UseFunctionInvocation());

    public static Task After() => Run(b => b
        .UseFunctionInvocation()
        .Use(next => new AuditChatClient(next, Console.WriteLine)));

    static async Task Run(Func<ChatClientBuilder, ChatClientBuilder> use)
    {
        var fake = new FakeChatClient();
        var chat = use(new ChatClientBuilder(fake)).Build();
        await new OrderSummaryService(chat).SummarizeAsync(Orders.Sample);
        Console.WriteLine($"real model calls: {fake.Calls}");
    }
}
