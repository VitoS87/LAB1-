Console.WriteLine("Введите e ");
double e = double.Parse(Console.ReadLine());
Console.WriteLine("Введите y ");
double y = double.Parse(Console.ReadLine());
Console.WriteLine("Введите v ");
double v = double.Parse(Console.ReadLine());
double W = (0.004 * v + Math.Pow(e, 2 * y))/(Math.Pow(e,y/2));
Console.WriteLine("W = " + W);