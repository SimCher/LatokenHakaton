namespace LatokenHakaton.Clients;

public interface ICryptoApiClient
{
    Task<double[][]?> GetPricesAsync(string ticker);
}