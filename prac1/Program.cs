public class Izdelie
{
    public string Name;
    public string Shifr;
    public int Kolvo;
    public Izdelie(string name, string shifr, int kolvo)
    {
        Name = name.;
        Shifr = shifr;
        Kolvo = kolvo;
    }
    public Izdelie(Izdelie other) {
    Name = other.Name;
        Shifr = other.Shifr;
        Kolvo = other.Kolvo;
    }
}

public class Program
{
    public static void Main()
    {
        Izdelie izdelie = new Izdelie(shifr: "12345", name: "Izdelie1", kolvo: 10);
        Izdelie izdelie1 =  new Izdelie (izdelie);  
        Console.WriteLine($"Name: {izdelie.Name}, Shifr: {izdelie.Shifr}, Kolvo: {izdelie.Kolvo}");
    }
}