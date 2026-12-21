using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ConsoleAppFileMemory.Samples;

public sealed class StudentFacts
{
    public List<string> Facts { get; set; } = [];
}

public sealed class StudentProfileMemory(
    IChatClient extractor,
    string studentId
) : AIContextProvider(null, null, null)
{
    private readonly string fileName = $"student-memory-{studentId}.json";

    public override IReadOnlyList<string> StateKeys => [];

    public List<string> Load() =>
        File.Exists(fileName)
            ? JsonSerializer.Deserialize<List<string>>(File.ReadAllText(fileName)) ?? []
            : [];

    private static readonly JsonSerializerOptions sFileFormat = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private void Save(List<string> facts) =>
        File.WriteAllText(fileName, JsonSerializer.Serialize(facts, sFileFormat));

    protected override ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default
    )
    {
        List<string> facts = Load();

        string briefing =
            facts.Count == 0
            ? "О предпочтениях студента пока ничего не известно."
            : "Известные предпочтения студента (обязательно учитывайте):\n- "
              + string.Join("\n- ", facts);

        return new ValueTask<AIContext>(new AIContext { Instructions = briefing });
    }

    protected override async ValueTask StoreAIContextAsync(
        InvokedContext context,
        CancellationToken cancellationToken = default)
    {
        if (!context.RequestMessages.Any(message => message.Role == ChatRole.User))
        {
            return;
        }

        var extracted = await extractor.GetResponseAsync<StudentFacts>(
            context.RequestMessages,
            new ChatOptions
            {
                Instructions = """
Выпиши из сообщения студента УСТОЙЧИВЫЕ предпочтения по учёбе:
формат материалов, удобное время занятий,
номер студенческого билета, привычки.
Каждый факт — короткой строкой по-русски. Разовые детали (что он просит
именно сейчас) не включай. Если фактов нет — верни пустой список.,
""",
            },
            cancellationToken: cancellationToken
        );
        
        List<string> fresh =
            [
              .. (extracted.Result?.Facts ?? []).Where(fact =>
              fact.Length > 3
              && !fact.Contains("не указан", StringComparison.OrdinalIgnoreCase)
              && !fact.Contains("нет данных", StringComparison.OrdinalIgnoreCase)
              ),
            ];

        if (fresh.Count == 0)
        {
            return;
        }

        var facts = Load();
        facts.AddRange(fresh.Where(fact => !facts.Contains(fact)));
        Save(facts);

        Console.WriteLine($"  [Память] фактов о студенте: {facts.Count}");
    }
}
