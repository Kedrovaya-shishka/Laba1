//Средний уровень. Вариант 19
//Лабораторная 1.1
Console.WriteLine("Введите y: ");
double y = double.Parse(Console.ReadLine());
Console.WriteLine("Введите q: ");
double q = double.Parse(Console.ReadLine());
Console.WriteLine($"E={(Math.Log(0.7 * y + 2 * q)) / (Math.Sqrt(3 * y * y + 0.5 * y + 4))}");
