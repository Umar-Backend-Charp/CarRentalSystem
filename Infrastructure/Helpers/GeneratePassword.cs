namespace Infrastructure.Helpers;

public static class GeneratePassword
{
    public static string GenerateVerificationCode()
    {
        var letters = Enumerable.Range('a', 26).Select(x => (char)x)
            .Concat(Enumerable.Range('A', 26).Select(x => (char)x));

        var digits = Enumerable.Range('0', 10).Select(x => (char)x);

        var symbols = new[] { '!', '?', '#', '$', '%', '*' };
        
        var allChars = letters.Concat(digits).Concat(symbols).ToArray();
        
        var random = new Random();
        var password = new string(Enumerable.Range(0, 12)
            .Select(_ => allChars[random.Next(allChars.Length)])
            .ToArray());
        
        return password;
    }
}