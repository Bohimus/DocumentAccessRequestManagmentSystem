namespace DocumentAccessRequestManagmentSystem.Desktop.Models;

public record CreateUserModel
{
    public string Username { get; set; } = string.Empty;

    public bool IsValid()
    {
        return Username != string.Empty;
    }
};
