//Tassi di conversione
const double Usd = 1.16;    // dollaro USA
const double Gbp = 0.87;    // sterlina britannica
const double Jpy = 180.0;   // yen giapponese
const double Chf = 0.93;    // franco svizzero
const double Cad = 1.60;    // dollaro canadese
const double Aud = 1.77;    // dollaro australiano

Console.Write("Inserire il valore in euro: ");
string? testo = Console.ReadLine();

if (double.TryParse(testo, out double euro))
{
    Console.WriteLine($" {euro:N2} euro valgono:");
    Console.WriteLine($"USD = {euro * Usd:N2}");
    Console.WriteLine($"GBP = {euro * Gbp:N2}");
    Console.WriteLine($"JPY = {euro * Jpy:N2}");
    Console.WriteLine($"CHF = {euro * Chf:N2}");
    Console.WriteLine($"CAD = {euro * Cad:N2}");
    Console.WriteLine($"AUD = {euro * Aud:N2}");
}
else
{
    Console.WriteLine("Errore: valore non valido");
}
