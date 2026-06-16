using System.Xml.Serialization;

int contador = 0, SP = 0, SN = 0, R;
for (contador = 1; contador <= 50; contador++)
{
    Console.WriteLine($"Digte o {contador}° número:");
    R = int.Parse(Console.ReadLine());

    if( R > 0)
    {
        SP += R;
    }else if( R <= 0)
    {
        SN++;
    }
}
Console.WriteLine($"A soma dos números positivos e: {SP}");
Console.WriteLine($"A Quantidade de valores negativo: {SN}");