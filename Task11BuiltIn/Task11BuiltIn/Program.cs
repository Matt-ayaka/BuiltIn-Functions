double score = 49.4;

int roundedScore = (int)Math.Round(score);

if (roundedScore >= 50)
{
    Console.WriteLine("Pass");
}
else
{
    Console.WriteLine("Fail");
}