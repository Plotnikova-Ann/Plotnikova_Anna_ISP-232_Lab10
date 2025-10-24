//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//class Program
//{
//    static void AnonymousTypes()
//    {
//        Console.WriteLine();
//        var person = new { Name = "Анна", Age = 25, City = "Москва" };
//        Console.WriteLine($"Имя: {person.Name}, Возраст: {person.Age}, Город: {person.City}");
//        var products = new[]
//        {
//            new { Name = "Молоко", Price = 59.99, Category = "Продукты" },
//            new { Name = "Ноутбук", Price = 49990.00, Category = "Электроника" },
//            new { Name = "Щётка для зубов", Price = 120.50, Category = "Гигиена" }
//        };
//        Console.WriteLine("\nСписок товаров:");
//        foreach (var product in products)
//        {
//            Console.WriteLine($"{product.Name} ({product.Category}) - {product.Price} руб.");
//        }
//    }
//}
//static void Main(string args)
//{
//    Dog dog = new Dog { Name = "Бобик" };
//    Cat cat = new Cat { Name = "Мурка" };
//    dog.Info();
//    dog.MakeSound();
//    cat.Info();
//    cat.MakeSound();
//}
//static void Main(string[] args)
//{
//    int Square(int x)
//    {
//        return x * x;
//    }
//Console.WriteLine(Square(5));
//Func<int, int> square = x => x * x;
//Console.WriteLine(square(5)); 
//}
//public class Button
//{
//    public event Action OnClick;
//    public void Click()
//    {
//        OnClick?.Invoke();
//    }
//}
//static void Main(string[] args)
//{
//    Button button = new Button();
//    button.OnClick += () => Console.WriteLine("Кнопка нажата!");
//    button.Click();
//}
//static void Main(string args)
//{
//    List<ISound> sounds = new List<ISound> {
//        new Bird(),
//        new Phone()
//    };
//    foreach (var sound in sounds)
//        sound.MakeSound();
//}
//static void Main(string[] args)
//{
//}
//static async Task BoilWaterAsync()
//{
//    Console.WriteLine("1. Включили чайник...");
//    await BoilWaterAsync();
//    Console.WriteLine("2. Кипятим воду (ждём 3 секунды)...");
//    await Task.Delay(3000);
//    Console.WriteLine("... вода закипела!");
//    Console.WriteLine("3. Режем лимон (ждём 2 секунды)...");
//    await Task.Delay(2000);
//    Console.WriteLine("... лимон порезан!");
//    await Task.Delay(2000);
//    Console.WriteLine("4. Завариваем чай с лимоном!");
//}
//using System.Collections.Generic;
//static IEnumerable<int> GenerateNumbers()
//{

//    Console.WriteLine("Начинаем генерацию...");
//    yield return 1;
//    Console.WriteLine("Пауза...");
//    yield return 2;
//    Console.WriteLine("И ещё раз...");
//    yield return 3;
//    Console.WriteLine("Готово!");
//}
//static void Main(string[] args)
//{
//    foreach (int number in GenerateNumbers())
//    {
//    }
//    Console.WriteLine($"Получено число: {number}");

//}
//using System;
//List<int> numbers = new List<int> { 5, 2, 9, 4, 7, 3, 8, 23, 45, 12, 34, 13, 98, 67, 56, 99 };
//List<int> evenNumbers = new List<int>();
//foreach (var num in numbers)

//{
//    if (num % 2 == 0)
//        evenNumbers.Add(num);
//}
//List<int> multiplied = new List<int>();
//foreach (var num in evenNumbers)
//{

//    multiplied.Add(num * 10);
//}
//multiplied.Sort((a, b) => b.CompareTo(a));
//Console.WriteLine("Результат (без LINQ): "); foreach (var num in multiplied)
//{

//    Console.WriteLine(num);
//}

//using System.Linq;
//var result = numbers
//   .Where(n=n%2==0) 
//   .Select(n => n 10)
//   .OrderByDescending(n => n); 
//Console.WriteLine("Результат (с LINQ): ");
//foreach (var num in result)
//{
//    Console.WriteLine(num);
//}
//List<string> names=new List<string> { "Анна", "Иван", "Мария", "Пётр" };
//List<string> longNames = new List<string>();
//foreach (var name in names)
//{
//    if (name.Length > 4) LongNames.Add(name);
//}
//foreach (var name in longNames)
//{
//    Console.WriteLine(name);
//}
//var linqLongNames = names.Where(name => name. Length > 4);
//foreach (var name in linqLongNames)
//{
//    Console.WriteLine(name);
//}
//List<int> nums = new List<int> { 10, 5, 20, 3 };
//int min = nums[0];
//foreach (var num in nums)
//{
//    if (num<min)
//        min=num;
//}
//Console.WriteLine($"\nМинимальное число (без LINQ): {min}");
//List<int> nums = new List<int> { 10, 5, 20, 3 };
//int linqMin = nums.Min();
//Console.WriteLine($"Минимальное число (c LINQ): {linqMin}");
//List<int> numbers = new List<int> { 1, 2, 3, 4 };
//List<int> squares = new List<int>();
//foreach (var num in numbers)
//{
//    squares.Add(num * num);
//}
//Console.WriteLine("\nКвадраты чисел (без LINQ): ");
//Console.WriteLine(string.Join(",", squares));
//var linqSquares = numbers.Select(n => n * n); 
//Console.WriteLine("Квадраты чисел (с LINQ): ");
//Console.WriteLine(string.Join(",", linqSquares));

//static void Main(string[] args)
//{
//    Arena arena = new();
//    arena.AddUnit(new Warrior("Рагнар"));
//    arena.AddUnit(new Mage("Гендальф"));
//    arena.AddUnit(new Archer("Леголас"));
//    arena.StartBattle();
//}