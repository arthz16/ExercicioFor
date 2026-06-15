Console.Write("Digite a quantidade de funcionários: ");
int quantidade = int.Parse(Console.ReadLine());

string nome;
double salario;
double somaSalarios = 0;
double maiorSalario = 0;
double menorSalario = 0;

for (int i = 1; i <= quantidade; i++)
{
    Console.Write("Nome do funcionário: ");
    nome = Console.ReadLine();

    Console.Write("Salário: ");
    salario = double.Parse(Console.ReadLine());

    somaSalarios += salario;

    if (i == 1)
    {
        maiorSalario = salario;
        menorSalario = salario;
    }
    else
    {
        if (salario > maiorSalario)
        {
            maiorSalario = salario;
        }

        if (salario < menorSalario)
        {
            menorSalario = salario;
        }
    }
}

double media = somaSalarios / quantidade;

Console.WriteLine("Média dos salários: " + media);
Console.WriteLine("Maior salário: " + maiorSalario);
Console.WriteLine("Menor salário: " + menorSalario);