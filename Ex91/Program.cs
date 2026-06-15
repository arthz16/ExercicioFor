int soma = 0;
for (int i = 86; i < 906; i += 2)
{
    Console.WriteLine(i);
    soma = soma + i;
}
Console.WriteLine($"A soma desses numeros sao: {soma}");
