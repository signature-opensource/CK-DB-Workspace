namespace CK.IO.UserProfile.Workspace;

public partial interface IUserProfile : CK.IO.Actor.IUserProfile
{
    public int PreferredWorkspaceId { get; set; }
    public IList<IUserGroup> Groups { get; }
}
