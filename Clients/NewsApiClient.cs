using System.Text;
using Newtonsoft.Json.Linq;

namespace LatokenHakaton.Clients;

public class NewsApiClient(HttpClient httpClient, string newsApiUrl, string newsApiKey)
    : INewsApiClient
{
    private readonly StringBuilder _stringBuilder = new();
    public async Task<string> GetNewsAsync(string ticker)
    {
        var from = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
        var requestUrl = string.Format(newsApiUrl, ticker, from, newsApiKey);

        try
        {
            var response = await httpClient.GetStringAsync(requestUrl);
            var data = JObject.Parse(response);
            var articles = data["articles"]?.ToObject<JArray>();

            if (articles == null || !articles.Any())
                return "Нет доступных новостей для указанной криптовалюты.";

            _stringBuilder.Clear();

            var news = articles.Aggregate(_stringBuilder, (current, article) =>
                    current.AppendLine(article["title"]?.ToString() ?? ""))
                .ToString();

            return news;
        }
        catch (Exception e)
        {
            return $"Произошла ошибка с подключением к новостному центру: {e.Message}";
        }
    }
}