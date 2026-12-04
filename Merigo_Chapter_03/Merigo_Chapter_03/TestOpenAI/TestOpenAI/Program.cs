using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    private static string AiSvCKey = "";
    private static string AiSvcEndpoint = $"https://api.openai.com/v1/chat/completions";

    static async Task Main()
    {
        string userText = "";
        while (userText.ToLower() != "exit")
        {
            Console.WriteLine("Enter your request ('exit' to stop)");
            userText = Console.ReadLine();
            if (userText.ToLower() != "exit")
            {
                // Call function to generate text
                string response = await GenerateText(userText);
                Console.WriteLine("\n Open AI Response:");
                Console.WriteLine(response);
            }

        }

        static async Task<string> GenerateText(string prompt)
        {
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {AiSvCKey}");

            var requestBody = new
            {
                model = "gpt-4o",
                messages = new[]
                {

                new { role = "user", content = prompt }
            },
                max_tokens = 100
            };

            string jsonRequest = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync(AiSvcEndpoint, content);

            if (response.IsSuccessStatusCode)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);
                return doc.RootElement
                          .GetProperty("choices")[0]
                          .GetProperty("message")
                          .GetProperty("content")
                          .GetString();
            }
            else
            {
                return $"Error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
            }
        }
    }
}


