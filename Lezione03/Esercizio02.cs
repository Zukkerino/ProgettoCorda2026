const int MaxTentativi = 5;

int numeroSegreto = Random.Shared.Next(1, 101);

int tentativiFatti = 0;
bool indovinato = false;

Console.WriteLine("Numero da 1 a 100 sorteggiato");
Console.WriteLine($"Si hanno a disposizione {MaxTentativi} tentativi");
Console.WriteLine();

while (tentativiFatti < MaxTentativi && !indovinato)
{
    Console.Write($"Tentativo {tentativiFatti + 1} di {MaxTentativi}: ");
    string? testo = Console.ReadLine();

    if (int.TryParse(testo, out int numero) && numero is >= 1 and <= 100)
    {
        tentativiFatti++;

        if (numero == numeroSegreto)
        {
            indovinato = true;
            break;
        }
        else if (numero > numeroSegreto)
        {
            Console.WriteLine("Troppo alto!");
        }
        else
        {
            Console.WriteLine("Troppo basso!");
        }
    }
    else if (testo is null)
    {
        tentativiFatti++;
        Console.WriteLine("Nessun input: tentativo perso.");
    }
    else
    {
        Console.WriteLine("Input non valido: scrivere un numero intero da 1 a 100 (non conta come tentativo).");
    }
}

Console.WriteLine();

if (indovinato)
{
    Console.WriteLine($"YESSSSSSSSS! NUMERO BECCATO! AURA");
}
else
{
    Console.WriteLine($"Tentativi esauriti. Il numero era {numeroSegreto}.");
}
