namespace LatokenHakaton.Clients;

public interface INewsApiClient
{
    Task<string> GetNewsAsync(string ticker);
}