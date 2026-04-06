using Bookshelf.HttpClients;
using Bookshelf.Services;
using Bookshelf.Validations;

namespace Bookshelf.Middlewares;

public class CountryValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IIpService _ipService;
    private readonly ICacheService _cacheService;
    
    public CountryValidationMiddleware(
        RequestDelegate next,
        IIpService ipService,
        ICacheService cacheService)
    {
        _next = next;
        _ipService = ipService;
        _cacheService = cacheService;
    }

    /// <summary>
    /// Validates if the request comes from a valid country based on IP address.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="ipapiHttpClient">The IPAPI http client.</param>
    public async Task InvokeAsync(
        HttpContext context, 
        IIpapiHttpClient ipapiHttpClient)
    {
        var endpoint = context.GetEndpoint();
        var attribute = endpoint?.Metadata.GetMetadata<RequireCountryAttribute>();

        if (attribute == null)
        {
            await _next(context);
            return;
        }
        
        var country = string.Empty;
        var ip = _ipService.GetIp();
        if (!string.IsNullOrEmpty(ip))
        {
            country = await GetCountryCodeAsync(ip, ipapiHttpClient, _cacheService);
        }
        
        var validCountries = attribute.ValidCountries;
        var isValidCountry = false;
        if (!string.IsNullOrEmpty(country))
        {
            isValidCountry = IsValidCountry(country, validCountries);
        }
        
        if (!isValidCountry)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "Unsupported country"
            });
            return;
        }
        
        await _next(context);
    }

    /// <summary>
    /// Gets the country code for the given IP address, calling ipapi client or using caching to optimize performance.
    /// </summary>
    /// <param name="ip">The IP address to look up.</param>
    /// <param name="ipapiHttpClient">The IPAPI http client.</param>
    /// <param name="cacheService">The cache service.</param>
    /// <returns>The country code for the given IP address, or empty string if not found.</returns>
    private async Task<string> GetCountryCodeAsync(
        string ip, 
        IIpapiHttpClient ipapiHttpClient, 
        ICacheService cacheService)
    {
        string country;
        var cachedCountry = await cacheService.GetRedisStringAsync(ip);
        if (!string.IsNullOrEmpty(cachedCountry))
        {
            country = cachedCountry;
        }
        else
        {
            country = await ipapiHttpClient.GetCountryFromIpAsync(ip);
            if (!string.IsNullOrEmpty(country))
            {
                country = country.ToUpper();
                await cacheService.SetRedisStringAsync(ip, country, 12);
            }
        }
        return country;
    }

    /// <summary>
    /// Checks if the given country code corresponds to Greece.
    /// </summary>
    /// <param name="country">The country code to check.</param>
    /// <param name="validCountries">The set of valid countries</param>
    /// <returns>True if the country is a valid country, otherwise false.</returns>
    private bool IsValidCountry(string country, HashSet<string> validCountries)
    {
        var result = validCountries.Contains(country);
        return result;
    }
}