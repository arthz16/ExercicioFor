for (int i = 1; i <= 10; i++)
{
    for (int j = 1; j <= 10; j++) {
        int A = int.Parse(Console.ReadLine());
        int B = int.Parse(Console.ReadLine());
        int modulo = A % B;
        Console.WriteLine(modulo);
    }
}
