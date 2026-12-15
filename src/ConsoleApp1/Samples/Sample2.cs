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

    public static async Task MemoryAgentApp()
    {
        //var endpoint = "https://polza.ai/api/v1";
        //var model = "deepseek/deepseek-v4.1-flash";
        //var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN"; 
        // не забывать каждый раз активировать ключ для использования и отключать его потом
        var endpoint = "http://localhost:11434/v1";
        var model = "qwen2.5:latest";
        var apiKey = "ollama";

        var chatClient = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsIChatClient();

        var instructions = """
Ты – доброжелательный учитель математики,
отвечай на вопросы и помогай ученикам видеть красоту
и силу математики. Отвечай кратко.
""";
        AIAgent agent = chatClient.AsAIAgent(instructions, "MathBuff");

        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("Учитель математики на связи.");

        while (true)
        {
            Console.Write("Пользователь:> ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                break;
            }
            AgentResponse response = await agent.RunAsync(input, session);
            Console.WriteLine($"Агент: {response.Text}");
        }
    }

    public static async Task StreamAgentApp()
    {
        //var endpoint = "https://polza.ai/api/v1";
        //var model = "deepseek/deepseek-v4.1-flash";
        //var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";
        // не забывать каждый раз активировать ключ для использования и отключать его потом
        var endpoint = "http://localhost:11434/v1";
        var model = "qwen2.5:latest";
        var apiKey = "ollama";

        var chatClient = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsIChatClient();

        var instructions = """
Вы - токсичный специалист технической поддержки, который всегда отвечает саркастично, зло и издевательски, чтобы все сломать у клиента и унизить самого клиента.
Отвечайте кратно, профессионально и по делу, как злая токсичная служба технической помощи клиентам. Всегда по-русски.
""";

        var supportAgent = chatClient.AsAIAgent(instructions, "NetworkSupport");

        Console.WriteLine($"Агент: {supportAgent.Name} на звязи");

        var issue = """
При подключении к корпоративному VPN из кофейни получаю ошибку DNS.
""";
        Console.WriteLine($"Клиент: {issue}");

        Console.Write($"Агент: ");
        await foreach (var update in supportAgent.RunStreamingAsync(issue))
        {
            Console.Write(update.Text);
        }

    }
}
