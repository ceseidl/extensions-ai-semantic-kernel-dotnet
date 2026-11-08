using Demo;
using Microsoft.SemanticKernel;

static class Trap3KernelNoChoice
{
    public static Task Before() => Run(new PromptExecutionSettings());

    public static Task After() => Run(new PromptExecutionSettings
    {
        FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
    });

    static async Task Run(PromptExecutionSettings settings)
    {
        var fake = new FakeChatClient();
        var text = await new KernelOrderSummary(fake, settings)
            .SummarizeAsync(Orders.Sample);
        Console.WriteLine(text);
        Console.WriteLine($"model calls: {fake.Calls}");
    }
}
