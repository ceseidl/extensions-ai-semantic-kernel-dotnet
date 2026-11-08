using System.ComponentModel;
using System.Globalization;

namespace Demo;

public sealed record OrderLine(string Name, int Quantity);

public sealed record Order(int Id, OrderLine[] Lines, decimal Total)
{
    public int Items => Lines.Sum(l => l.Quantity);

    public string Prompt =>
        $"Order {Id}: {Items} items, total " +
        $"{Total.ToString("0.00", CultureInfo.InvariantCulture)} USD. " +
        "Summarize it and include the shipping status.";
}

public static class Orders
{
    public static readonly Order Sample = new(
        1042, [new("Keyboard", 2), new("Monitor", 1)], 349.90m);
}

public static class OrderTools
{
    [Description("Returns the shipping status of an order.")]
    public static string GetShippingStatus(
        [Description("The order id")] int orderId) =>
        orderId == 1042 ? "In transit, ETA 2 days" : "Unknown order";
}
