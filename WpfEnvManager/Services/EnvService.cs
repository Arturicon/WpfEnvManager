using System.Collections.ObjectModel;
using System.Diagnostics;
using WpfEnvManager.Models;

namespace WpfEnvManager.Services;

public interface IEnvService
{
    ObservableCollection<EnvVariable> LoadVariables(IEnumerable<string> variableNames);
    void SaveVariable(EnvVariable variable);
}
public class EnvService : IEnvService
{
    private readonly ICommentService _commentService;

    public EnvService(ICommentService commentService)
    {
        _commentService = commentService;
    }

    public ObservableCollection<EnvVariable> LoadVariables(IEnumerable<string> variableNames)
    {
        var variables = new ObservableCollection<EnvVariable>();
        foreach (var name in variableNames)
        {
            var value = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User)
                        ?? Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.Machine)
                        ?? string.Empty;


            variables.Add(new EnvVariable
            {
                Name = name,
                Value = value,
                Comments = _commentService.GetComment(name) ?? string.Empty
            });
        }

        return variables;
    }

    public void SaveVariable(EnvVariable variable)
    {
        Environment.SetEnvironmentVariable(variable.Name, variable.Value, EnvironmentVariableTarget.User);
        //обновляем для текущего процесса
        Environment.SetEnvironmentVariable(variable.Name, variable.Value, EnvironmentVariableTarget.Process);
        _commentService.SaveComment(variable.Name, variable.Comments);
    }
}


