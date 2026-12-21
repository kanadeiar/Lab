using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.Text;

namespace ConsoleAppStudentCard.Samples;

public sealed class StudentCard
{
    public string? StudentName { get; set; }
    public string? FavoriteTopic { get; set; }
}

public sealed class StudentCardProvider : AIContextProvider
{
    private readonly ProviderSessionState<StudentCard> _cardState;
    private readonly IChatClient _extractor;

    public StudentCardProvider(IChatClient extractor)
      : base(null, null, null)
    {
        _cardState = new ProviderSessionState<StudentCard>(
            _ => new StudentCard(),
            GetType().Name
        );
        _extractor = extractor;
    }

    public override IReadOnlyList<string> StateKeys => [_cardState.StateKey];

    public StudentCard GetCard(AgentSession session) =>
        _cardState.GetOrInitializeState(session);

    protected override ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default
    )
    {
        var card = _cardState.GetOrInitializeState(context.Session);
        var briefing = new StringBuilder();

        briefing
            .AppendLine(
            card.StudentName is null
            ? """
              Имя студента неизвестно: спросите его и вежливо откажитесь
              советовать материалы, пока не узнаете.
              """
            : $"Студента зовут {card.StudentName}."
            )
            .AppendLine(
            card.FavoriteTopic is null
            ? """
              Интересующая студента тема неизвестна: спросите её и
              вежливо откажитесь советовать материалы, пока не узнаете.
              """
            : $"Студенту интересна тема «{card.FavoriteTopic}»." +
            "Подстраивайте рекомендации под неё."
            );

        return new ValueTask<AIContext>(
            new AIContext { Instructions = briefing.ToString() }
        );
    }

    protected override async ValueTask StoreAIContextAsync(
        InvokedContext context,
        CancellationToken cancellationToken = default
    )
    {
        var card = _cardState.GetOrInitializeState(context.Session);

        if (
            (card.StudentName is null || card.FavoriteTopic is null) 
            && context.RequestMessages.Any(message => message.Role == ChatRole.User)
        )
        {
            var extracted = await _extractor.GetResponseAsync<StudentCard>(
                context.RequestMessages,
                new ChatOptions
                {
                  Instructions = """
                  Извлеки из сообщения имя студента и интересующую его тему обучения,
                  если они названы. Если нет — верни null.
                  """,
                },
                cancellationToken: cancellationToken
            );

            card.StudentName ??= extracted.Result?.StudentName;
            card.FavoriteTopic ??= extracted.Result?.FavoriteTopic;
        }

        _cardState.SaveState(context.Session, card);
    }
}
