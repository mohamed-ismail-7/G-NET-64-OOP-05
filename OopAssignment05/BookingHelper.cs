public static class BookingHelper
{
    public static void PrintAll(IPrintable[] items)
    {
        ArgumentNullException.ThrowIfNull(items);
        foreach (IPrintable item in items)
            item.PrintTicket();
    }
}
