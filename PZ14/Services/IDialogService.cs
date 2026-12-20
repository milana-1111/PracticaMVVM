namespace HomeLibrary.Services;

/// <summary>
/// Диалоговые окна для ViewModel. ViewModel не знает про MessageBox и окна WPF, вспл окна
/// </summary>
public interface IDialogService
{
    bool Confirm(string message, string title);

    void ShowInfo(string message, string title);

    void ShowError(string message, string title);
}
