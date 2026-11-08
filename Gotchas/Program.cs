// Each trap runs twice: "before" (my first version) and "after".
// The model is SIMULATED (FakeChatClient): no network, no API key.
Console.WriteLine("SIMULATED model. No network, no API key.");
var run = (args.ElementAtOrDefault(0), args.ElementAtOrDefault(1)) switch
{
    ("tools", "before") => Trap1NoFunctionInvocation.Before(),
    ("tools", "after") => Trap1NoFunctionInvocation.After(),
    ("order", "before") => Trap2PipelineOrder.Before(),
    ("order", "after") => Trap2PipelineOrder.After(),
    ("kernel", "before") => Trap3KernelNoChoice.Before(),
    ("kernel", "after") => Trap3KernelNoChoice.After(),
    _ => throw new ArgumentException("use: tools|order|kernel before|after"),
};
await run;
