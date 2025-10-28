using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using IPStackManager.Models;

namespace IPStackManager.Services
{
    public class ConfigurationService : IConfigurationService
    {
        public IPConfiguration LoadConfiguration(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Configuration file not found: {filePath}");
            }

            string json = File.ReadAllText(filePath);
            var config = JsonSerializer.Deserialize<IPConfiguration>(json);
            
            if (config == null)
            {
                throw new InvalidDataException($"Failed to deserialize configuration from file: {filePath}");
            }
            
            return config;
        }

        public void CreateSampleConfiguration(string filePath)
        {
            var sampleConfig = new IPConfiguration
            {
                NICName = "Ethernet",
                PrimaryIP = "192.168.1.10",
                SubnetMask = "255.255.255.0",
                CIDR = 24,
                AliasIPs = new List<AliasIP>
                {
                    new AliasIP
                    {
                        IPAddress = "192.168.1.20",
                        SubnetMask = "255.255.255.0",
                        CIDR = 24,
                        SkipAsSource = true
                    }
                }
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(sampleConfig, options);
            File.WriteAllText(filePath, json);
        }

        public bool ValidateConfiguration(IPConfiguration config, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (config == null)
            {
                errorMessage = "Configuration is null";
                return false;
            }

            if (string.IsNullOrWhiteSpace(config.NICName))
            {
                errorMessage = "NICName is required";
                return false;
            }

            if (string.IsNullOrWhiteSpace(config.PrimaryIP))
            {
                errorMessage = "PrimaryIP is required";
                return false;
            }

            if (!IsValidIPAddress(config.PrimaryIP))
            {
                errorMessage = $"Invalid PrimaryIP format: {config.PrimaryIP}";
                return false;
            }

            if (string.IsNullOrWhiteSpace(config.SubnetMask))
            {
                errorMessage = "SubnetMask is required";
                return false;
            }

            if (!IsValidIPAddress(config.SubnetMask))
            {
                errorMessage = $"Invalid SubnetMask format: {config.SubnetMask}";
                return false;
            }

            if (config.CIDR < 0 || config.CIDR > 32)
            {
                errorMessage = $"Invalid CIDR value: {config.CIDR}. Must be between 0 and 32";
                return false;
            }

            if (config.AliasIPs == null || config.AliasIPs.Count == 0)
            {
                errorMessage = "At least one AliasIP is required";
                return false;
            }

            for (int i = 0; i < config.AliasIPs.Count; i++)
            {
                var alias = config.AliasIPs[i];
                
                if (string.IsNullOrWhiteSpace(alias.IPAddress))
                {
                    errorMessage = $"AliasIP[{i}]: IPAddress is required";
                    return false;
                }

                if (!IsValidIPAddress(alias.IPAddress))
                {
                    errorMessage = $"AliasIP[{i}]: Invalid IP format: {alias.IPAddress}";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(alias.SubnetMask))
                {
                    errorMessage = $"AliasIP[{i}]: SubnetMask is required";
                    return false;
                }

                if (!IsValidIPAddress(alias.SubnetMask))
                {
                    errorMessage = $"AliasIP[{i}]: Invalid SubnetMask format: {alias.SubnetMask}";
                    return false;
                }

                if (alias.CIDR < 0 || alias.CIDR > 32)
                {
                    errorMessage = $"AliasIP[{i}]: Invalid CIDR value: {alias.CIDR}";
                    return false;
                }
            }

            return true;
        }

        private bool IsValidIPAddress(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                return false;

            string[] parts = ipAddress.Split('.');
            if (parts.Length != 4)
                return false;

            foreach (string part in parts)
            {
                if (!int.TryParse(part, out int value) || value < 0 || value > 255)
                    return false;
            }

            return true;
        }
    }
}