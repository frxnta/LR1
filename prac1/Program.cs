public class Izdelie
{
    public string Name;
    public string Shifr;
    public int Kolvo;
}
public class Program
{
    public static void Main()
    {
        Izdelie izdelie = new Izdelie();
        izdelie.Name = "Izdelie1";
        izdelie.Shifr = "Shifr1";
        izdelie.Kolvo = 10;
        Console.WriteLine($"Name: {izdelie.Name}, Shifr: {izdelie.Shifr}, Kolvo: {izdelie.Kolvo}");
    }
}