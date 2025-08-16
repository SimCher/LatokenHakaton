using LatokenHakaton.Clients;

namespace LatokenHakaton.Services;

public class CryptoPriceService(ICryptoApiClient cryptoApiClient) : ICryptoPriceService
{
    /// <summary>
    /// Вычисляет процент изменения, основываясь на данных, полученных с API криптоисточника
    /// </summary>
    public async Task<string[]> GetPriceChangeAsync(string ticker)
    {
        var prices = await cryptoApiClient.GetPricesAsync(ticker);

        var past = prices[^1][1];
        var current = prices[0][1];
        //оценка динамики цен на основе последнего и первого значения
        var change = (past - current) / current * 100;
        
        return [past.ToString("0.00"), current.ToString("0.00"), change.ToString("0.00")];
    }
}