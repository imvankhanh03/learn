using System.Collections;

Hashtable days = new Hashtable
{
    { 1, "MonDay" },
    { 2, "TueDay" },
    { 3, "WednesDay" },
    { 4, "ThursDay" },
    { 5, "FriDay" },
    { 6, "SaturDay" },
    { 7, "SunDay" },
    { 8, "WeekEnd" }
};

// Tìm ngày TueDay
if (days.ContainsValue("TueDay"))
{
    Console.WriteLine("Tim thay ngay 'TueDay' trong Hashtable.");
}
else
{
    Console.WriteLine("Khong tim thay ngay 'TueDay' trong Hashtable.");
}

// In tất cả key và value
Console.WriteLine("\n=== Danh sach cac ngay trong tuan (Key : Value) ===");
foreach (DictionaryEntry entry in days)
{
    Console.WriteLine($"{entry.Key} : {entry.Value}");
}