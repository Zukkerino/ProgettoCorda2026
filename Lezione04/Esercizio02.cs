Persona p1 = new Persona("Mario", "Rossi", 25);
Persona p2 = new Persona("Giulia", "Bianchi", 16);

if (p2.EMaggiorenne())
{
    Console.WriteLine($"{p2.Nome} {p2.Cognome}, {p2.Eta} anni è maggiorenne");
}
else
{
    Console.WriteLine($"{p2.Nome} {p2.Cognome}, {p2.Eta} anni è minorenne");
}


class Persona
{
    private int _eta;

    public string Nome { get; set; }
    public string Cognome { get; set; }

    public int Eta
    {
        get { return _eta; }
        set { if (value >= 0) _eta = value; }
    }

    public Persona(string nome, string cognome, int eta)
    {
        Nome = nome;
        Cognome = cognome;
        Eta = eta;
    }

    public bool EMaggiorenne()
    {
        return Eta >= 18;
    }
}
