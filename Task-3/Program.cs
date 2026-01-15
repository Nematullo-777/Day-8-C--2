
using Task_3;

Console.Write("Day : ");
int Day = Convert.ToInt32(Console.ReadLine());

Console.Write("Month : ");
int Month = Convert.ToInt32(Console.ReadLine());

Console.Write("Year : ");
int Year = Convert.ToInt32(Console.ReadLine());

Date date = new(Day,Month,Year);

Console.WriteLine(date.ToString());