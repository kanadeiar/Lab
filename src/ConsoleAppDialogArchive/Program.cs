using ConsoleAppDialogArchive.Sample;
using Kanadeiar.Common;

ConsoleHelper.PrintHeader("Лаборатория", "Опытное приложение");

IDialogArchive archive = new FileDialogArchive();

// IDialogArchive archive = new InMemoryDialogArchive();

var chatService = new ResumableChatService(archive);

string dialogId = "student-S-4471";

Console.WriteLine("Ввести С для очистки архива");
var command = Console.ReadLine()?.ToUpperInvariant();
if (command == "C")
{
    foreach (var file in Directory.GetFiles(".", "dialog-*.json"))
    {
        File.Delete(file);
    }

    Console.WriteLine("Архив очищен");
    Console.ReadKey();
    return;
}

bool dialogStarted = await archive.LoadAsync(dialogId) is not null;

if (!dialogStarted)
{
    Console.WriteLine(">>> Понедельник, утро - диалога еще нет\n");

    var monday = await chatService.AnswerAsync(
        dialogId, 
        "Привет! Планирую в сентубря пройти модули M-02 и M-03"
    );
    Console.WriteLine($"Куратор: {monday}\n");

    Console.WriteLine("""
Разговор уехал в архив. Запустите программу еще раз - и это будет пятница.
""");

    Console.ReadKey();
    return;
}

Console.WriteLine(">>> Пятница, вечер - север запуще заново\n");

var friday = await chatService.AnswerAsync(
    dialogId,
    "Напомни, что я собирался пройти и сколько модулей?"
    );

Console.WriteLine($"Куратор: {friday}");

Console.WriteLine(">>> Тот же вопрос, но диалог другого студента.\n");

var stranger = await chatService.AnswerAsync(
    "student-S-9002",
    "Напомни, что я собирался пройти и сколько модулей?"
    );

Console.WriteLine($"Куратор: {stranger}");

ConsoleHelper.PrintFooter("\nБлагодарим за использование! Нажмите любую кнопку для выхода...");
Console.ReadKey();
