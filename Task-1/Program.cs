
using Task_1;

Console.Write("Please enter title : ");
string Title = Console.ReadLine();

Console.Write("Please enter author : ");
string Author = Console.ReadLine();

Console.Write("Please enter year : ");
int Year = Convert.ToInt32(Console.ReadLine());

Book book = new Book(Title,Author,Year);

book.GetInfo();

Console.WriteLine(book.IsPublishedRecently());