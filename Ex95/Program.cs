double SI = 0, SA = 0;
int CI = 0, CA = 0;

for (int i = 1; i <= 45; i++)
{
    Console.WriteLine("Idade:");
    int idade = int.Parse(Console.ReadLine());

    Console.WriteLine("Altura: ");
    double altura = double.Parse(Console.ReadLine());
    if (altura < 1.70)
    {
        SI += idade;
        CI++;
    }
    if (idade > 20)
    {
        SA += altura;
        CA++;
    }
}

if (CI > 0)
    Console.WriteLine($"Idade média (<1,70 m): {SI/ CI}");

if (CA > 0)
    Console.WriteLine($"Altura média (>20 anos): {SA / CA}");