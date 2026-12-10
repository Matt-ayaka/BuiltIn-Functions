string name = "alex";

double mark = 50.2;

int roundedMark = (int)Math.Round(mark);

Console.WriteLine(name.ToUpper());

if (roundedMark >= 50)
{
    Console.WriteLine("Pass");
}
else
{
    Console.WriteLine("Fail");
}