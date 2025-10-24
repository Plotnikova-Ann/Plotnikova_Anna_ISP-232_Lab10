//class Student
//{
//    public string Name; 
//    public int Score;
//}
//List<Student> students = new()
//{
//    new Student { Name = "Андрей", Score = 90 },
//    new Student { Name = "Вика", Score = 78},
//    new Student { Name = "Денис", Score = 84},
//    new Student { Name = "Лена" Score = 95},
//     new Student { Name = "Олег", Store = 65 }
//};
//List<Student> goodStudents = new List<Student>();
//int total = 0;

//foreach (var s in students)
//{
//    total += s.Score;
//    if (s.Score 80)
//            goodStudents.Add(s);
//}
//goodStudents.Sort((a, b) => a.Name.CompareTo(b.Name));
//Console.WriteLine("Студенты с баллом выше 80:");
//foreach (vars in goodStudents)
//{
//    Console.WriteLine($"(s.Name}-{s.Score}");
//}
//Console.WriteLine($"Средний балл: ((double) total / students.Count:F1}");
//public static async Task<string> MakeSoupAsync()
//{
//    Console.WriteLine("Начали варить суп...");
//    await Task.Delay(3000);
//    return "Cyn";
//}
//public static async Task<string> MakeSaladAsync()
//{
//    Console.WriteLine("Начали резать салат...");
//    await Task.Delay(1000);
//    return "Салат";
//}
//public static async Task CookDinnerAsync()
//{

//    Task<string> soupTask MakeSoupAsync();
//    Task<string> saladTask MakeSaladAsync();
//    string soup await soupTask;
//    string salad await saladTask;
//    Console.WriteLine($"Готово: {soup} и {salad}");
//}
//static async Task Main()
//{
//    Console.WriteLine("Начинаем готовить ужин...");
//    await CookDinnerAsync();
//    Console.WriteLine("Ужин готов!");
//}
//static void Main(string[] args)
//{

//    Func<int, int, int> sum = (a, b) => a + b;
//    Console.WriteLine(sum(3, 7));
//}
//static void Main(string[] args)
//{
//    Func<int, string> numberToWord = num =>
//    {
//        switch (num)
//        {
//            case 1: return "один";
//            case 2: return "два";
//            default: return "много";
//        }
//    };
//    Console.WriteLine(numberToWord(2));
//}
//delegate int MathOperation(int a, int b);
//static void Main(string[] args)
//{
//    MathOperation add = (a, b) => a + b;
//    Console.WriteLine(add(2, 3));
//}
//static IEnumerable<string> WaitCoroutine()
//{
//    yield return "Ждём... 1 секунда";
//    yield return "Ждём... 2 секунды";
//}
//static void Main(string args)
//{
//    foreach var step in WaitCoroutine()) {
//        Console.WriteLine(step);
//        Thread.Sleep(1000);
//    }
//    Console.WriteLine("Готово!");
//    static async Task Main()
//    {
//        Console.WriteLine("Ждём... 2 секунды");
//        await Task.Delay(2000);
//        Console.WriteLine("Готово!");
//    }
//}
