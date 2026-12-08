//Mark local variable as const
const string role = "Admin";

// Use string.Equals instead of Equals operator
if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("Доступ разрешен");
}

// Use an overload that has a IEqualityComparer<string> or IComparer<string> parameter
var users = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
{
    ["alice"] = 1,
};
Console.WriteLine($"Пользователей: {users.Count}");

// Count() используется там, где можно было бы использовать Any() для повышения производительности.
var numbers = new List<int> { 1, 2, 3, 4, 5 };
if (numbers.Any(n => n > 2))
{
    Console.WriteLine("Есть элементы больше 2");
}

// Use Array.Empty<T>()
int[] nums = Array.Empty<int>();
Console.WriteLine(nums.Length);

// Use an overload of 'ToLower' that has a 'System.Globalization.CultureInfo' parameter
string lowerName = role.ToLowerInvariant();
Console.WriteLine(lowerName);