Console.Write("Digite um número: ");
int num = int.Parse(Console.ReadLine());

for (int i = 1; i <= 13; i++)
{
    Console.WriteLine($"{num} x {i} = {num * i}");
}
