namespace LatokenHakaton.Clients;

public interface IAiApiClient
{
    Task<string> AnalyzeNewsAsync(string ticker, string news);
}