using System;
using System.Diagnostics;

namespace IPStackManager.Services
{
    public class NetshService : INetshService
    {
        public string ShowAddresses(string nicName)
        {
            return ExecuteNetsh($"interface ipv4 show addresses \"{nicName}\"");
        }

        public bool AddAddress(string nicName, string ipAddress, string subnetMask, bool skipAsSource)
        {
            string skipParam = skipAsSource ? "skipassource=true" : "skipassource=false";
            string command = $"interface ipv4 add address \"{nicName}\" {ipAddress} {subnetMask} {skipParam}";
            string result = ExecuteNetsh(command);
            return string.IsNullOrWhiteSpace(result) || result.ToLower().Contains("ok");
        }

        public bool RemoveAddress(string nicName, string ipAddress)
        {
            string command = $"interface ipv4 delete address \"{nicName}\" {ipAddress}";
            string result = ExecuteNetsh(command);
            return string.IsNullOrWhiteSpace(result) || result.ToLower().Contains("ok");
        }

        public bool IsIPStacked(string nicName, string ipAddress)
        {
            string output = ShowAddresses(nicName);
            return output.Contains(ipAddress);
        }

        private string ExecuteNetsh(string arguments)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "netsh",
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using Process? process = Process.Start(psi);
                if (process == null)
                {
                    return "Failed to start netsh process";
                }

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();
                return string.IsNullOrWhiteSpace(error) ? output : error;
            }
            catch (Exception ex)
            {
                return $"Exception: {ex.Message}";
            }
        }
    }
}