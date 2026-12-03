Console.Write("Inserire il primo numero  : ");
string? testo1 = Console.ReadLine();

Console.Write("Inserire il secondo numero: ");
string? testo2 = Console.ReadLine();

Console.Write("Inserire il simbolo dell'operazione (+ - * / %): ");
string? operazione = Console.ReadLine()?.Trim();   // ?. evita problemi se l'input è null

// TryParse accetta anche null (restituisce false): copre input nulli e sbagliati
if (double.TryParse(testo1, out double a) && double.TryParse(testo2, out double b))
{
    Console.WriteLine();

    switch (operazione)
    {
        case "+":
            Console.WriteLine($"{a} + {b} = {a + b}");
            break;
        case "-":
            Console.WriteLine($"{a} - {b} = {a - b}");
            break;
        case "*":
            Console.WriteLine($"{a} * {b} = {a * b}");
            break;
        case "/":
            if (b == 0)
            {
                Console.WriteLine("Errore: impossibile dividere per zero.");
            }
            else
            {
                Console.WriteLine($"{a} / {b} = {a / b}");
            }
            break;
        case "%":
            if (b == 0)
            {
                Console.WriteLine("Errore: impossibile calcolare il resto con divisore zero.");
            }
            else
            {
                Console.WriteLine($"{a} % {b} = {a % b}");
            }
            break;
        default:
            Console.WriteLine("Errore: operazione non valida (usa + - * / %).");
            break;
    }
}
else
{
    Console.WriteLine("Errore: inserire due numeri validi.");
}
