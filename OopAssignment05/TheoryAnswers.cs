public static class TheoryAnswers
{
    public static void Print()
    {
        Console.WriteLine("Q1. An interface is a contract for members that a class must provide. It lets code depend on a capability instead of a specific class. Benefits include interchangeable implementations, easier testing with substitutes, and less coupling between components.");
        Console.WriteLine("Q2a. One public Greet method currently implements both interfaces, so both calls say 'Hello / Ahlan'. This works, but cannot give each interface a different greeting.");
        Console.WriteLine("Q2b. Use explicit interface implementation: void IEnglishSpeaker.Greet() and void IArabicSpeaker.Greet().");
        Console.WriteLine("Q2c. translator.Greet() is unavailable because explicit implementations are accessed through the interface type:");
        Translator translator = new();
        ((IEnglishSpeaker)translator).Greet();
        ((IArabicSpeaker)translator).Greet();
        Console.WriteLine("Q3. A shallow copy creates a new outer object but shares referenced objects. A deep copy also copies mutable referenced objects. Use shallow copying when shared references are intended or all referenced values are immutable; use deep copying when changes must stay independent. Otherwise, editing a shared child changes both objects.");
        Console.WriteLine("Q4. The output is:");
        Console.WriteLine("Dev - Testing");
        Console.WriteLine("QA - Testing");
        Console.WriteLine("MemberwiseClone copies Title's string reference, but strings are immutable and assigning e2.Title does not change e1.Title. Both employees still share the same Department, so changing its Name is visible through both.");
    }
}

public interface IEnglishSpeaker { void Greet(); }
public interface IArabicSpeaker { void Greet(); }

public sealed class Translator : IEnglishSpeaker, IArabicSpeaker
{
    void IEnglishSpeaker.Greet() => Console.WriteLine("Hello");
    void IArabicSpeaker.Greet() => Console.WriteLine("Ahlan");
}
