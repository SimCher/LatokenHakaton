using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LatokenHakaton.Clients;

/// <summary>
/// API-клиент для работы с ИИ
/// </summary>
public class AiApiClient(HttpClient httpClient, string apiKey, string apiUrl) : IAiApiClient
{
    private string GetContent(string news, string ticker)
    {
        return string.IsNullOrEmpty(news) 
            ? $"Напиши возможные изменения стоимости криптовалюты {ticker}" 
            : $"Объясни почему цена {ticker} снизилась или увеличилась на основании новостей: {news}";
    }
    
    /// <summary>
    /// Выдаёт ответы чат-бота в зависимости от новостей или общих случаев (если новости не были получены)
    /// </summary>
    public async Task<string> AnalyzeNewsAsync(string ticker, string news)
    {
        var requestBody = new
        {
            model = "mistral-large-latest",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = GetContent(news, ticker)
                }
            }
        };

        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        
        var jsonContent =
            new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync(apiUrl, jsonContent);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JObject.Parse(responseContent);

        return result["choices"]?[0]?["message"]?["content"]?.ToString() ?? "Не удалось проанализировать новости.";
    }
}