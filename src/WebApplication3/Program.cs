

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;
using OpenAI;
using System.ClientModel;
using System.ComponentModel;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();

var endpoint = "https://polza.ai/api/v1";
var model = "deepseek/deepseek-v4.1-flash";
var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";

var chatClient = new OpenAIClient(
    new ApiKeyCredential(apiKey),
    new OpenAIClientOptions { Endpoint = new Uri(endpoint) }
)
    .GetChatClient(model)
    .AsIChatClient();

builder.Services.AddSingleton(chatClient);

var instructions = """
Вы - ассистент выпускающего редактора онлайн-курса.
Описываете модули курса по просьбе продюссера.
Вызывайте инструмент, только если пользователь назвал название модуля. 
Отвечайте по русски кратко и по делу.
""";

var publishModule = AIFunctionFactory.Create(CourseTools.PublishModule);
var guardedPublishModule = new ApprovalRequiredAIFunction(publishModule);

builder.Services.AddSingleton<AIAgent>(sp =>
    sp.GetRequiredService<IChatClient>()
    .AsAIAgent(
        name: "ReleaseManager",
        instructions: instructions,
        tools: [guardedPublishModule]
    )
);


var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost(
    "/api/chat",
    async (ChatRequest request, AIAgent agent, IMemoryCache pending) =>
    {
        var session = await agent.CreateSessionAsync();
        var response = await agent.RunAsync(request.Message, session);

        var approvalRequest = response
            .Messages.SelectMany(msg => msg.Contents)
            .OfType<ToolApprovalRequestContent>()
            .FirstOrDefault();

        if (approvalRequest is null)
        {
            return Results.Ok(new { status = "answered", response = response.Text });
        }

        var state = await agent.SerializeSessionAsync(session);
        var approvalId = Guid.NewGuid().ToString("N");
        pending.Set(approvalId, (state, approvalRequest), TimeSpan.FromSeconds(30));

        var toolCall = (FunctionCallContent)approvalRequest.ToolCall;

        return Results.Ok(
            new 
            { 
                status = "approval_requered",
                approvalId,
                tool = toolCall.Name,
                arguments = toolCall.Arguments,
            }
        );
    }
);

app.MapPost(
    "/api/chat/approve",
    async (ApprovalDecision decision, AIAgent agent, IMemoryCache pending) =>
    {
        var isGetted = pending.TryGetValue(
            decision.ApprovalId,
            out (JsonElement State, ToolApprovalRequestContent Approval) waiting
        );
        if (isGetted == false) {
            return Results.NotFound(new { error = "Запрос не найден или истек" });
        }

        pending.Remove(decision.ApprovalId);

        var session = await agent.DeserializeSessionAsync(waiting.State);

        var message = new ChatMessage(
            ChatRole.User,
            [waiting.Approval.CreateResponse(decision.IsApproved)]
        );

        var response = await agent.RunAsync(message, session);

        return Results.Ok(
            new
            {
                status = decision.IsApproved ? "approved" : "rejected",
                response = response.Text,
            }
        );
    }
);

app.Run();

record ChatRequest(string Message);

record ApprovalDecision(string ApprovalId, bool IsApproved);

static class CourseTools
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
