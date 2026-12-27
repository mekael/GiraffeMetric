namespace GiraffeMetric.Server.Data.World;


public class Friend:EntityBase
{
    public Guid OwningUserId {get;set;}
    public ApplicationUser OwningUser {get;set;}
    public Guid FriendUserId {get;set;}
    public ApplicationUser FriendUser {get;set;}

    public FriendRecordType FriendRecordType {get;set;}

}
public enum FriendRecordType
{
    Request,
    Friend
}