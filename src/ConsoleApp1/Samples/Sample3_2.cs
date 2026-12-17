using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Samples;

public static class Sample3_2
{
    public static async Task LocalToolApp()
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";

        var searchTool = AIFunctionFactory.Create(
          (string query) =>
          {
              var words = query
                .ToLowerInvariant()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);
              var hits = ArchiveSeed.Archive.Where(n =>
                words.Any(w => w.Length > 3 &&
                (n.Title.ToLowerInvariant().Contains(w) 
                || n.Text.ToLowerInvariant().Contains(w))))
              .Select(n => $"[{n.Source}, {n.Date}, {n.Title} - {n.Text}]")
              .ToArray();
              Console.WriteLine($" >>> [SearchNews] запрос: {query} найдено: {hits.Length}");
              return hits.Length > 0 ? string.Join('\n', hits) : "По запросу ничего не найдено";
          },
          name: "SearchNews",
          description: """
          Ищет в архиве городских новостей по ключевым словам
          и возвращает заметки с источником и датой.
          """
        );

        var press = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsIChatClient()
            .AsAIAgent(
                name: "PressOfficer",
                instructions: """
                Вы — сотрудник пресс-службы города.
                Прежде чем отвечать на вопрос о событиях,
                ОБЯЗАТЕЛЬНО проверьте факты инструментом SearchNews
                и укажите источник и дату из найденного.
                Если ничего не нашлось — так и скажите, не выдумывайте.
                Всегда отвечайте только по-русски.
                """,
                tools: [searchTool]
            );

        Console.WriteLine("=== Пресс служба с локальным поиском ===");

        var question = "Что происходит с центральным парком?";
        Console.WriteLine($"Запрос: {question}");
        var answer = await press.RunAsync(question);
        Console.WriteLine($"Ответ: {answer.Text}");

        question = "Когда прилетят инопланетяне?";
        Console.WriteLine($"Запрос: {question}");
        answer = await press.RunAsync(question);
        Console.WriteLine($"Ответ: {answer.Text}");
    }
}

public static class ArchiveSeed
{
    public static readonly (
      string Title,
      string Source,
      string Date,
      string Text
    )[] Archive =
    [
      (
          "Городской парк закрыт на реконструкцию",
          "Вестник города",
          "2026-07-08",
          "Центральный парк закрыт до сентября: меняют освещение и дорожки."
      ),
      (
          "Открылась новая ветка трамвая",
          "Транспорт - инфо",
          "2026-07-07",
          "Трамвай 10 теперь ходит до Северного района."
      ),
      (
          "Фестиваль уличной еды в выходные",
          "Афиша недели",
          "2026-07-09",
          "На набережной в субботу и воскресенье - фестиваль уличной еды."
      ),
    ];
}
