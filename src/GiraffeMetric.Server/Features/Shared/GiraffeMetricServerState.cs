namespace GiraffeMetric.Server.Features.Shared;


public class GiraffeMetricServerState
{
    public List<LoggedInUser> LoggedInUsers { get; set; } = new List<LoggedInUser>();
    public Dictionary<string, LoggedInUser> LoggedInUsersByAccountId { get; set; } = new();
    public Dictionary<Guid, LoggedInUser> LoggedInUsersByUserId { get; set; }= new();


    public void AddLoggedInUser(Guid userId, string accountId, long nonce, string ipAddress)
    {
        // check to make 
    }

    public void RemoveUser(string accountId)
    {
        
    }
    public void RemoveUser(Guid userId)
    {
        
    }

}

public class LoggedInUser
{
    public Guid UserId { get; set; }
    public string AccountId { get; set; }
    public long Nonce { get; set; }
    public string ipAddress { get; set; }
}