namespace Bookshelf.HttpClients;

public interface IIpapiHttpClient
{
    /// <summary>
    /// Gets the country code from based on the IP address.
    /// </summary>
    /// <param name="ip">The IP address to look up.</param>
    /// <returns>The country code as string or empty string if not found. </returns>
    Task<string> GetCountryFromIpAsync(string ip);
}

public class IpapiHttpClient : IIpapiHttpClient
{
    /// <inheritdoc/>
    public async Task<string> GetCountryFromIpAsync(string ip)
    {
        try
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "Bookshelf-API");
            
            var response = await client.GetAsync($"https://ipapi.co/{ip}/country");
            var content = await response.Content.ReadAsStringAsync();

            return response.IsSuccessStatusCode
                ? content
                : string.Empty;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return string.Empty;
        }
    }
}