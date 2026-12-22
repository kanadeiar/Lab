using System.ClientModel;
using ConsoleApp1.Samples;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

ConsoleHelper.PrintHeader("Лаборатория", "Опытное приложение");

try
{
    await Sample1.LocalEasySample();
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}

ConsoleHelper.PrintFooter("\nБлагодарим за использование! Нажмите любую кнопку для выхода...");
Console.ReadKey();
