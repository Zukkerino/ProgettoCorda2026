
Console.Write("Inserire il primo numero : ");
string? testo1 = Console.ReadLine();

Console.Write("Inserire il secondo numero: ");
string? testo2 = Console.ReadLine();

Console.Write("Inserire il simbolo dell'operazione (+ - * / %): ");
string? operazione = Console.ReadLine();

// TryParse accetta anche null (restituisce false): copre input nulli e sbagliati
if (double.TryParse(testo1, out double a) && double.TryParse(testo2, out double b))
{
    Console.WriteLine();

    if (operazione == "+")
    {
        Console.WriteLine($"{a} + {b} = {a + b}");
    }
    else if (operazione == "-")
    {
        Console.WriteLine($"{a} - {b} = {a - b}");
    }
    else if (operazione == "*")
    {
        Console.WriteLine($"{a} * {b} = {a * b}");
    }
    else if (operazione == "/")
    {
        if (b == 0)
        {
            Console.WriteLine("Errore: impossibile dividere per zero.");
        }
        else
        {
            Console.WriteLine($"{a} / {b} = {a / bs}");
        }
    }
    else if (operazione == "%")
    {
        if (b == 0)
        {
            Console.WriteLine("Errore: impossibile calcolare il resto con divisore zero.");
        }
        else
        {
            Console.WriteLine($"{a} % {b} = {a % b}");
        }
    }
    else
    {
        Console.WriteLine("Errore: operazione non valida (usa + - * / %).");
    }
}
else
{
    Console.WriteLine("Errore: inserire due numeri validi.");
}
