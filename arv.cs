public class Car : Vehicle
{
    public int Year;

    // Överskriver basklassens metod
    public override void BränsleTyp()
    {
        Console.WriteLine("This car uses petrol.");
    }
}