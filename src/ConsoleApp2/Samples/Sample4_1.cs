using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConsoleApp2.Samples;

public static class Sample4_1
{
    public static async Task MemoryInSessionSample()
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";

        var instructions = """
Вы — куратор онлайн-курса, принимаете работы студентов.
Отвечайте коротко и запоминайте, что именно студент сдал.
Отвечайте только по-русски.
""";

        var tutorAgent = new OpenAIClient(
            new ApiKeyCredential(apiKey),
            new OpenAIClientOptions { Endpoint = new Uri(endpoint) }
        )
            .GetChatClient(model)
            .AsIChatClient()
            .AsAIAgent(name: "CourceTutor", instructions: instructions);

        Console.WriteLine($"Агент {tutorAgent.Name} на связи");

        var visit = await tutorAgent.CreateSessionAsync();

        var turn1 = "Сдаю проект по модулю M-02 и конспект по модулю M-03.";
        Console.WriteLine($"Студент: {turn1}");
        var reply1 = await tutorAgent.RunAsync(turn1, visit);
        Console.WriteLine($"Куратор: {reply1.Text}\n");

        string turn2 = "Напомните, что я вам сдавал?";
        Console.WriteLine($"Студент: {turn2}");

        var reply2 = await tutorAgent.RunAsync(turn2, visit);
        Console.WriteLine($"Куратор: {reply2.Text}\n");

        var stranger = await tutorAgent.CreateSessionAsync();

        Console.WriteLine($"Студент (в новой сессии): {turn2}");
        var reply3 = await tutorAgent.RunAsync(turn2, stranger);
        Console.WriteLine($"Куратор: {reply3.Text}");

    }
}
