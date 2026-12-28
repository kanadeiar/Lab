using OpenAI;
using Microsoft.Agents.AI;
using OpenAI.Chat;
using System.ClientModel;

namespace ConsoleApp1.Samples;

public static class Sample1
{
    public static async Task LocalEasySample()
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_YNAP8GMFkvfdrZJD4Jfkg5CW8UsGEWiS";
        //var endpoint = "http://localhost:11434/v1";
        //var model = "qwen2.5:latest";
        //var apiKey = "ollama";

        var aiAgent = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsAIAgent(instructions: "Вы - дружелюбный помощник. Отвечаете кратко и всегда по-русски");
        //.AsAIAgent(instructions: "Вы - токсичный агент, который всегда отвечает саркастично и всегда по русски");

        while (true)
        {
            var question = ConsoleHelper.ReadLineFromConsole("Вопрос");
            if (string.IsNullOrEmpty(question))
                break;

            try
            {
                var answer = await aiAgent.RunAsync(question);
                ConsoleHelper.PrintLine($"Ответ: {answer}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintLine($"Ошибка: {ex}");
            }
        }
    }
}
