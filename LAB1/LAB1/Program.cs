Console.WriteLine("Введите e ");
double e = double.Parse(Console.ReadLine());
Console.WriteLine("Введите y ");
double y = double.Parse(Console.ReadLine());
Console.WriteLine("Введите h ");
double h = double.Parse(Console.ReadLine());
double T = Math.Pow(e, y + h) + (Math.Sqrt(Math.Abs(y + 1)));
Console.WriteLine("T = " + T);
