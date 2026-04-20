using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

public class HubConnectionMapperService
{
    private readonly ConcurrentDictionary<Guid, List<string>> _userConnections = new();

    public void AddConnection(Guid userId, string connectionId)
    {
        _userConnections.AddOrUpdate(
            userId,
            [connectionId],
            (key, existingConnections) =>
            {
                existingConnections.Add(connectionId);
                return existingConnections;
            });
    }

    public bool RemoveConnection(string connectionId)
    {
        try
        {
            var userEntry = _userConnections.FirstOrDefault(entry => entry.Value.Contains(connectionId));

            if (userEntry.Value == null)
            {
                return false;
            }

            userEntry.Value.Remove(connectionId);

            if (!userEntry.Value.Any())
            {
                return _userConnections.TryRemove(userEntry.Key, out _);
            }
            return true;
        }
        catch { throw; }
    }

    public List<string> GetConnections(Guid userId)
    {
        return _userConnections.TryGetValue(userId, out var connections) ? connections : [];
    }
}
