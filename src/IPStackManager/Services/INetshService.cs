namespace IPStackManager.Services
{
    public interface INetshService
    {
        string ShowAddresses(string nicName);
        bool AddAddress(string nicName, string ipAddress, string subnetMask, bool skipAsSource);
        bool RemoveAddress(string nicName, string ipAddress);
        bool IsIPStacked(string nicName, string ipAddress);
    }
}