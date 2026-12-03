ContoBancario contoMario = new ContoBancario("Mario", "Rossi", 1000m);
ContoBancario contoGiulia = new ContoBancario("Giulia", "Bianchi", 250m);

Stampa(contoMario);
Stampa(contoGiulia);

Console.WriteLine("Prova di Mario che deposita 200 euro");
contoMario.Deposito(200m);

Console.WriteLine("Prova di Giulia che preleva 100 euro...");
contoGiulia.Preleva(100m);

Console.WriteLine("Prova di Mario che fa un bonifico di 300 euro a Giulia...");
contoMario.Bonifico(contoGiulia, 300m);

Console.WriteLine("Prova di Giulia che preleva 5000 euro (saldo insufficiente)...");
bool riuscito = contoGiulia.Preleva(5000m);
if (riuscito)
    Console.WriteLine("Operazione riuscita");
else
    Console.WriteLine("Operazione rifiutata");

Stampa(contoMario);
Stampa(contoGiulia);


static void Stampa(ContoBancario conto)
{
    Console.WriteLine($"Conto di {conto.Nome} {conto.Cognome}: saldo {conto.Saldo:N2} EUR");
}


class ContoBancario
{
    public string Nome { get; set; }
    public string Cognome { get; set; }

    public decimal Saldo { get; private set; }

    public ContoBancario(string nome, string cognome, decimal saldoIniziale)
    {
        Nome = nome;
        Cognome = cognome;
        Saldo = saldoIniziale;
    }

    public bool Deposito(decimal importo)
    {
        if (importo <= 0)
        {
            return false;
        }

        Saldo += importo;
        return true;
    }

    public bool Preleva(decimal importo)
    {
        if (importo <= 0 || importo > Saldo)
        {
            return false;
        }

        Saldo -= importo;
        return true;
    }

    public bool Bonifico(ContoBancario destinatario, decimal importo)
    {
        if (!Preleva(importo))
        {
            return false;
        }

        destinatario.Deposito(importo);
        return true;
    }
}
