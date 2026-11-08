using Microsoft.Extensions.AI;

namespace Demo;

// Option 2: Microsoft.Extensions.AI. The service only knows IChatClient.
public sealed class OrderSummaryService(IChatClient chat)
{
    public async Task<string> SummarizeAsync(Order order)
    {
        var options = new ChatOptions
        {
            Tools = [AIFunctionFactory.Create(OrderTools.GetShippingStatus)],
        };
        var response = await chat.GetResponseAsync(order.Prompt, options);
        return response.Text;
    }
}
