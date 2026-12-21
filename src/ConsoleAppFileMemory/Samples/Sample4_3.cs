using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFileMemory.Samples;

public static class Sample4_3
{
    public static async Task ProfileMemoryApp()
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "deepseek/deepseek-v4.1-flash";
        //var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";

        var studentId = "S-4471";
        File.Delete($"student-memory-{studentId}.json");

        var chatClient = new OpenAIClient(
            new ApiKeyCredential(apiKey),
            new OpenAIClientOptions { Endpoint = new Uri(endpoint) }
        )
            .GetChatClient(model)
            .AsIChatClient();

        var memory = new StudentProfileMemory(chatClient, studentId);

        var instructions = """
Вы — куратор онлайн-курса. Составляя план занятий, всегда учитывайте
известные предпочтения студента. Отвечайте кратко и только по-русски.
""";

        var tutor = chatClient.AsAIAgent(
            new ChatClientAgentOptions 
            { 
                Name = "CourseTutor",
                ChatOptions = new() { Instructions = instructions },
                AIContextProviders = [memory],
            }            
            );

        Console.WriteLine("**** Сентябрь: Куратор узнает предпочтения ****");

        var september = await tutor.CreateSessionAsync();

        string turn1 = """
Дай план по модулю M-02. На будущее: мой студенческий S-4471,
я всегда прошу текстовые конспекты вместо видео и занимаюсь по вечерам.
""";

        Console.WriteLine($"Студент: {turn1}");
        var reply1 = await tutor.RunAsync(turn1, september);
        Console.WriteLine($"Куратор: {reply1.Text}\n");
        
        Console.WriteLine("**** Декабрь: новая сессия - истории нет, а память есть ****\n");

        AgentSession december = await tutor.CreateSessionAsync();

        string turn2 = "Составь план по модулю M-05 на следующую неделю.";
        var reply2 = await tutor.RunAsync(turn2, december);
        Console.WriteLine($"Куратор: {reply2.Text}\n");

        Console.WriteLine("[ДИАГНОСТИКА] Файл памяти:");

        foreach (var fact in memory.Load())
        {
            Console.WriteLine($"- {fact}");
        }
    }
}
