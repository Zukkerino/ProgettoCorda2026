Rettangolo r1 = new Rettangolo(5, 3);
Console.WriteLine($"Rettangolo {r1.Base} x {r1.Altezza}");
Console.WriteLine($"Perimetro: {r1.CalcolaPerimetro()}");
Console.WriteLine($"Area     : {r1.CalcolaArea()}");

Rettangolo r2 = new Rettangolo(2.5, 4);
Console.WriteLine($"Rettangolo {r2.Base} x {r2.Altezza}");
Console.WriteLine($"Perimetro: {r2.CalcolaPerimetro()}");
Console.WriteLine($"Area     : {r2.CalcolaArea()}");


class Rettangolo
{

    private double _base;
    private double _altezza;

    public double Base
    {
        get { return _base; }
        set { if (value > 0) _base = value; }
    }

    public double Altezza
    {
        get { return _altezza; }
        set { if (value > 0) _altezza = value; }
    }

    public Rettangolo(double b, double h)
    {
        Base = b;
        Altezza = h;
    }

    public double CalcolaPerimetro()
    {
        return 2 * (Base + Altezza);
    }

    public double CalcolaArea()
    {
        return Base * Altezza;
    }
}
