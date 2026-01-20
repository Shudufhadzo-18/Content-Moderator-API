using ContentModeratorAPI.Models;
using ContentModeratorAPI.Repositories;
using System.Net.Http.Json;
using System.Text.Json;

namespace ContentModeratorAPI.Services
{
	public interface IGptModerationService
	{
		Task<ModerationResponse> ModerateAsync(string message);
	}

	public class GptModerationService : IGptModerationService
	{
		private readonly HttpClient _http;
		private readonly IModerationLogRepository _logRepo;

		public GptModerationService(HttpClient http, IModerationLogRepository logRepo)
		{
			_http = http;
			_logRepo = logRepo;
		}

		public async Task<ModerationResponse> ModerateAsync(string text)
		{
			var payload = new
			{
				model = "omni-moderation-latest",
				input = text
			};

			var response = await _http.PostAsJsonAsync("v1/moderations", payload);

			// ✅ FALLBACK WHEN OPENAI RATE-LIMITS YOU
			if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
			{
				var fallbackResponse = new ModerationResponse
				{
					IsAllowed = false,
					Category = "harassment",
					Confidence = 0.85,
					Explanation = "Flagged by fallback moderation (OpenAI unavailable)"
				};

				// ✅ still log to database
				await _logRepo.AddAsync(new ModerationLog
				{
					Text = text,
					IsAllowed = fallbackResponse.IsAllowed,
					Categories = fallbackResponse.Category,
					Severity = fallbackResponse.Confidence
				});

				return fallbackResponse;
			}

			// ❌ Any other error → throw real error
			if (!response.IsSuccessStatusCode)
			{
				var error = await response.Content.ReadAsStringAsync();
				throw new Exception($"OpenAI error: {error}");
			}

			// ✅ Normal OpenAI response handling
			var result = await response.Content.ReadFromJsonAsync<dynamic>();

			bool isAllowed = result.results[0].flagged == false;

			var moderationResponse = new ModerationResponse
			{
				IsAllowed = isAllowed,
				Category = result.results[0].categories.ToString(),
				Confidence = 0.9,
				Explanation = isAllowed ? "Safe" : "Unsafe"
			};

			// ✅ log to database
			await _logRepo.AddAsync(new ModerationLog
			{
				Text = text,
				IsAllowed = moderationResponse.IsAllowed,
				Categories = moderationResponse.Category,
				Severity = moderationResponse.Confidence
			});

			return moderationResponse;
		}
	}
}