using ConsoleAppLesson5_3;
using Kanadeiar.Common;
using Microsoft.Agents.AI.Workflows;

ConsoleHelper.PrintHeader("Лаборатория", "Опытное приложение");

var workflow = IncidentWorkflowFactory.Build();

var checkpointManager = CheckpointManager.Default;
var checkpoints = new List<CheckpointInfo>();

Console.WriteLine(">>> Инцидент на курсе: пауза на человеке и откат\n");

var incident = new IncidentState("рост жалоб на модуль М-05: 37 обращений за час");

await using var run = await InProcessExecution.RunStreamingAsync(
    workflow,
    incident,
    checkpointManager
    );

await foreach (var workflowEvent in run.WatchStreamAsync())
{
    switch (workflowEvent)
    {
        case RequestInfoEvent request:
            Console.WriteLine(">>> case RequestInfoEvent request:");

            var decision = AskProducer(request.Request);
            await run.SendResponseAsync(request.Request.CreateResponse(decision));
            break;
        case SuperStepCompletedEvent superStep:
            Console.WriteLine(">>> case SuperStepCompletedEvent superStep:");

            if (superStep.CompletionInfo?.Checkpoint is { } checkpoint)
            {
                checkpoints.Add(checkpoint);
                Console.WriteLine($"[Чекпоинт] снимок №{checkpoints.Count} сохранен");
            }
            break;
        case WorkflowOutputEvent output:
            Console.WriteLine($"\n[Итог] {output.As<IncidentState>()?.Status}");
            break;

    }
}

Console.WriteLine("\n>>> Продюсер передумал");
Console.WriteLine("Возвращаемся к снимку №1 - это состояние до его решения. Процесс - заново. Иной ответ - итог иной.");

await run.RestoreCheckpointAsync(checkpoints[0], CancellationToken.None);

await foreach (var workflowEvent in run.WatchStreamAsync())
{
    switch (workflowEvent)
    {
        case RequestInfoEvent request:
            Console.WriteLine("[Система] Тот же вопрос, та же точка процесса");

            ProducerDecision decision = AskProducer(request.Request);
            await run.SendResponseAsync(request.Request.CreateResponse(decision));
            break;

        case WorkflowOutputEvent output:
            Console.WriteLine($"\n[Итог после отката] {output.As<IncidentState>()?.Status}");
            break;
    }
}

ConsoleHelper.PrintFooter("\nБлагодарим за использование! Нажмите любую кнопку для выхода...");


static ProducerDecision AskProducer(ExternalRequest request)
{
    if (
      !request.TryGetDataAs<ActionApproval>(out var approval) || approval is null
    )
    {
        throw new NotSupportedException("Неизвестный тип запроса.");
    }

    Console.WriteLine("\n>>> Требуется решение продусера");
    Console.WriteLine($"Мониторинг предлагает: {approval.ProposedAction}\n");
    Console.WriteLine($"  Y - да, переносим старт и рассылаем письма студентам");
    Console.WriteLine($"  N - ничего не делаем: старт остается, а писем не будет\n");
    Console.Write("Ваше решение [Y/N]: ");

    var isApproved = Console.ReadLine()?.Trim().ToUpperInvariant() == "Y";

    Console.Write("Причина решения: ");
    var comment = Console.ReadLine() ?? "Без комментариев";

    return new ProducerDecision(isApproved, comment);
}