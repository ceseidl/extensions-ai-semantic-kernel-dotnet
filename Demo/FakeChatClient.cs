using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace Demo;

// SIMULATED model: no network, no key. It follows fixed rules.
public sealed partial class FakeChatClient : IChatClient
{
    public int Calls { get; private set; }

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        Calls++;
        var all = messages.ToList();
        var prompt = all.Last(m => m.Role == ChatRole.User).Text;
        var m = PromptRx().Match(prompt);
        var result = all.SelectMany(x => x.Contents)
            .OfType<FunctionResultContent>().LastOrDefault();
        var tool = options?.Tools?.FirstOrDefault(t =>
            t.Name.Contains("shipping", StringComparison.OrdinalIgnoreCase));

        ChatMessage reply;
        ChatFinishReason finish;
        if (result is null && tool is not null)
        {
            var args = new Dictionary<string, object?>
                { ["orderId"] = int.Parse(m.Groups[1].Value) };
            reply = new(ChatRole.Assistant,
                [new FunctionCallContent("call-1", tool.Name, args)]);
            finish = ChatFinishReason.ToolCalls;
        }
        else
        {
            var ship = result?.Result?.ToString() ?? "not available";
            reply = new(ChatRole.Assistant,
                $"Simulated summary: order {m.Groups[1]} has " +
                $"{m.Groups[2]} items, total {m.Groups[3]} USD. " +
                $"Shipping: {ship}.");
            finish = ChatFinishReason.Stop;
        }
        var words = prompt.Split(' ').Length;   // simulated token count
        return Task.FromResult(new ChatResponse(reply)
        {
            FinishReason = finish,
            ModelId = "simulated-model",
            Usage = new() { InputTokenCount = words, OutputTokenCount = 12 },
        });
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("The fake does not stream.");

    public object? GetService(Type serviceType, object? key = null) =>
        key is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }

    [GeneratedRegex(@"Order (\d+): (\d+) items, total ([\d.]+) USD")]
    private static partial Regex PromptRx();
}
