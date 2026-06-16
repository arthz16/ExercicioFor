string nome;

for (int i = 1; i <= 30; i++)
{
    Console.WriteLine("Nome do cliente:");
    nome = Console.ReadLine();

    Console.WriteLine("Quantos dias você vai ficar hospedado?");
    int dias = int.Parse(Console.ReadLine());

    double conta;

    if (dias < 15)
    {
        conta = (50 + 4) * dias;
    }
    else if (dias == 15)
    {
        conta = (50 + 3.60) * dias;
    }
    else
    {
        conta = (50 + 3.00) * dias;
    }

    Console.WriteLine($"A conta do cliente {nome} é de R$ {conta}");
}