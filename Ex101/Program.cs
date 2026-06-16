Console.WriteLine("Digite  o valor de N: ");
int n = int.Parse(Console.ReadLine());

int F = 1;
int i = 1;

while (i <= n)
{
    F = F * i;
    i++;
}

Console.WriteLine($"O fatorial é: {F}");
