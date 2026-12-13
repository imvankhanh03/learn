using bai6_3;

List<Car> cars = new List<Car>
{
    new Car { Name = "Toyota Vios", Color = "Red" },
    new Car { Name = "Honda City", Color = "White" },
    new Car { Name = "Mazda 3", Color = "Red" },
    new Car { Name = "Hyundai Accent", Color = "Black" },
    new Car { Name = "Kia K3", Color = "Silver" },
    new Car { Name = "Ford Ranger", Color = "Blue" },
    new Car { Name = "VinFast VF5", Color = "Red" },
    new Car { Name = "Mitsubishi Xpander", Color = "Gray" },
    new Car { Name = "Hyundai Tucson", Color = "White" },
    new Car { Name = "Kia Seltos", Color = "Red" }
};

// Xóa các Car có màu Red
cars.RemoveAll(c => string.Equals(c.Color, "Red", StringComparison.OrdinalIgnoreCase));

// In danh sách các Car còn lại
Console.WriteLine("=== Danh sach Car sau khi xoa mau Red ===");
foreach (var car in cars)
{
    Console.WriteLine(car);
}