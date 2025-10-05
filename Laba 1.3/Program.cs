//Лабораторная 1.3
//Средний уровень. Вариант 3.6
Console.WriteLine("Введите номер места: ");
int seat = int.Parse(Console.ReadLine());
int coupe = (seat - 1) / 4 + 1;
Console.WriteLine($"Номер места {seat} находится в купе номер {coupe}");