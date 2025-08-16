namespace LatokenHakaton.Services;

public interface ICryptoPriceService
{
    Task<string[]> GetPriceChangeAsync(string ticker);
}