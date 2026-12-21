using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppStudentCard.Samples;

public static class Sample4_2
{
    public static async Task StudentCardSample()
    {

        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";

        var chatClient = new OpenAIClient(
            new ApiKeyCredential(apiKey),
            new OpenAIClientOptions { Endpoint = new Uri(endpoint) }
        ).GetChatClient(model);

        var instructions = """
Вы — куратор онлайн-курса. Помогаете студентам подбирать материалы.
Отвечайте кратко и на русском языке. Не выдумывайте факты.
""";

        var tutor = chatClient.AsAIAgent(
            new ChatClientAgentOptions
            {
                Name = "CourseTutor",
                ChatOptions = new() { Instructions = instructions },
                AIContextProviders = [new StudentCardProvider(chatClient.AsIChatClient())],
            }
        );

        var session = await tutor.CreateSessionAsync();

        Console.WriteLine(">>> Свежая сессия: карточка пуста\n");

        var turn1 = "Посоветуй, что мне изучать дальше.";
        Console.WriteLine($"Студент: {turn1}");
        Console.WriteLine($"Куратор: {(await tutor.RunAsync(turn1, session)).Text}\n");

        var turn2 = "Меня зовут Серёжа, интересуюсь разработкой AI-агентов.";
        Console.WriteLine($"Студент: {turn2}");
        Console.WriteLine($"Куратор: {(await tutor.RunAsync(turn2, session)).Text}\n");

        var savedSession = await tutor.SerializeSessionAsync(session);

        Console.WriteLine(">>> Новый день: сессия воскрешена из JSON\n");

        var resumedSession = await tutor.DeserializeSessionAsync(savedSession);

        var turn3 = "Напомни, какая тема мне интересна?";
        Console.WriteLine($"Студент: {turn3}");
        Console.WriteLine(
          $"Куратор: {(await tutor.RunAsync(turn3, resumedSession)).Text}\n"
        );

        var cardProvider = tutor.GetService<StudentCardProvider>();
        StudentCard? card = cardProvider?.GetCard(resumedSession);

        Console.WriteLine("[ДИАГНОСТИКА] Читаем компонент памяти напрямую:");
        Console.WriteLine($"Имя в карточке: {card?.StudentName}");
        Console.WriteLine($"Тема в карточке: {card?.FavoriteTopic}");
    }
}
