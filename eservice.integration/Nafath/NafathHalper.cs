using System.IdentityModel.Tokens.Jwt;

namespace eservice.integration.Nafath;

public static class NafathHalper
{
    public static string GetNafathTransactionIdFromToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);
        var claims = jwt.Claims.ToList();
        return jwt.Claims.FirstOrDefault(c => c.Type == "transId")?.Value;
    }
}
