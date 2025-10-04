public abstract class vehicle
{
    public string Name;
    public string Type;
    // Abstrakt metod som måste implementeras i subklasser
    public abstract void BränsleTyp();
}

public class Car : vehicle
{
    public int Year;
    // Implementerar den abstrakta metoden
    public override void BränsleTyp()
    {
        Console.WriteLine("This car uses petrol.");
    }
}