string role = "Admin";

if (role == "Admin")
    Console.WriteLine("Доступ разрешен");

var users = new Dictionary<string, int>();
users["alice"] = 1;


var numbers = new List<int> {
    1, 2, 3, 4, 5
};
if (numbers.Where(n => n > 2).Count() > 0)
{
    Console.WriteLine("Есть элементы больше 2");
}

int[] nums = new int[0];
Console.WriteLine(nums.Length);

string lowerName = role.ToLower();
Console.WriteLine(lowerName);