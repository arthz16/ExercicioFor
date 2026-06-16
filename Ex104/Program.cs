
Console.WriteLine("Digite o primeiro numero:");
int A = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo numero:");
int B = int.Parse(Console.ReadLine());

int resultado = 0;

for (int i = 1; i <= B; i++)
{
    resultado = resultado + A;
}

Console.WriteLine($"Resultado da multiplicacao: {resultado}");