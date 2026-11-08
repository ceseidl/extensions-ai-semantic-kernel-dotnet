using System.Text.Json;
using OpenAI.Chat;

namespace Demo;

// Option 1: the provider SDK directly. Provider types everywhere.
public sealed class SdkOrderSummary(ChatClient chat)
{
    static readonly ChatTool ShippingTool = ChatTool.CreateFunctionTool(
        "GetShippingStatus", "Returns the shipping status of an order.",
        BinaryData.FromString("""
        {"type":"object","properties":{"orderId":{"type":"integer"}},
         "required":["orderId"]}
        """));

    public async Task<string> SummarizeAsync(Order order)
    {
        List<ChatMessage> messages = [new UserChatMessage(order.Prompt)];
        var options = new ChatCompletionOptions { Tools = { ShippingTool } };
        while (true)
        {
            ChatCompletion done = (await chat.CompleteChatAsync(
                messages, options)).Value;
            if (done.FinishReason != ChatFinishReason.ToolCalls)
                return done.Content[0].Text;

            messages.Add(new AssistantChatMessage(done));
            foreach (var call in done.ToolCalls)
            {
                using var args = JsonDocument.Parse(call.FunctionArguments);
                var id = args.RootElement.GetProperty("orderId").GetInt32();
                messages.Add(new ToolChatMessage(
                    call.Id, OrderTools.GetShippingStatus(id)));
            }
        }
    }
}
