using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace ConsoleApp1.Samples;

public static class Sample2
{
    public static async Task BasicAgentApp()
    {
        var endpoint = "http://localhost:11434/v1";
        var model = "qwen2.5:latest";
        var apiKey = "ollama";

        var chatClient = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsIChatClient();

        var instructions = """
Вы специалист технической поддержки первой линии.
Отвечайте кратно, профессионально и по делу, как служба технической помощи клиентам. Всегда по-русски.
""";

        var supportAgent = chatClient.AsAIAgent(instructions, "NetworkSupport");

        Console.WriteLine($"Агент: {supportAgent.Name} на звязи");

        var issue = """
При подключении к корпоратичному VPN из кофейни получаю ошибку DNS.
""";
        Console.WriteLine($"Клиент: {issue}");
        var response = await supportAgent.RunAsync(issue);
        Console.WriteLine($"Агент: {response.Text}");

    }
}
