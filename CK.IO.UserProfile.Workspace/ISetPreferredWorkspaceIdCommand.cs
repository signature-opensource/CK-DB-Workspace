using CK.Auth;
using CK.Cris;

namespace CK.IO.UserProfile.Workspace;

public partial interface ISetPreferredWorkspaceIdCommand : ICommand<ISetPreferredWorkspaceIdCommandResult>, ICommandCurrentCulture, ICommandAuthNormal
{
    public int UserId { get; set; }
    public int WorkspaceId { get; set; }
}

public partial interface ISetPreferredWorkspaceIdCommandResult : IStandardResultPart
{
    public int PreferredWorkspaceId { get; set; }
}
