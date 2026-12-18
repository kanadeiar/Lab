using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;
using System.ComponentModel;

namespace ConsoleApp1.Samples;

public static class Sample3_1
{
    public static async Task FirstToolApp()
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";
        //var endpoint = "http://localhost:11434/v1";
        //var model = "qwen2.5:latest";
        //var apiKey = "ollama";

        var chatClient = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsIChatClient();

        var instructions = """
Вы — ассистент продюсера онлайн-курса на Stepik.
Помогаете отслеживать готовность модулей, отвечаете кратко.
Вызывайте инструмент только когда пользователь назвал код модуля.
Отвечайте строго по данным инструмента. Если нужных данных нет,
честно скажите об этом и попросите назвать код модуля.
Никогда не придумывайте модули, их названия и состав курса.
Не описывайте вызовы инструментов словами, просто дайте ответ.
""";

        var agent = chatClient.AsAIAgent(
          name: "CourseProducer",
          instructions: instructions,
          tools: [AIFunctionFactory.Create(CourseTools.GetModuleStatus)]
        );

        Console.WriteLine($"Агент: {agent.Name} на звязи");
        Console.WriteLine("*** Обычный вызов");

        var question1 = "В каком состоянии модуль M-02?";
        Console.WriteLine($"Пользователь: {question1}");
        Console.WriteLine($"Агент: {(await agent.RunAsync(question1)).Text}");

        Console.WriteLine("*** Потоковый вызов");
        var question2 = "Как дела у модуля M-03?";
        Console.WriteLine($"Пользователь: {question2}");
        Console.Write($"Агент: ");

        await foreach (var update in agent.RunStreamingAsync(question2))
        {
            Console.Write(update);
        }

        Console.WriteLine();
        Console.WriteLine("*** Проблемный вопрос");
        var question3 = "Какие вообще есть модули в курсе?";
        Console.WriteLine($"Пользователь: {question3}");
        Console.WriteLine($"Агент: {(await agent.RunAsync(question3)).Text}");

    }

    public static async Task LocalToolApp()
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";


    }
}

public static class CourseTools
{
    [Description("""
Возвращает текущее состояние модуля курса по его коду.
Вызывать только если пользователь явно назвал код модуля
""")]
    public static string GetModuleStatus([Description("Код модуля 'M-' и две цифры, например M-02")] string moduleId)
    {
        Console.WriteLine(">> вызов GetModuleStatus");

        return moduleId switch
        {
            "M-01" =>
              "ОПУБЛИКОВАН — открыт для студентов с 20 июля, записалось 312 человек.",
            "M-02" =>
              "СЦЕНАРИЙ ГОТОВ — запись скринкастов назначена на четверг, монтаж не начат.",
            "M-03" =>
              "В РАБОТЕ — сценарий написан наполовину, тесты к модулю не составлены.",
            _ => "НЕ НАЙДЕН — модуля с таким кодом нет в плане курса.",
        };
    }
}
