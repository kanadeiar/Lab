using Kanadeiar.Common;
using Microsoft.Agents.AI.Workflows;

ConsoleHelper.PrintHeader("Лаборатория", "Опытное приложение");

Func<LessonDraft, LessonDraft> review = draft =>
{
    Console.WriteLine($"[Редактор] Черновик читаю --{draft.Title}--");
    var isApproved = string.IsNullOrWhiteSpace(draft.Title) == false;
    return draft with
    {
        IsApproved = isApproved,
        Stage = isApproved ? "Одобрено" : "Отклонено"
    };
};

var reviewNode = review.BindAsExecutor("Редактор");

Func<LessonDraft, ValueTask<LessonDraft>> designer = async draft =>
{
    await Task.Delay(1000);
    Console.WriteLine($"[Дизайнер] Применяю шаблоны модуля --{draft.Title}--");
    return draft with { Stage = "Оформлено" };
};

var designerNode = designer.BindAsExecutor("Дизайнер");

Func<LessonDraft, LessonDraft> archive = draft =>
{
    Console.WriteLine($"[Архиватор] Отправлено в каталог. Итоговая стадия: --{draft.Stage}--");
    return draft;
};

var archiveNode = archive.BindAsExecutor("Архиватор");

var workflow = new WorkflowBuilder(reviewNode)
    .AddEdge<LessonDraft>(reviewNode, designerNode, 
    d => d?.IsApproved == true)
    .AddEdge<LessonDraft>(reviewNode, archiveNode,
    d => d?.IsApproved == false)
    .AddEdge(designerNode, archiveNode)
    .Build();

var lesson = new LessonDraft("Память агента сессии и факты", "M-07");
//var lesson = new LessonDraft("", "M-07");

await using var run = await InProcessExecution.RunStreamingAsync(workflow, lesson);

await foreach (var workEvent in run.WatchStreamAsync())
{
    if (workEvent is ExecutorCompletedEvent done)
    {
        Console.WriteLine($"[Система] -> Узел -{done.ExecutorId}- отработал");
    }
}

Console.WriteLine("Конец.");

ConsoleHelper.PrintFooter("\nБлагодарим за использование! Нажмите любую кнопку для выхода...");
Console.ReadKey();


public record LessonDraft(
    string Title,
    string Module,
    bool IsApproved = false,
    string Stage = "Новые"
);

