Console.Write("Primo numero  : ");
string? testo1 = Console.ReadLine();

Console.Write("Secondo numero: ");
string? testo2 = Console.ReadLine();

bool primoOk = double.TryParse(testo1, out double a);
bool secondoOk = double.TryParse(testo2, out double b);

if (primoOk)
{
    if (secondoOk)
    {
        Console.WriteLine($"Somma      : {a} + {b} = {a + b}");
        Console.WriteLine($"Differenza : {a} - {b} = {a - b}");
        Console.WriteLine($"Prodotto   : {a} * {b} = {a * b}");


        if (b == 0)
        {
            Console.WriteLine("Divisione  : impossibile dividere per zero");
        }
        else
        {
            Console.WriteLine($"Divisione  : {a} / {b} = {a / b}");
            Console.WriteLine($"Resto      : {a} % {b} = {a % b}");
        }
    }
    else
    {
        Console.WriteLine("Errore: il secondo valore non è un numero valido.");
    }
}
else
{
    Console.WriteLine("Errore: il primo valore non è un numero valido.");
}
