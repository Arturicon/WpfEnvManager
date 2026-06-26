using CommunityToolkit.Mvvm.ComponentModel;
using WpfEnvManager.Models;

namespace WpfEnvManager.ViewModels;

public class EnvVariableVM : ObservableObject
{
    private readonly EnvVariable _variable;

    public EnvVariableVM(EnvVariable variable)
    {
        _variable = variable;
    }

    public string Name
    {
        get => _variable.Name;
        set => SetProperty(_variable.Name, value, _variable, (u, n) => u.Name = n);
    }

    public string Value
    {
        get => _variable.Value;
        set => SetProperty(_variable.Value, value, _variable, (u, n) => u.Value = n);
    }
    public string Comments
    {
        get => _variable.Comments;
        set => SetProperty(_variable.Comments, value, _variable, (u, n) => u.Comments = n);
    }

    public EnvVariable Variable => _variable;
}

