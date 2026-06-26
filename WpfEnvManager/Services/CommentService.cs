using System.IO;
using System.Text.Json;

namespace WpfEnvManager.Services;

public interface ICommentService
{
    string GetComment(string variableName);
    void SaveComment(string variableName, string comment);
}
public class CommentService : ICommentService
{
    private readonly string _filePath;
    private Dictionary<string, string> _comments;

    public CommentService()
    {
        _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "env_comments.json");
        LoadComments();
    }

    private void LoadComments()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _comments = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                        ?? [];
        }
        else
        {
            _comments = [];
        }
    }

    public string GetComment(string variableName)
    {
        return _comments.TryGetValue(variableName, out var comment) ? comment : string.Empty;
    }

    public void SaveComment(string variableName, string comment)
    {
        if (string.IsNullOrWhiteSpace(comment))
        {
            _comments.Remove(variableName);
        }
        else
        {
            _comments[variableName] = comment;
        }

        SaveToFile();
    }

    private void SaveToFile()
    {
        var json = JsonSerializer.Serialize(_comments, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
}