using Kanadeiar.Common;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

ConsoleHelper.PrintHeader("Лаборатория", "Опытное приложение");

var endpoint = "https://polza.ai/api/v1";
var routingModel = "qwen/qwen3.5-9b";
var expertModel = "deepseek/deepseek-v4.1-flash";
var apiKey = "pza_YNAP8GMFkvfdrZJD4Jfkg5CW8UsGEWiS";

var client = new OpenAIClient(
    new ApiKeyCredential(apiKey), 
    new OpenAIClientOptions { Endpoint = new Uri(endpoint) }
    );

var routingClient = client.GetChatClient(routingModel).AsIChatClient();
var expertClient = client.GetChatClient(expertModel).AsIChatClient();

var dispatcher = routingClient.AsAIAgent(
    name: "SupportDispatcher",
    instructions: """
    Вы — дежурный по онлайн-курсу. Прочитайте обращение студента
    и определите, кому его передать. Ответьте строго одним словом:
    Техника или Методика. Никаких других слов в ответе.
    """
);

var engineer = expertClient.AsAIAgent(
    name: "SupportEngineer",
    instructions: """
    Вы - инженер технической поддержки курса. Составьте краткий план 
    решения проблемы студента из нескольких конкретных шагов. Только по делу.
    """
);

var methodist = expertClient.AsAIAgent(
    name: "CourseMethodist",
    instructions: """
    Вы - методист курса. Составьте краткий план помощи студенту
    по учебному вопросу: 3-4 конеретных шага. Только по делу.
    """
);

Func<SupportTicket, ValueTask<SupportTicket>> triage = async thiket =>
{
    Console.WriteLine($"[Дежурный] Читаю обращение: -{thiket.Request}-");

    var decision = await dispatcher.RunAsync(thiket.Request);
    var answer = decision.Text.Trim();

    var assingnee = answer.Contains("Тех", StringComparison.OrdinalIgnoreCase) ? "Техника"
    : answer.Contains("", StringComparison.OrdinalIgnoreCase) ? "Методика"
    : "Неясно";

    Console.WriteLine($"[Дежурный] Ответ модели: -{answer}- -> маршрут -{assingnee}-");
    
    return thiket with
    {
        Assignee = assingnee,
    };
};

var triageNode = triage.BindAsExecutor("Дежурный");

Func<SupportTicket, ValueTask<SupportTicket>> engineering = async ticket =>
{
    Console.WriteLine($"[Техподдержка] Составляю план решения...");
    var plan = await engineer.RunAsync(ticket.Request);

    return ticket with
    {
        Plan = plan.Text,
    };
};

var engineeringNode = engineering.BindAsExecutor("Техподдержка");

Func<SupportTicket, ValueTask<SupportTicket>> tutoring = async ticket =>
{
    Console.WriteLine($"[Техподдержка] Составляю план помощи...");
    var plan = await methodist.RunAsync(ticket.Request);

    return ticket with
    {
        Plan = plan.Text,
    };
};

var tutoringNode = tutoring.BindAsExecutor("Методист");

Func<SupportTicket, SupportTicket> clarify = ticket =>
{
    Console.WriteLine($"[Регистрация] Дежурный не смог определить маршрут");

    return ticket with
    {
        Plan = """
        Не удалось определить, кому передать обращение. Уточните, пожалуйста:
        это проблема с платформой или вопрос по материалу?
        """,
    };
};

var clarifyNode = clarify.BindAsExecutor("Регистратура");

var workflow = new WorkflowBuilder(triageNode)
    .AddEdge<SupportTicket>(
        triageNode,
        engineeringNode,
        t => t?.Assignee == "Техника"
    )
    .AddEdge<SupportTicket>(
        triageNode,
        tutoringNode,
        t => t?.Assignee == "Методика"
    )
    .AddEdge<SupportTicket>(
        triageNode,
        clarifyNode,
        t => t?.Assignee == "Неясно"
    )
    .Build();

Console.WriteLine("--- Новое обращение в техподдержку ---\n");

//var request = """
//    Видео к модулю М-02 не открывается, крутится загрузка и ничего не происходит.
//    """;
var request = """
    Не понимаю чем отличается Task от ValueTask в рамках текущего модуля.
    """;

var ticket = new SupportTicket(request);

await using var run = await InProcessExecution.RunStreamingAsync(workflow, ticket);

SupportTicket? final = null;

await foreach (var workEvent in run.WatchStreamAsync())
{
    if (workEvent is ExecutorCompletedEvent done)
    {
        Console.WriteLine($"[Система] -> Узел -{done.ExecutorId}- отработал.");

        if (done.Data is SupportTicket current)
        {
            final = current;

            var planState = string.IsNullOrEmpty(current.Plan)
                ? "(пусто)"
                : "готов";

            Console.WriteLine($" >> Состояние: Assignee='{current.Assignee}', Plan={planState}");
        }
    }
}

Console.WriteLine(
    string.IsNullOrEmpty(final?.Plan)
    ? "\n--- План не составлен: дежурный вернул нераспознанный ответ ---\n"
    : $"\n--- План работ ---\n{final?.Plan}\n"
);


ConsoleHelper.PrintFooter("\nБлагодарим за использование! Нажмите любую кнопку для выхода...");

public record SupportTicket(
    string Request,
    string Assignee = "Не назначено",
    string Plan = ""
    );

