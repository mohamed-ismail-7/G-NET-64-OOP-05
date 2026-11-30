public abstract class Ticket : IPrintable, IBookable, ICloneable
{
    private static int nextId;
    private string movieName = "";

    public int TicketId { get; }
    public string MovieName
    {
        get => movieName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Movie name is required.", nameof(value));
            movieName = value.Trim();
        }
    }

    public decimal Price { get; private set; }
    public decimal PriceAfterTax => Price * 1.14m;
    public bool IsBooked { get; private set; }

    protected Ticket(string movieName, decimal price)
    {
        MovieName = movieName;
        SetPrice(price);
        TicketId = ++nextId;
    }

    public void SetPrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive.");
        Price = price;
    }

    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        if (basePrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Base price must be positive.");
        if (multiplier <= 0)
            throw new ArgumentOutOfRangeException(nameof(multiplier), "Multiplier must be positive.");
        SetPrice(basePrice * multiplier);
    }

    public bool Book()
    {
        if (IsBooked)
            return false;
        IsBooked = true;
        return true;
    }

    public bool Cancel()
    {
        if (!IsBooked)
            return false;
        IsBooked = false;
        return true;
    }

    protected string PriceAndStatus =>
        $"Price: {Price:0.##} | After Tax: {PriceAfterTax:0.##} | Booked: {(IsBooked ? "Yes" : "No")}";

    public abstract void PrintTicket();
    public abstract object Clone();
}
