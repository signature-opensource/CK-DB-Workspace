using CK.Core;

namespace CK.IO.UserProfile.Workspace;

public partial interface IGroupInfos : IPoco
{
    public int GroupId { get; set; }
    public string GroupName { get; set; }
    public bool IsZone { get; set; }
    public int ZoneId { get; set; }
    public string ZoneName { get; set; }
}
