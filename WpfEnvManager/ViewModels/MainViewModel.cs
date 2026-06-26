using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using System.Collections.ObjectModel;
using WpfEnvManager.Models;
using WpfEnvManager.Services;

namespace WpfEnvManager.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IEnvService _envService;
    private readonly Serilog.ILogger _logger;

    [ObservableProperty]
    private ObservableCollection<EnvVariableVM> _variables = [];

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private EnvVariableVM? _selectedVariable;

    [ObservableProperty]
    private string _editValue = string.Empty;

    [ObservableProperty]
    private string _editComment = string.Empty;

    public MainViewModel(IEnvService envService, Serilog.ILogger logger)
    {
        _envService = envService;
        _logger = logger;

        LoadVariables();
    }

    private void LoadVariables()
    {
        // Имена переменных загружаются из appsettings.json через DI
        var names = App.Configuration.GetSection("EnvironmentVariables").Get<string[]>()
                    ?? new[] { "MyApp_ApiKey", "MyApp_DbConnection", "MyApp_LogLevel", "MyApp_Theme", "MyApp_Timeout" };

        Variables = new ObservableCollection<EnvVariableVM>(_envService.LoadVariables(names).Select(x => new EnvVariableVM(x)));
        _logger.Information("Загружено {Count} переменных среды", Variables.Count);
    }

    [RelayCommand]
    private void StartEdit(EnvVariableVM variable)
    {
        if (variable == null) return;

        SelectedVariable = variable;
        EditValue = variable.Value;
        EditComment = variable.Comments;
        IsEditing = true;
    }

    [RelayCommand]
    private void SaveEdit()
    {
        if (SelectedVariable == null) return;

        var oldValue = SelectedVariable.Value;
        SelectedVariable.Value = EditValue;
        SelectedVariable.Comments = EditComment;
        _envService.SaveVariable(SelectedVariable.Variable);
        _logger.Information(
            "Переменная '{Name}' изменена: '{OldValue}' → '{NewValue}'",
            SelectedVariable.Name,
            oldValue,
            EditValue
        );
        IsEditing = false;
        SelectedVariable = null;
        EditValue = string.Empty;
    }

    [RelayCommand]
    private void CancelEdit()
    {
        IsEditing = false;
        SelectedVariable = null;
        EditValue = string.Empty;
        EditComment = string.Empty;
    }
}

