int n = 6;

// a)
Console.WriteLine("a)");
for (int i = 1; i <= n; i++)
{
    Console.WriteLine(new string('*', i));
}

// b)
Console.WriteLine("\nb)");
for (int i = 1; i <= n; i++)
{
    Console.WriteLine(new string('$', n - i + 1));
}

// c)
Console.WriteLine("\nc)");
for (int i = 1; i <= n; i++)
{
    string spaces = new string(' ', n - i);
    string stars = new string('*', 2 * i - 1);
    Console.WriteLine(spaces + stars);
}