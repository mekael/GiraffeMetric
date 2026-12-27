namespace GiraffeMetric.Server.Features.Shared;


public class GiraffeMetricServerState
{
    public List<LoggedInUser> LoggedInUsers { get; set; } = new List<LoggedInUser>();
    public Dictionary<string, LoggedInUser> LoggedInUsersByAccountId { get; set; } = new();
    public Dictionary<Guid, LoggedInUser> LoggedInUsersByUserId { get; set; } = new();

    public void AddLoggedInUser(Guid userId, string accountId, long nonce, string ipAddress)
    {
        this.RemoveUser(accountId, userId);

        LoggedInUser loggedInUser = new LoggedInUser()
        {
            AccountId = accountId,
            ipAddress = ipAddress,
            Nonce = nonce,
            UserId = userId
        };

        this.LoggedInUsers.Add(loggedInUser);
        this.LoggedInUsersByAccountId[accountId] = loggedInUser;
        this.LoggedInUsersByUserId[userId] = loggedInUser;
    }

    public void RemoveUser(string accountId, Guid userId)
    {
        this.LoggedInUsers.RemoveAll(fod => fod.AccountId == accountId || fod.UserId == userId);
        this.LoggedInUsersByAccountId.Remove(accountId);
        this.LoggedInUsersByUserId.Remove(userId);
    }

    public void RemoveUser(string accountId)
    {

    }
    public void RemoveUser(Guid userId)
    {
        // get the accountIddo

    }


    public Guid GetUserId(string externalId)
    {
        this.LoggedInUsersByAccountId.TryGetValue(externalId, out var account);
        return account?.UserId ?? Guid.Empty;
    }

}

public class LoggedInUser
{
    public Guid UserId { get; set; }
    public string AccountId { get; set; }
    public long Nonce { get; set; }
    public string ipAddress { get; set; }
}