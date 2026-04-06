using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Bookshelf.Utility;

public class JwtGenerator
{
    /// <summary>
    /// Generates a valid JWT token for a developer.
    /// </summary>
    /// <returns>JWT token as a string</returns>
    public static string DeveloperToken()
    {
        var (subject, issuer, audience, credentials) = JwtParameters();
        var (issuedAt, expires) = JwtTimes(0, 2);


        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, subject),
            new Claim(JwtRegisteredClaimNames.Iss, issuer),
            new Claim(JwtRegisteredClaimNames.Aud, audience),
            new Claim("admin", "false"),
            new Claim("role", "developer")
        };

        var token = GenerateToken(issuer, audience, claims, issuedAt, expires, credentials);
        return token;
    }

    /// <summary>
    /// Generates a valid JWT token for a regular user.
    /// </summary>
    /// <returns>JWT token as a string</returns>
    public static string UserToken()
    {
        var (subject, issuer, audience, credentials) = JwtParameters();
        var (issuedAt, expires) = JwtTimes(0, 2);


        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, subject),
            new Claim(JwtRegisteredClaimNames.Iss, issuer),
            new Claim(JwtRegisteredClaimNames.Aud, audience),
            new Claim("admin", "false"),
            new Claim("role", "user")
        };

        var token = GenerateToken(issuer, audience, claims, issuedAt, expires, credentials);
        return token;
    }
    
    public static string UnknownToken()
    {
        var (subject, issuer, audience, credentials) = JwtParameters();
        var (issuedAt, expires) = JwtTimes(0, 2);


        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, subject),
            new Claim(JwtRegisteredClaimNames.Iss, issuer),
            new Claim(JwtRegisteredClaimNames.Aud, audience),
            new Claim("admin", "false"),
            new Claim("role", "unknown")
        };

        var token = GenerateToken(issuer, audience, claims, issuedAt, expires, credentials);
        return token;
    }
    
    /// <summary>
    /// Generates an expired JWT token.
    /// </summary>
    /// <returns>JWT token as a string</returns>
    public static string ExpiredToken()
    {
        var (subject, issuer, audience, credentials) = JwtParameters();
        var (issuedAt, expires) = JwtTimes(-2, -1);
        
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, subject),
            new Claim(JwtRegisteredClaimNames.Iss, issuer),
            new Claim(JwtRegisteredClaimNames.Aud, audience),
            new Claim("admin", "false"),
            new Claim("role", "developer")
        };

        var token = GenerateToken(issuer, audience, claims, issuedAt, expires, credentials);
        return token;
    }

    /// <summary>
    /// Returns common hardcoded JWT parameters.
    /// </summary>
    /// <returns>Tuple containing subject, issuer, audience, and signing credentials</returns>
    private static (string, string, string, SigningCredentials) JwtParameters()
    {
        var subject = "testAuth";
        var key = "this_is_a_secret_key_for_the_bookshelf_api_from_Dimitris";
        var issuer = "BookshelfAuth";
        var audience = "BookshelfApi";

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        return (subject, issuer, audience, credentials);
    }

    /// <summary>
    /// Calculates issued at and expiration times for the JWT.
    /// </summary>
    /// <param name="issuedOffset">Offset for the issued at time</param>
    /// <param name="expirationOffset">Offset for the expiration time</param>
    /// <returns>Tuple containing issued at and expiration times</returns>
    private static (DateTime, DateTime) JwtTimes(double issuedOffset, double expirationOffset)
    {
        var issuedAt = DateTime.UtcNow.AddHours(issuedOffset);
        var expires = DateTime.UtcNow.AddHours(expirationOffset);

        return (issuedAt, expires);
    }

    /// <summary>
    /// Generates the JWT token with the provided parameters.
    /// </summary>
    /// <param name="issuer">The token issuer</param>
    /// <param name="audience">The token audience</param>
    /// <param name="claims">The token claims</param>
    /// <param name="issuedAt">The token issued at time</param>
    /// <param name="expires">The token expiration time</param>
    /// <param name="credentials">The signing credentials</param>
    /// <returns>JWT token as a string</returns>
    private static string GenerateToken(
        string issuer,
        string audience,
        Claim[] claims,
        DateTime issuedAt,
        DateTime expires,
        SigningCredentials credentials)
    {
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: issuedAt,
            expires: expires,
            signingCredentials: credentials
        )
        {
            Payload =
            {
                [JwtRegisteredClaimNames.Iat] = new DateTimeOffset(issuedAt).ToUnixTimeSeconds(),
                [JwtRegisteredClaimNames.Exp] = new DateTimeOffset(expires).ToUnixTimeSeconds()
            }
        };

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}