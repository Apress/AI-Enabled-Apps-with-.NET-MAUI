using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    private static string AiSvCKey = "";
    private static string AiSvcEndpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={AiSvCKey}";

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
               string response=  await GenerateText(userText);
                Console.WriteLine("\n💡 AI Response:");
                Console.WriteLine(response);
            }

        }

             
    }

    static async Task<string> GenerateText(string prompt)
    {
        using HttpClient client = new HttpClient();

        var requestBody = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        string jsonRequest = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await client.PostAsync(AiSvcEndpoint, content);

        if (response.IsSuccessStatusCode)
        {
            string jsonResponse = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(jsonResponse);
            return doc.RootElement
                      .GetProperty("candidates")[0]
                      .GetProperty("content")
                      .GetProperty("parts")[0]
                      .GetProperty("text")
                      .GetString();
        }
        else
        {
            return $"Error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
        }
    }
}
