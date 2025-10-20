Console.WriteLine("Введите n");
int n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите x");
double x  = Convert.ToDouble(Console.ReadLine());
double s = 0;
int k = 1;
while (k <= n)
{
    int m = k;
    while (m <= n)
    {
        s += (x + k) / m;
        m++;
    }
    k++;
}
Console.WriteLine(s);
