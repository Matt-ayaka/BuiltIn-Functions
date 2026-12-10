int[] numbers = { 20, 8, 5 };
int max = numbers[0];

for (int i = 1; i < numbers.Length; i++) 
{
    max = Math.Max(max, numbers[i]);
}
Console.WriteLine(max);