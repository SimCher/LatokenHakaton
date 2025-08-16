using Newtonsoft.Json.Linq;

namespace LatokenHakaton.Clients;

public class CryptoApiClient(HttpClient httpClient, string coinApiUrl) : ICryptoApiClient
{
    public async Task<double[][]?> GetPricesAsync(string ticker)
    {
        var response = await httpClient.GetStringAsync(string.Format(coinApiUrl, ticker));
        var data = JObject.Parse(response);
        return data["prices"]?.ToObject<double[][]>();
    }
}