using System.ClientModel;
using ConsoleApp1.Samples;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

ConsoleHelper.PrintHeader("Лаборатория", "Опытное приложение");

try
{
    await Sample2.MemoryAgentApp();
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}

ConsoleHelper.PrintFooter("Благодарим за использование! Нажмите любую кнопку для выхода...");

