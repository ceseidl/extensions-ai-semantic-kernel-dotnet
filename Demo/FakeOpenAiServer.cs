using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Demo;

// SIMULATED provider: a local HTTP server that speaks the OpenAI chat
// format, so the REAL provider SDK can run with no network and no key.
public static class FakeOpenAiServer
{
    public const string Url = "http://127.0.0.1:5099";

    public static async Task<WebApplication> StartAsync()
    {
        var b = WebApplication.CreateSlimBuilder();
        b.Logging.ClearProviders();
        b.WebHost.UseUrls(Url);
        var app = b.Build();
        app.MapPost("/v1/chat/completions", (JsonElement body) =>
            Results.Text(Reply(body), "application/json"));
        await app.StartAsync();
        return app;
    }

    static string Reply(JsonElement body)
    {
        var msgs = body.GetProperty("messages").EnumerateArray().ToList();
        var user = msgs.First(x => Role(x) == "user");
        var text = Text(user.GetProperty("content"));
        var m = Regex.Match(text,
            @"Order (\d+): (\d+) items, total ([\d.]+)");
        var hasTools = body.TryGetProperty("tools", out _);
        var tool = msgs.LastOrDefault(x => Role(x) == "tool");
        object message, finish;
        if (tool.ValueKind == JsonValueKind.Undefined && hasTools)
        {
            finish = "tool_calls";
            message = new { role = "assistant", content = (string?)null,
                tool_calls = new[] { new { id = "call-1", type = "function",
                    function = new { name = "GetShippingStatus",
                        arguments = $"{{\"orderId\":{m.Groups[1]}}}" } } } };
        }
        else
        {
            finish = "stop";
            var ship = tool.ValueKind == JsonValueKind.Undefined
                ? "not available" : Text(tool.GetProperty("content"));
            message = new { role = "assistant", content =
                $"Simulated summary: order {m.Groups[1]} has {m.Groups[2]} " +
                $"items, total {m.Groups[3]} USD. Shipping: {ship}." };
        }
        return JsonSerializer.Serialize(new
        {
            id = "sim-1", @object = "chat.completion", created = 0,
            model = "simulated-model",
            choices = new[]
            {
                new { index = 0, message, finish_reason = finish },
            },
            usage = new { prompt_tokens = 20, completion_tokens = 12,
                total_tokens = 32 },
        });
    }

    static string? Role(JsonElement x) => x.GetProperty("role").GetString();

    static string Text(JsonElement c) => c.ValueKind == JsonValueKind.String
        ? c.GetString()! : string.Concat(c.EnumerateArray()
            .Select(p => p.GetProperty("text").GetString()));
}
