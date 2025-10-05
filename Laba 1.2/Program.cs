//Лабораторная 1.2
//Средний уровень. Вариант 19
Console.WriteLine("Введите x: ");
double x = double.Parse(Console.ReadLine());
Console.WriteLine("Введите a: ");
double  a = double.Parse(Console.ReadLine());
double p = x * x - (Math.Sqrt(Math.Abs(x)));
double t = x * x + a * a;
double y = x * p * p + (Math.Pow(t, 5));
Console.WriteLine($"y={y:f2}");