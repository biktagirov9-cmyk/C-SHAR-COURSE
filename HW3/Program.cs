using HW3.Task1;
using HW3.Task2;

Console.WriteLine("=== Задача 1: Repository<T> ===\n");

var productRepo = new Repository<Product>();
productRepo.Add(new Product(1, "Laptop", 1500));
productRepo.Add(new Product(2, "Mouse", 25));
productRepo.Add(new Product(3, "Keyboard", 75));
productRepo.Add(new Product(4, "Monitor", 300));

Console.WriteLine($"Всего продуктов: {productRepo.Count}");
Console.WriteLine("\nВсе продукты:");
foreach (var product in productRepo.GetAll())
{
    Console.WriteLine($"  {product}");
}

Console.WriteLine("\nПоиск по Id = 2:");
var foundProduct = productRepo.GetById(2);
Console.WriteLine($"  {foundProduct}");

Console.WriteLine("\nПродукты дороже 1000:");
var expensiveProducts = productRepo.Find(p => p.Price > 1000);
foreach (var product in expensiveProducts)
{
    Console.WriteLine($"  {product}");
}

Console.WriteLine("\nПопытка добавить дубликат (Id = 1):");
try
{
    productRepo.Add(new Product(1, "Duplicate", 999));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  Ошибка: {ex.Message}");
}

Console.WriteLine("\nУдаление продукта с Id = 3:");
bool removed = productRepo.Remove(3);
Console.WriteLine($"  Удалено: {removed}");
Console.WriteLine($"  Осталось продуктов: {productRepo.Count}");

var userRepo = new Repository<User>();
userRepo.Add(new User(1, "alice", "alice@example.com"));
userRepo.Add(new User(2, "bob", "bob@example.com"));
userRepo.Add(new User(3, "charlie", "charlie@example.com"));

Console.WriteLine("\n\nRepository<User> также работает:");
foreach (var user in userRepo.GetAll())
{
    Console.WriteLine($"  {user}");
}

Console.WriteLine("\n\n=== Задача 2: CollectionUtils ===\n");

Console.WriteLine("1. Distinct на int:");
var numbers = new List<int> { 1, 2, 3, 2, 4, 1, 5, 3 };
var distinctNumbers = CollectionUtils.Distinct(numbers);
Console.WriteLine($"  Исходный: [{string.Join(", ", numbers)}]");
Console.WriteLine($"  Distinct: [{string.Join(", ", distinctNumbers)}]");

Console.WriteLine("\n2. Distinct на string:");
var words = new List<string> { "apple", "banana", "apple", "cherry", "banana" };
var distinctWords = CollectionUtils.Distinct(words);
Console.WriteLine($"  Исходный: [{string.Join(", ", words)}]");
Console.WriteLine($"  Distinct: [{string.Join(", ", distinctWords)}]");

Console.WriteLine("\n3. GroupBy - группировка слов по длине:");
var wordList = new List<string> { "cat", "dog", "elephant", "bee", "tiger", "ant" };
var groupedByLength = CollectionUtils.GroupBy(wordList, w => w.Length);
foreach (var group in groupedByLength.OrderBy(g => g.Key))
{
    Console.WriteLine($"  Длина {group.Key}: [{string.Join(", ", group.Value)}]");
}

Console.WriteLine("\n4. Merge - слияние словарей со счётчиками:");
var dict1 = new Dictionary<string, int>
{
    { "apple", 5 },
    { "banana", 3 },
    { "cherry", 2 }
};
var dict2 = new Dictionary<string, int>
{
    { "banana", 7 },
    { "cherry", 1 },
    { "date", 4 }
};
var merged = CollectionUtils.Merge(dict1, dict2, (v1, v2) => v1 + v2);
Console.WriteLine("  Dict1: " + string.Join(", ", dict1.Select(kv => $"{kv.Key}:{kv.Value}")));
Console.WriteLine("  Dict2: " + string.Join(", ", dict2.Select(kv => $"{kv.Key}:{kv.Value}")));
Console.WriteLine("  Merged: " + string.Join(", ", merged.Select(kv => $"{kv.Key}:{kv.Value}")));

Console.WriteLine("\n5. MaxBy - самый дорогой продукт:");
var products = new List<Product>
{
    new Product(10, "Phone", 800),
    new Product(11, "Tablet", 600),
    new Product(12, "Laptop", 1500),
    new Product(13, "Watch", 400)
};
var mostExpensive = CollectionUtils.MaxBy(products, p => p.Price);
Console.WriteLine($"  {mostExpensive}");

Console.WriteLine("\n6. MaxBy на пустой коллекции:");
try
{
    var emptyList = new List<int>();
    CollectionUtils.MaxBy(emptyList, x => x);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  Ошибка: {ex.Message}");
}
