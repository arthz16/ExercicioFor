int A = 0;
int B = 1;
int C;

Console.WriteLine(A);
Console.WriteLine(B);

for (int i = 3; i <= 20; i++)
{
    C = A + B;
    Console.WriteLine(C);

    A = B;
    B = C;
}