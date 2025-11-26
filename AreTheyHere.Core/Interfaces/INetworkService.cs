using AreTheyHere.Core.Entities;

namespace AreTheyHere.Core.Interfaces
{
    public interface INetworkService
    {
        Task<List<NetworkDevice>> GetConnectedDevicesAsync();
        Task<bool> TestConnectionAsync();
    }
}
