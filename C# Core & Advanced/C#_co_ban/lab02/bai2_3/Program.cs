// đổi số giây định dạng h:mm:ss

Console.Write("Nhap vao so giay: ");
int totalSeconds = Convert.ToInt32(Console.ReadLine());

int hours = totalSeconds / 3600;
int minutes = (totalSeconds % 3600) / 60;
int seconds = totalSeconds % 60;

Console.WriteLine($"Thoi gian: {hours:D2}:{minutes:D2}:{seconds:D2}");