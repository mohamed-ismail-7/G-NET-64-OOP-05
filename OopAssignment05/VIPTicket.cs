public sealed class VIPTicket : Ticket
{
    public bool LoungeAccess { get; }
    public decimal ServiceFee { get; }

    public VIPTicket(string movieName, decimal price, bool loungeAccess, decimal serviceFee = 50m)
        : base(movieName, price)
    {
        if (serviceFee < 0)
            throw new ArgumentOutOfRangeException(nameof(serviceFee), "Service fee cannot be negative.");
        LoungeAccess = loungeAccess;
        ServiceFee = serviceFee;
    }

    public override void PrintTicket() =>
        Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee:0.##} | {PriceAndStatus}");

    public override object Clone() => new VIPTicket(MovieName, Price, LoungeAccess, ServiceFee);
}
