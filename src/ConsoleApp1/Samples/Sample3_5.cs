using Microsoft.Extensions.AI;
using OpenAI;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace ConsoleApp1.Samples;


public static class Sample3_5
{
    public static async Task HumanApprovalApp()
    {
        //var endpoint = "https://polza.ai/api/v1";
        //var model = "qwen/qwen3.5-9b";
        //var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";
        var endpoint = "http://localhost:11434/v1";
        var model = "qwen2.5:latest";
        var apiKey = "ollama";

        var publishModule = AIFunctionFactory.Create(CourseToolsHumanApproval.PublishModule);
        var guardedPublishModule = new ApprovalRequiredAIFunction(publishModule);

        var agent = new OpenAIClient(
            new ApiKeyCredential(apiKey), 
            new OpenAIClientOptions { Endpoint = new Uri(endpoint) }
        )
            .GetChatClient(model)
            .AsIChatClient()
            .AsAIAgent(
                name: "ReleaseManager",
                instructions: """
                Вы - ассистент выпускающего редактора онлайн-курса.
                Описываете модули курса по просьбе продюссера.
                Вызывайте инструмент, только если пользователь назвал
                название модуля. Отвечайте по русски кратко и по делу.
                """,
                tools: [guardedPublishModule]
            );

        var session = await agent.CreateSessionAsync();

        Console.WriteLine($"Агент {agent.Name} на связи");

        string request = "Опубликуй модуль M-03 для всех студентов.";
        Console.WriteLine($"Продюсер: {request}");
        
        var response = await agent.RunAsync(request, session);

        var approvalRequests = response
          .Messages.SelectMany(msg => msg.Contents)
          .OfType<ToolApprovalRequestContent>()
          .ToList();

        if (approvalRequests.Count == 0)
        {
            Console.WriteLine($"Агент: {response.Text}");
            return;
        }

        var toolApproval = approvalRequests[0];
        var toolCall = (FunctionCallContent)toolApproval.ToolCall;

        Console.WriteLine($"\n[Контроль] Агент просит разрешение вызвать >> {toolCall.Name}");
        Console.WriteLine($"[Контроль] С аргументами >> {JsonSerializer.Serialize(toolCall.Arguments)}");

        Console.Write("[Контроль] Одобряете? Y|N: ");

        bool isApproved = Console.ReadLine()?.Trim().ToUpper() == "Y";

        var decision = new ChatMessage(
          ChatRole.User,
          [toolApproval.CreateResponse(isApproved)]
        );

        response = await agent.RunAsync(decision, session);

        Console.WriteLine(
            isApproved
            ? "[Контроль] Публикация одобрена."
            : "[Контроль] Публикация отклонена."
        );

        if (!string.IsNullOrWhiteSpace(response.Text))
        {
            Console.WriteLine($"Агент: {response.Text}");
        }

    }
}

static class CourseToolsHumanApproval
{
    [Description(
      """
      Открывает модуль курса всем студентам по его коду.
      Действие необратимо: после публикации студенты видят модуль.
      """
    )]
    public static string PublishModule(
      [Description("Код модуля 'M-' и две цифры, например M-03")] string moduleId
    )
    {
        Console.WriteLine(
          $"\n[ПЛАТФОРМА] Модуль {moduleId} открыт для всех студентов.\n"
        );

        return $"УСПЕХ: модуль {moduleId} опубликован.";
    }
}
