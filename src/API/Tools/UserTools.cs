using System.ComponentModel;
using System.Text.Json;

using ModelContextProtocol.Server;

namespace API.Tools;

[McpServerToolType]
public class UserTools
{
    [McpServerTool(Name = "GetUserInfo", Destructive = false, ReadOnly = true)]
    [Description("Retrieves current user information.")]
    public async Task<string> GetCurrentUserInfoAsync()
    {
        return JsonSerializer.Serialize(new
        { 
            UserId = Guid.NewGuid(),
            Name = "John Doe",
            Email = "john.doe@example.com"
        });
    }
}
