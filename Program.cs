
Console.WriteLine("milhas para km");
Console.Write("informe o valor da milha:");
string entrada = Console.ReadLine()!;
double milhas = Convert.ToDouble(entrada);

double resultado = milhas * 1.609;
Console.WriteLine($"{milhas} milhas em km -----> {resultado}");
