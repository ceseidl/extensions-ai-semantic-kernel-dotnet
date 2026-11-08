using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace Demo;

// Semantic Kernel has its own vocabulary: Kernel, plugin, function.
public sealed class ShippingPlugin
{
    [KernelFunction, Description("Returns the shipping status of an order.")]
    public string GetShippingStatus(int orderId) =>
        OrderTools.GetShippingStatus(orderId);
}

// Option 3: Semantic Kernel, running on top of an IChatClient.
public sealed class KernelOrderSummary(
    IChatClient chat, PromptExecutionSettings? settings = null)
{
    public async Task<string> SummarizeAsync(Order order)
    {
        var builder = Kernel.CreateBuilder();
        var withTools = chat.AsBuilder()
            .UseKernelFunctionInvocation().Build();
        builder.Services.AddSingleton(withTools.AsChatCompletionService());
        builder.Plugins.AddFromType<ShippingPlugin>("Shipping");
        var kernel = builder.Build();

        settings ??= new PromptExecutionSettings
        {
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
        };
        var history = new ChatHistory();
        history.AddUserMessage(order.Prompt);
        var answer = await kernel.GetRequiredService<IChatCompletionService>()
            .GetChatMessageContentAsync(history, settings, kernel);
        return answer.Content ?? "";
    }
}
