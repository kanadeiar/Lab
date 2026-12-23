using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Windows;
using System.Windows.Input;
using WpfApp1.Commands;

namespace WpfApp1.ViewModels;

public class MainWindowViewModel : Base.ViewModelBase
{
    public string Instruction
    {
        get => field;
        set => Set(ref field, value);
    } = "Ты - токсичный агент, который всегда отвечает зло, язвительно и саркастично, высмеивая собеседника. Людей обидно и оригинально обзываешь. Отвечаешь всегда по русски.";
        //= "Вы - дружелюбный помощник. Отвечаете кратко и всегда по-русски";

    public string Question
    {
        get => field;
        set => Set(ref field, value);
    } = "Привет!";

    public ICommand QuestionCommand => field ??=
        new LambdaCommand(OnQuestionCommandExecuted);
    private async void OnQuestionCommandExecuted(object? _)
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        //var model = "deepseek/deepseek-v4.1-flash";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN"; // не забывать каждый раз активировать ключ для использования и отключать его потом
        //var endpoint = "http://localhost:11434/v1";
        //var model = "qwen2.5:latest";
        //var apiKey = "ollama";

        var aiAgent = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsAIAgent(instructions: Instruction);

        var question = Question;
        if (string.IsNullOrEmpty(question))
        {
            return;
        };

        try
        {
            var answer = await aiAgent.RunAsync(question);
            Answer1 = "qwen/qwen3.5-9b : " + answer.Text;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex}", "Ошибка при выполнении запроса");
        }
    }

    public string Answer1
    {
        get => field;
        set => Set(ref field, value);
    } = "Привет!";

    public ICommand Agent1QuestionCommand => field ??=
        new LambdaCommand(OnAgent1QuestionCommandExecuted);
    private async void OnAgent1QuestionCommandExecuted(object? _)
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        //var model = "deepseek/deepseek-v4.1-flash";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN"; // не забывать каждый раз активировать ключ для использования и отключать его потом
        //var endpoint = "http://localhost:11434/v1";
        //var model = "qwen2.5:latest";
        //var apiKey = "ollama";

        var aiAgent = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsAIAgent(instructions: Instruction);

        var question = Answer2;
        if (string.IsNullOrEmpty(question))
        {
            return;
        };

        try
        {
            var answer = await aiAgent.RunAsync(question);
            Answer1 = "qwen3.5-9b : " + answer.Text;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex}", "Ошибка при выполнении запроса");
        }
    }

    public string Answer2
    {
        get => field;
        set => Set(ref field, value);
    } = "Привет!";

    public ICommand Agent2QuestionCommand => field ??=
        new LambdaCommand(OnAgent2QuestionCommandExecuted);
    private async void OnAgent2QuestionCommandExecuted(object? _)
    {
        var endpoint = "https://polza.ai/api/v1";
        //var model = "qwen/qwen3.5-9b";
        var model = "deepseek/deepseek-v4.1-flash";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN"; // не забывать каждый раз активировать ключ для использования и отключать его потом
        //var endpoint = "http://localhost:11434/v1";
        //var model = "qwen2.5:latest";
        //var apiKey = "ollama";

        var aiAgent = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsAIAgent(instructions: Instruction);

        var question = Answer1;
        if (string.IsNullOrEmpty(question))
        {
            return;
        }
        ;

        try
        {
            var answer = await aiAgent.RunAsync(question);
            Answer2 = "deepseek/deepseek-v4.1-flash : " + answer.Text;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex}", "Ошибка при выполнении запроса");
        }
    }

    #region Вспомогательное

    /// <summary>
    /// Заголовок окна
    /// </summary>
    public string Title
    {
        get => field;
        set => Set(ref field, value);
    } = "Опытно-экспериментальное приложение по работе с агентами";

    /// <summary>
    /// Закрыть приложение
    /// </summary>
    public ICommand CloseAppCommand => field ??=
        new LambdaCommand(OnCloseAppCommandExecuted);
    private void OnCloseAppCommandExecuted(object? p)
    {
        Application.Current.Shutdown();
    }

    /// <summary>
    /// Сведения о программе
    /// </summary>
    public ICommand AboutAppCommand => field ??=
        new LambdaCommand(OnAboutAppCommandExecuted);
    private void OnAboutAppCommandExecuted(object? p)
    {
        MessageBox.Show("Опытное приложение - блокнот.", "О программе ...");
    }

    #endregion
}
