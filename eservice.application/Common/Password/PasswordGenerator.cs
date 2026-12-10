using System.Security.Cryptography;

namespace Services.Password;

public static class PasswordGenerator
{
    private static readonly char[] Punctuations = "!@#$%^&*()_-+=[{]}})>|./?".ToCharArray();

    public static string Generate(int length, int numberOfNonAlphanumericCharacters)
    {
        if (length < 1 || length > 128)
        {
            throw new ArgumentException(nameof(length));
        }

        if (numberOfNonAlphanumericCharacters > length || numberOfNonAlphanumericCharacters < 0)
        {
            throw new ArgumentException(nameof(numberOfNonAlphanumericCharacters));
        }

        using (var rng = RandomNumberGenerator.Create())
        {
            var byteBuffer = new byte[length];

            rng.GetBytes(byteBuffer);

            var count = 0;
            var characterBuffer = new char[length];

            for (var iter = 0; iter < length; iter++)
            {
                var i = byteBuffer[iter] % 87;

                if (i < 10)
                {
                    characterBuffer[iter] = (char)('0' + i);
                }
                else if (i < 36)
                {
                    characterBuffer[iter] = (char)('A' + i - 10);
                }
                else if (i < 62)
                {
                    characterBuffer[iter] = (char)('a' + i - 36);
                }
                else
                {
                    characterBuffer[iter] = Punctuations[i - 62];
                    count++;
                }
            }

            if (count >= numberOfNonAlphanumericCharacters)
            {
                return new string(characterBuffer);
            }

            int j;
            var rand = new Random();

            for (j = 0; j < numberOfNonAlphanumericCharacters - count; j++)
            {
                int k;
                do
                {
                    k = rand.Next(0, length);
                } while (!char.IsLetterOrDigit(characterBuffer[k]));

                characterBuffer[k] = Punctuations[rand.Next(0, Punctuations.Length)];
            }

            return new string(characterBuffer);
        }
    }

    public static string GetTemplateOfPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password cannot be empty");

        var template = $@"
<br>
<div style=""text-align:center;font-family:Arial, Helvetica, sans-serif;"">
    
    <p style=""font-size:16px;color:#333;margin-bottom:10px;"">
        Your new password is:
    </p>

    <div style=""
        display:inline-block;
        background-color:#f2f2f2;
        padding:12px 20px;
        border-radius:6px;
        font-size:18px;
        font-weight:bold;
        color:#1a73e8;
        letter-spacing:1px;
    "">
        {System.Net.WebUtility.HtmlEncode(password)}
    </div>

    <p style=""font-size:12px;color:#777;margin-top:10px;"">
        Please change your password after first login.
    </p>

</div>
<br>";

        return template;
    }
}
