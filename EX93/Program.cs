Double G = 1;
double total = 0;

for (int i = 1; i <= 64; i++)
{
    total += G;
    G += 2;
}
Console.WriteLine($"O total de graos: {G}");