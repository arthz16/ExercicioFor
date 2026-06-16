
double M;
int T = 0;

Console.WriteLine("Digite a massa inicial em gramas:");
M = double.Parse(Console.ReadLine());

while (M >= 0.05)
{
    M = M / 2;
    T = T + 50;
}

Console.WriteLine($"Tempo necessario: {T} segundos");
Console.WriteLine($"Massa final: {M} gramas");