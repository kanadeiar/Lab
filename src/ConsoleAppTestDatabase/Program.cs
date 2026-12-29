using ConsoleAppTestDatabase;

Console.WriteLine("Опытно-экспеиментальное приложение. База данных MSSQL.");

await DatabaseLab.CountValuesSample();

await DatabaseLab.InsertOnesValuesSample();
await DatabaseLab.ReadAllTableFromDatabaseSample();

await DatabaseLab.DeleteOneValueSample();

Console.WriteLine("Нажмите любую кнопку для завершения ...");
Console.ReadKey();
