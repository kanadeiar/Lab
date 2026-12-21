using ConsoleApp2.Samples;

ConsoleHelper.PrintHeader("Лаборатория", "Опытное приложение");

try
{
    await Sample4_1.MemoryInSessionSample();
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}

ConsoleHelper.PrintFooter("\nБлагодарим за использование! Нажмите любую кнопку для выхода...");
Console.ReadKey();
