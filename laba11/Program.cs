using System.Linq;

//  Задание 11.53 
Random rand = new Random();
int[] arr = new int[20];
for (int i = 0; i < arr.Length; i++)
    arr[i] = rand.Next(10, 100);

Console.WriteLine(" Задание 11.53 ");
Console.WriteLine("Исходный массив:");
foreach (int x in arr) Console.Write(x + " ");
Console.WriteLine();

// а) кратные 10 заменить на 0
var a = arr.Select(x => x % 10 == 0 ? 0 : x).ToArray();
Console.WriteLine("а) Кратные 10 -> 0:");
foreach (int x in a) Console.Write(x + " ");
Console.WriteLine();

// б) нечетные *2, четные /2
var b = arr.Select(x => x % 2 != 0 ? x * 2 : x / 2).ToArray();
Console.WriteLine("б) Нечетные*2, четные/2:");
foreach (int x in b) Console.Write(x + " ");
Console.WriteLine();

// в) нечетные элементы -m, элементы с нечетными номерами (1,3,5...) +n
Console.Write("Введите m: ");
int m = int.Parse(Console.ReadLine()!);
Console.Write("Введите n: ");
int n = int.Parse(Console.ReadLine()!);
var c = arr.Select((x, i) => {
    int r = x;
    if (x % 2 != 0) r -= m;
    if ((i + 1) % 2 != 0) r += n; // i+1 — номер с 1
    return r;
}).ToArray();
Console.WriteLine("в) Нечетные -m, нечетные номера +n:");
foreach (int x in c) Console.Write(x + " ");
Console.WriteLine();
Console.WriteLine();

//  Задание 13.18 
Console.WriteLine(" Задание 13.18 ");
Console.WriteLine("Введите 20 стран (Название ЧастьСвета):");
List<Country> countries = new List<Country>();
for (int i = 0; i < 20; i++)
{
    string[] parts = Console.ReadLine()!.ToLower().Split(' ');
    countries.Add(new Country(parts[0], parts[1]));
}

// LINQ: страны в Африке или Азии
var result = countries.Where(c => c.Continent == "африка" || c.Continent == "азия").ToList();

if (result.Any())
{
    Console.WriteLine("Страны в Африке или Азии:");
    foreach (var country in result)
        Console.WriteLine(country.Name);
}
else
    Console.WriteLine("Таких стран нет.");

record class Country(string Name, string Continent);