using Demo;
using Microsoft.Extensions.AI;

static class Trap1NoFunctionInvocation
{
    static readonly ChatOptions Options = new()
    {
        Tools = [AIFunctionFactory.Create(OrderTools.GetShippingStatus)],
    };

    public static async Task Before()
    {
        IChatClient chat = new ChatClientBuilder(new FakeChatClient())
            .Build();
        Print(await chat.GetResponseAsync(Orders.Sample.Prompt, Options));
    }

    public static async Task After()
    {
        IChatClient chat = new ChatClientBuilder(new FakeChatClient())
            .UseFunctionInvocation()
            .Build();
        Print(await chat.GetResponseAsync(Orders.Sample.Prompt, Options));
    }

    static void Print(ChatResponse r)
    {
        Console.WriteLine($"text   : '{r.Text}'");
        Console.WriteLine($"finish : {r.FinishReason}");
        var call = r.Messages.Last().Contents
            .OfType<FunctionCallContent>().FirstOrDefault();
        Console.WriteLine($"pending: {call?.Name ?? "none"}");
    }
}
