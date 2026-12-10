string[] passwords = { "abc", "secure123", "pass" };
for (int i = 0; i < passwords.Length; i++)
{
    if (passwords.Length>= 6)
    {
        Console.WriteLine("OK");
    }
    else
    {
        Console.WriteLine("Too Short");
    }
}