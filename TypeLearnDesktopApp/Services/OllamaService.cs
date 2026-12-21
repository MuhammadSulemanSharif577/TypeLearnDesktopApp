
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TypeLearnDesktopApp.Models;

namespace TypeLearnDesktopApp.Services
{
    public class OllamaService
    {
        private readonly HttpClient _httpClient;

        private const string ModelName = "llama3.2:3b";

        public OllamaService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:11434/"),
                Timeout = TimeSpan.FromMinutes(3)
            };
        }

        public async Task<string> GeneratePassageAsync(
            AIContentRequest request,
            IProgress<string>? progress = null)
        {
            string prompt = $"""
                Generate a typing practice passage with the following requirements:

                Domain: {request.Domain}
                Topic: {request.Topic}
                Difficulty: {request.Difficulty}
                Word Count: Approximately {request.WordCount} words.

                Instructions:
                1. Write clear and meaningful educational content.
                2. Keep vocabulary appropriate for the selected difficulty.
                3. Use proper grammar and punctuation.
                4. Generate paragraphs suitable for typing practice.
                5. Do not include a title or explanation.
                6. Return only the passage text.
                """;

            var payload = new
            {
                model = ModelName,
                prompt = prompt,
                stream = true
            };

            try
            {
                using var httpRequest = new HttpRequestMessage(
                    HttpMethod.Post,
                    "api/generate")
                {
                    Content = JsonContent.Create(payload)
                };

                using var response = await _httpClient.SendAsync(
                    httpRequest,
                    HttpCompletionOption.ResponseHeadersRead);

                response.EnsureSuccessStatusCode();

                await using var stream =
                    await response.Content.ReadAsStreamAsync();

                using var reader = new StreamReader(stream);

                var generatedText = new StringBuilder();

                string? line;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    using JsonDocument document =
                        JsonDocument.Parse(line);

                    JsonElement root = document.RootElement;

                    if (root.TryGetProperty("error", out var error))
                    {
                        throw new Exception(error.GetString());
                    }

                    if (root.TryGetProperty("response", out var content))
                    {
                        string chunk = content.GetString() ?? "";

                        generatedText.Append(chunk);

                        progress?.Report(generatedText.ToString());
                    }

                    if (root.TryGetProperty("done", out var done) &&
                        done.GetBoolean())
                    {
                        break;
                    }
                }

                if (generatedText.Length == 0)
                {
                    throw new Exception(
                        "Ollama did not generate any passage content.");
                }

                return generatedText.ToString().Trim();
            }
            catch (HttpRequestException)
            {
                throw new Exception(
                    "Could not connect to Ollama. Make sure Ollama is running.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception(
                    "Passage generation timed out. Please try again.");
            }
        }
    }
}
