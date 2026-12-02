int a;
int b;

a = Int32.Parse(Console.ReadLine());
b = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("2 số vừa nhập là {0} và {1}", a, b);

Console.WriteLine("{0} > {1} = {2}", a, b, a > b);
Console.WriteLine("{0} < {1} = {2}", a, b, a < b);
Console.WriteLine("{0} >= {1} = {2}", a, b, a >= b);
Console.WriteLine("{0} <= {1} = {2}", a, b, a <= b);
Console.WriteLine("{0} == {1} = {2}", a, b, a == b);
Console.WriteLine("{0} != {1} = {2}", a, b, a != b);
Console.WriteLine("{0} ^ {1} = {2}", a, b, a ^ b);
Console.WriteLine("{0} >> {1}= {2}", a, b, a >> b);
Console.WriteLine("{0} << {1}= {2}", a, b, a << b);
Console.WriteLine("{0} & {1}= {2}", a, b, a & b);
Console.WriteLine("{0} | {1}= {2}", a, b, a | b);