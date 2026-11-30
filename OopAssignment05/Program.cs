if (args.Contains("--theory"))
{
    TheoryAnswers.Print();
    return;
}

Cinema cinema = new("Examiqo Cinema");
cinema.OpenCinema();

StandardTicket standard = new("Inception", 80m, "A5");
VIPTicket vip = new("Avengers", 200m, true);
IMAXTicket imax = new("Dune", 100m, true);

standard.Book();
vip.Book();
imax.Book();
cinema.AddTicket(standard);
cinema.AddTicket(vip);
cinema.AddTicket(imax);
cinema.PrintAllTickets();

VIPTicket vipClone = (VIPTicket)vip.Clone();
vipClone.MovieName = "Interstellar";
Console.WriteLine("--- Clone Test ---");
Console.Write("Original : ");
vip.PrintTicket();
Console.Write("Clone    : ");
vipClone.PrintTicket();

standard.Cancel();
Console.WriteLine("--- After Cancellation ---");
standard.PrintTicket();

Console.WriteLine("--- BookingHelper.PrintAll ---");
BookingHelper.PrintAll(new IPrintable[] { standard, vip, imax });
cinema.CloseCinema();
