using BusesControl.Commons;
using BusesControl.Commons.Notification;
using BusesControl.Commons.Notification.Interfaces;
using BusesControl.Entities.Requests.v1;
using BusesControl.Entities.Responses.v1;
using BusesControl.Filters.Notification;
using BusesControl.Services.v1.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;

namespace BusesControl.Services.v1
{
    public class GenerativeService(
        INotificationContext _notificationContext,
        AppSettings _appSettings,
        ICacheService _cacheService,
        ILogger<GenerativeService> _logger
    ) : IGenerativeService
    {
        public async Task<GenerativePostResponse> Post(GenerativePostRequest request)
        {
            var payload = TemplatePayloadGenerative.GetPayloadSimpleQuestion(request.Content);

            var cacheKey = string.Format("question:{0}", GenerateBase64.Generate(payload));
            var postResponse = await _cacheService.GetAsync<GenerativePostResponse>(cacheKey);
            if (postResponse != null)
            {
                return postResponse;
            }

            var requestBody = new
            {
                contents = new[] { new { parts = new[] { new { text = payload } } } },
                generationConfig = new { temperature = 1, topK = 40, topP = 0.95, maxOutputTokens = 8192, responseMimeType = "text/plain" }
            };

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("x-goog-api-key", _appSettings.GoogleGemini.ApiToken);
            var httpResponse = await httpClient.PostAsJsonAsync($"{_appSettings.GoogleGemini.BaseUrl}/v1beta/models/gemini-3.5-flash-lite:generateContent", requestBody);
            if (!httpResponse.IsSuccessStatusCode)
            {
                _notificationContext.SetNotification(
                    NotificationTitle.InternalError,
                    Message.Generative.Unexpected,
                    StatusCodes.Status500InternalServerError
                );

                _logger.LogError("falha ao enviar a pergunta, detalhes do erro : {0}", await httpResponse.Content.ReadAsStringAsync());

                return default!;
            }

            var jsonResponse = await httpResponse.Content.ReadAsStringAsync();
            var root = JsonDocument.Parse(jsonResponse);
            var contentResponseJson = root.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString()?.Replace("```json", "").Replace("```", "");
            var contentResponse = JsonSerializer.Deserialize<List<string>>(contentResponseJson!);
            if (contentResponse is null)
            {
                _notificationContext.SetNotification(
                    NotificationTitle.InternalError,
                    Message.Generative.Unexpected,
                    StatusCodes.Status500InternalServerError
                );
                return default!;
            }

            postResponse = new GenerativePostResponse
            {
                Content = contentResponse
            };

            await _cacheService.SetAsync(cacheKey, postResponse, TimeSpan.FromMinutes(_appSettings.Redis.Expire));

            return postResponse;
        }
    }
}
