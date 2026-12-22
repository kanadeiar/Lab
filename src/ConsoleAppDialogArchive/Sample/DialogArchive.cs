namespace ConsoleAppDialogArchive.Sample;

public interface IDialogArchive
{
    Task<string?> LoadAsync(string dialogId);
    Task StoreAsync(string dialogId, string sessionJson);
}

public sealed class InMemoryDialogArchive : IDialogArchive
{
    private readonly Dictionary<string, string> shelf = [];

    public Task<string?> LoadAsync(string dialogId) =>
      Task.FromResult(
        shelf.TryGetValue(dialogId, out string? json) ? json : null
      );

    public Task StoreAsync(string dialogId, string sessionJson)
    {
        shelf[dialogId] = sessionJson;
        return Task.CompletedTask;
    }
}

public sealed class FileDialogArchive : IDialogArchive
{
    private static string FileFor(string dialogId) => $"dialog-{dialogId}.json";

    public async Task<string?> LoadAsync(string dialogId) =>
      File.Exists(FileFor(dialogId))
        ? await File.ReadAllTextAsync(FileFor(dialogId))
        : null;

    public Task StoreAsync(string dialogId, string sessionJson) =>
      File.WriteAllTextAsync(FileFor(dialogId), sessionJson);
}

