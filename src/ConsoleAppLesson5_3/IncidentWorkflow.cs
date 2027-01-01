using Microsoft.Agents.AI.Workflows;

namespace ConsoleAppLesson5_3;

public record IncidentState(
    string Signal,
    string ProposedAction = "",
    bool IsApproved = false,
    string Status = "Анализ"
);

public record ActionApproval(string ProposedAction);

public record ProducerDecision(bool IsApproved, string Comment);

public class IncidentWorkflowFactory
{
    public static RequestPort<ActionApproval, ProducerDecision> ProducerPort { get; } =
        RequestPort.Create<ActionApproval, ProducerDecision>("ProducerApprovalPort");

    public static Workflow Build()
    {
        Func<IncidentState, ActionApproval> analyze = incident =>
        {
            Console.WriteLine($"[Мониторинг] Сигнал: {incident.Signal}");
            var action = """
            Отложить старт модуля М-05 и разослать уведомления 1200 студентам
            """;

            return new ActionApproval(action);
        };

        var analyzerNode = analyze.BindAsExecutor("Мониторинг");

        var approvalNode = ProducerPort.BindAsExecutor();

        Func<ProducerDecision, IncidentState> execute = decision =>
        {
            if (decision.IsApproved)
            {
                Console.WriteLine("[Исполнитель] СДЕЛАНО: Старт модуля перенесен, 1200 писем отправлено.");

                return new IncidentState("рост жалоб на модуль М-05", "перенос старта", true, $"Старт перенесен, письма разосланы. Причина: {decision.Comment}");
            }

            Console.WriteLine("[Исполнитель] НИЧЕГО НЕ ДЕЛАЮ: старт остается в силе, письма не отправлены.");

            return new IncidentState("рост жалоб на модуль М-05", "перенос старта", false, $"Все оставлено как есть, письма не отправлены. Причина: {decision.Comment}");
        };

        var executorNode = execute.BindAsExecutor("Исполнитель");

        var workflow = new WorkflowBuilder(analyzerNode)
            .AddEdge(analyzerNode, approvalNode)
            .AddEdge(approvalNode, executorNode)
            .WithOutputFrom(executorNode)
            .Build();

        return workflow;
    }
}


