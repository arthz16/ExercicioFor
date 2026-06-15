int N = 0;
Console.WriteLine("Digite o tantos de vezes que o programa deve executar :");
N = int.Parse(Console.ReadLine());

for (N = 1; N <= 10; N++)
{
    int A = int.Parse(Console.ReadLine());
    int B = int.Parse(Console.ReadLine());
    int modulo = A % B;
    Console.WriteLine(modulo);
}



