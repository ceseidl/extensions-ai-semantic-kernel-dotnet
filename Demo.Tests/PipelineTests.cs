using Demo;

namespace Demo.Tests;

public class PipelineTests
{
    static (OrderSummaryService, FakeChatClient, List<string>) Setup()
    {
        var fake = new FakeChatClient();
        var log = new List<string>();
        var chat = Pipeline.Build(fake, log.Add);
        return (new OrderSummaryService(chat), fake, log);
    }

    [Fact]
    public async Task Summary_includes_the_tool_result()
    {
        var (service, _, _) = Setup();
        var text = await service.SummarizeAsync(Orders.Sample);
        Assert.Contains("In transit", text);
    }

    [Fact]
    public async Task Unknown_order_reports_unknown()
    {
        var (service, _, _) = Setup();
        var other = Orders.Sample with { Id = 7 };
        var text = await service.SummarizeAsync(other);
        Assert.Contains("Unknown order", text);
    }

    [Fact]
    public async Task Tool_call_costs_two_model_round_trips()
    {
        var (service, fake, _) = Setup();
        await service.SummarizeAsync(Orders.Sample);
        Assert.Equal(2, fake.Calls);
    }

    [Fact]
    public async Task Audit_sees_every_model_round_trip()
    {
        var (service, fake, log) = Setup();
        await service.SummarizeAsync(Orders.Sample);
        Assert.Equal(fake.Calls, log.Count);
    }

    [Fact]
    public async Task Kernel_path_gives_the_same_answer()
    {
        var text = await new KernelOrderSummary(new FakeChatClient())
            .SummarizeAsync(Orders.Sample);
        Assert.Contains("In transit", text);
    }
}
