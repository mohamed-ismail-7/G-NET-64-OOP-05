public sealed class IMAXTicket : Ticket
{
    public bool Is3D { get; }

    public IMAXTicket(string movieName, decimal basePrice, bool is3D)
        : this(movieName, basePrice, is3D, false)
    {
    }

    private IMAXTicket(string movieName, decimal price, bool is3D, bool priceIncludes3DFee)
        : base(movieName, priceIncludes3DFee ? price : GetFinalPrice(price, is3D))
    {
        Is3D = is3D;
    }

    private static decimal GetFinalPrice(decimal basePrice, bool is3D)
    {
        if (basePrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Base price must be positive.");
        return basePrice + (is3D ? 30m : 0m);
    }

    public override void PrintTicket() =>
        Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | {PriceAndStatus}");

    public override object Clone() => new IMAXTicket(MovieName, Price, Is3D, true);
}
