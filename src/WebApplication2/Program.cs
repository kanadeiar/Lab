using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.ComponentModel;

var builder = WebApplication.CreateBuilder(args);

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
Вы — дежурный по онлайн-курсу. Отвечаете студентам про вебинары:
проверяете свободные места и коротко говорите, что делать дальше.
Вызывайте инструмент, только если студент назвал код вебинара.
Держитесь в пределах двух-трёх предложений.
""";

builder.Services.AddSingleton<AIAgent>(sp =>
    sp.GetRequiredService<IChatClient>()
    .AsAIAgent(
        name: "StudentDesk",
        instructions: instructions,
        tools: [AIFunctionFactory.Create(WebinarTools.GetWebinarSlots)]
    )
);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost(
    "/api/chat", 
    async (ChatRequest request, AIAgent nsa) => 
    {
        var response = await nsa.RunAsync(request.Message);

        return Results.Ok(new { response = response.Text });
    }
 );

app.Run();


record ChatRequest(string Message);

static class WebinarTools
{
    [Description("Возвращает наличие свободных мест на вебинаре по его коду.")]
    public static string GetWebinarSlots(
        [Description("Код вебинара 'W-' и две цифры, например W-07")]
        string webinarCode
    ) =>
        webinarCode switch
        {
            "W-07" => "ЕСТЬ МЕСТА — свободно 12 из 50, начало 22 декабря в 19:00.",
            "W-08" => "МЕСТ НЕТ — регистрация закрыта, запись появится в модуле M-03.",
            _ => $"Вебинар «{webinarCode}» в расписании не найден.",
        };
}