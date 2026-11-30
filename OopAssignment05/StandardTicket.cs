public sealed class StandardTicket : Ticket
{
    public string SeatNumber { get; }

    public StandardTicket(string movieName, decimal price, string seatNumber)
        : base(movieName, price)
    {
        if (string.IsNullOrWhiteSpace(seatNumber))
            throw new ArgumentException("Seat number is required.", nameof(seatNumber));
        SeatNumber = seatNumber.Trim();
    }

    public override void PrintTicket() =>
        Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | {PriceAndStatus}");

    public override object Clone() => new StandardTicket(MovieName, Price, SeatNumber);
}
