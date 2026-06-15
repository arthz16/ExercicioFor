int N;
Double A = 0;
Console.WriteLine("Digite o valor de N:");
N = int.Parse(Console.ReadLine());

for (int i = 1; i <= N; i++)
{
    A += (double)i / (N - i + 1);
}
Console.WriteLine($"O valor de A: {A}");