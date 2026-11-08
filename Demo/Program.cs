using System.ClientModel;
using System.Diagnostics;
using Demo;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

Console.WriteLine("SIMULATED model. No network, no API key.");
var order = Orders.Sample;
var mode = args.Length > 0 ? args[0] : "meai";

switch (mode)
{
    case "sdk":
    {
        await using var server = await FakeOpenAiServer.StartAsync();
        var sdk = new SdkOrderSummary(Providers.OpenAiSdk());
        Console.WriteLine("sdk   : " + await sdk.SummarizeAsync(order));
        break;
    }
    case "meai":
    {
        var fake = new FakeChatClient();
        var chat = Pipeline.Build(fake, Console.WriteLine);
        var text = await new OrderSummaryService(chat).SummarizeAsync(order);
        Console.WriteLine("meai  : " + text);
        Console.WriteLine($"model calls: {fake.Calls}");
        break;
    }
    case "swap":
    {
        await using var server = await FakeOpenAiServer.StartAsync();
        IChatClient[] providers =
            [new FakeChatClient(), Providers.OpenAiSdk().AsIChatClient()];
        foreach (var p in providers)
        {
            var chat = Pipeline.Build(p, _ => { });
            var service = new OrderSummaryService(chat);
            Console.WriteLine($"{p.GetType().Name,-18}: " +
                await service.SummarizeAsync(order));
        }
        break;
    }
    case "telemetry":
    {
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == "demo.ai",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) =>
                ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = a =>
            {
                Console.WriteLine($"span  : {a.OperationName}");
                foreach (var t in a.TagObjects)
                    if (t.Key.Contains("usage") || t.Key.Contains("response"))
                        Console.WriteLine($"  {t.Key} = {t.Value}");
            },
        };
        ActivitySource.AddActivityListener(listener);
        var chat = Pipeline.Build(new FakeChatClient(), _ => { });
        await new OrderSummaryService(chat).SummarizeAsync(order);
        break;
    }
    case "sk":
    {
        var fake = new FakeChatClient();
        var text = await new KernelOrderSummary(fake).SummarizeAsync(order);
        Console.WriteLine("sk    : " + text);
        Console.WriteLine($"model calls: {fake.Calls}");
        break;
    }
}

static class Providers
{
    public static ChatClient OpenAiSdk() => new("simulated-model",
        new ApiKeyCredential("simulated"),
        new OpenAIClientOptions
        {
            Endpoint = new Uri(FakeOpenAiServer.Url + "/v1"),
        });
}
