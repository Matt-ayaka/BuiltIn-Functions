bool isStrong = false;

while (!isStrong)
{
    Console.WriteLine("Enter Password");
    string password = Console.ReadLine().ToUpper();
    if (password.Length < 8)
    {
        Console.WriteLine("Password is weak");
        Console.WriteLine("Create new password");
    }
    else
    {
        Console.WriteLine("Your Password is Good!");
        isStrong = true;
    }
}