using ConsoleAppStudentCard.Samples;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

ConsoleHelper.PrintHeader("Лаборатория", "Опытное приложение");


await Sample4_2.StudentCardSample();


ConsoleHelper.PrintFooter("\nБлагодарим за использование! Нажмите любую кнопку для выхода...");
Console.ReadKey();
