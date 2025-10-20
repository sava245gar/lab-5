Console.WriteLine("Введите n");
int n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите x");
double x = Convert.ToDouble(Console.ReadLine());
double s = 0;
for (int k = 1; k <= n; k++)
{
    for (int m = k; m <= n; m++)
    {
        s += (x+k)/m;
    }
}
Console.WriteLine(s);