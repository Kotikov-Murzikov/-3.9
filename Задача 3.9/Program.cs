
Console.Write("Введите число прошедших секунд: ");
double y = Convert.ToDouble(Console.ReadLine());

double o;
o = y / 3600;
double p = Math.Round(o, 0);
double q;
q = (y % 3600)/60;
double i = Math.Round(q, 0);
double r;
r = y % 60;
double e = Math.Round(r, 0);

Console.WriteLine($"Прошло: {p} час. {i} мин. {e} сек.");