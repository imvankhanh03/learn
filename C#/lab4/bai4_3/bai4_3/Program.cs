using bai4_3;

Student s = new Student
{
    Name = "Nguyen Van Khanh",
    PhoneNumber = "0901234567",
    EmailAddress = "khanh@example.com",
    Program = "Computer Science"
};
Faculty f = new Faculty
{
    Name = "Tran Minh",
    PhoneNumber = "0912345678",
    EmailAddress = "minh@uni.edu.vn",
    Department = "IT",
    Salary = 20000,
    DateHired = DateTime.Today.AddYears(-5),
    OfficeHours = "Mon-Wed 9:00-11:00",
    Rank = "Senior Lecturer"
};

Staff st = new Staff
{
    Name = "Le Hoa",
    PhoneNumber = "0987654321",
    EmailAddress = "hoa@uni.edu.vn",
    Department = "HR",
    Salary = 15000,
    DateHired = DateTime.Today.AddYears(-6),
    Title = "HR Manager"
};

Console.WriteLine(s);
Console.WriteLine($"{f} | Bonus: {f.CalculateBonus()} | Vacation: {f.CalculateVacation()} weeks");
Console.WriteLine($"{st} | Bonus: {st.CalculateBonus()} | Vacation: {st.CalculateVacation()} weeks");
        