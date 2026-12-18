using Microsoft.Agents.AI;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;
using System.ComponentModel;
using System.Diagnostics;

namespace ConsoleApp1.Samples;

public static class Sample3_3
{
    public static async Task SandboxApp()
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "deepseek/deepseek-v4.1-flash";
        //var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";

        AIAgent agent = new OpenAIClient(
          new ApiKeyCredential(apiKey),
          new OpenAIClientOptions { Endpoint = new Uri(endpoint) }
        )
          .GetChatClient(model)
          .AsIChatClient()
          .AsAIAgent(
            name: "NumberCruncher",
            instructions: """
Вы — вычислитель. На математические вопросы никогда не
отвечаете по памяти: пишете Python-код,
исполняете его инструментом run_python и
отвечаете кратко и строго по его выводу.
""",
            tools:
            [
              AIFunctionFactory.Create(SandboxTools.RunPython, name: "run_python"),
            ]
          );

        string task1 = """
Посчитай произведение чисел одиннадцать на тридцать пять.
""";

        Console.WriteLine($"Пользователь: {task1}");
        AgentResponse answer = await agent.RunAsync(task1);
        Console.WriteLine($"\n\nАгент: {answer.Text}");
    }
}

public static class SandboxTools
{
    [Description(
      """
      Исполняет CSharp код в Roslyn и возвращает его вывод.
      CSharp код печатает результат через функцию print()
      """
    )]
    public static string RunPython(
      [Description("Python код Для исполнения")] string code
    )
    {
        Console.WriteLine($"[Песочница] Агент прислал код: {code}\n");
        Console.WriteLine("Нажать Y для выполнения кода");
        var key = Console.ReadKey();
        if (key.KeyChar != 'y')
        {
            return "Пользователь отменил выполнение этого кода";
        }

        using var python = Process.Start(
          new ProcessStartInfo("python")
          {
              ArgumentList = { "-c", code },
              RedirectStandardOutput = true,
              RedirectStandardError = true,
          }
        )!;

        if (!python.WaitForExit(TimeSpan.FromSeconds(40)))
        {
            python.Kill(entireProcessTree: true);
            return "Ошибка: Код исполнялся дольше 40 секунд и был остановлен";
        }
        string stdout = python.StandardOutput.ReadToEnd();
        string stderr = python.StandardError.ReadToEnd();

        return python.ExitCode == 0 ? stdout : $"Ошибка: {stderr}";
    }
}
