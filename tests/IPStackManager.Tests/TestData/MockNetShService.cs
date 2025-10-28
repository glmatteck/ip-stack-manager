using System.Collections.Generic;
using IPStackManager.Services;

namespace IPStackManager.Tests.TestData
{
    public class MockNetshService : INetshService
    {
        private readonly HashSet<string> _stackedIPs = new HashSet<string>();
        public bool SimulateFailure { get; set; }
        public int AddCallCount { get; private set; }
        public int RemoveCallCount { get; private set; }
        public int ShowAddressesCallCount { get; private set; }
        public int IsIPStackedCallCount { get; private set; }

        public MockNetshService()
        {
            // Pre-populate with primary IP
            _stackedIPs.Add("192.168.1.10");
        }

        public string ShowAddresses(string nicName)
        {
            ShowAddressesCallCount++;
            
            if (SimulateFailure)
                return "Error: Interface not found";

            var output = $"Configuration for interface \"{nicName}\"\n";
            output += $"    DHCP enabled:                         No\n";
            
            foreach (var ip in _stackedIPs)
            {
                output += $"    IP Address:                           {ip}\n";
                output += $"    Subnet Prefix:                        192.168.1.0/24 (mask 255.255.255.0)\n";
            }
            
            return output;
        }

        public bool AddAddress(string nicName, string ipAddress, string subnetMask, bool skipAsSource)
        {
            AddCallCount++;
            
            if (SimulateFailure)
                return false;

            if (_stackedIPs.Contains(ipAddress))
                return false; // Already exists

            _stackedIPs.Add(ipAddress);
            return true;
        }

        public bool RemoveAddress(string nicName, string ipAddress)
        {
            RemoveCallCount++;
            
            if (SimulateFailure)
                return false;

            return _stackedIPs.Remove(ipAddress);
        }

        public bool IsIPStacked(string nicName, string ipAddress)
        {
            IsIPStackedCallCount++;
            
            if (SimulateFailure)
                return false;

            return _stackedIPs.Contains(ipAddress);
        }

        public void Reset()
        {
            _stackedIPs.Clear();
            _stackedIPs.Add("192.168.1.10");
            AddCallCount = 0;
            RemoveCallCount = 0;
            ShowAddressesCallCount = 0;
            IsIPStackedCallCount = 0;
            SimulateFailure = false;
        }

        public void AddPreStackedIP(string ipAddress)
        {
            _stackedIPs.Add(ipAddress);
        }

        public void ClearStackedIPs()
        {
            _stackedIPs.Clear();
        }

        public IReadOnlyCollection<string> GetStackedIPs()
        {
            return _stackedIPs;
        }
    }
}