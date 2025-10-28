using System;
using IPStackManager.Models;
using IPStackManager.Services;
using IPStackManager.Utils;

const string ConfigFileName = "ipconfig.json";
IConfigurationService configService = new ConfigurationService();
INetshService netshService = new NetshService();

Console.Title = "IP Address Stack Manager";

if (!IsAdministrator())
{
    ConsoleHelper.WriteError("ERROR: This application must be run as Administrator!");
    ConsoleHelper.PauseForUser();
    return;
}

while (true)
{
    try
    {
        var config = LoadAndValidateConfiguration();
        if (config == null)
        {
            ConsoleHelper.PauseForUser();
            return;
        }

        ShowMenu(config);
    }
    catch (Exception ex)
    {
        ConsoleHelper.WriteError($"\nERROR: {ex.Message}");
        ConsoleHelper.PauseForUser();
    }
}

// ============================================================================
// Local Functions
// ============================================================================

bool IsAdministrator()
{
    var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
    var principal = new System.Security.Principal.WindowsPrincipal(identity);
    return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
}

IPConfiguration? LoadAndValidateConfiguration()
{
    try
    {
        var config = configService.LoadConfiguration(ConfigFileName);
        
        if (!configService.ValidateConfiguration(config, out string errorMessage))
        {
            ConsoleHelper.WriteError($"ERROR: Configuration validation failed: {errorMessage}");
            return null;
        }

        return config;
    }
    catch (System.IO.FileNotFoundException)
    {
        ConsoleHelper.WriteError($"ERROR: Configuration file '{ConfigFileName}' not found!");
        Console.WriteLine("\nCreating sample configuration file...");
        configService.CreateSampleConfiguration(ConfigFileName);
        ConsoleHelper.WriteSuccess($"Sample config created. Please edit '{ConfigFileName}' with your settings.");
        return null;
    }
    catch (Exception ex)
    {
        ConsoleHelper.WriteError($"ERROR: Failed to load configuration: {ex.Message}");
        return null;
    }
}

void ShowMenu(IPConfiguration config)
{
    Console.Clear();
    ConsoleHelper.WriteInfo("═══════════════════════════════════════════════");
    ConsoleHelper.WriteInfo("       IP Address Stack Manager");
    ConsoleHelper.WriteInfo("═══════════════════════════════════════════════");
    Console.WriteLine();

    Console.WriteLine("1. Show Current NIC Configuration");
    Console.WriteLine("2. Show Configuration File Settings");
    Console.WriteLine("3. Check Alias IP Status");
    Console.WriteLine("4. Add/Remove Alias IP Addresses");
    Console.WriteLine("5. Exit");
    Console.WriteLine();
    Console.Write("Select an option: ");

    string? choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            ShowCurrentNICConfig(config);
            break;
        case "2":
            ShowConfigFile(config);
            break;
        case "3":
            CheckAliasStatus(config);
            break;
        case "4":
            ManageAliasIPs(config);
            break;
        case "5":
            Environment.Exit(0);
            break;
        default:
            ConsoleHelper.WriteWarning("Invalid selection. Please try again.");
            ConsoleHelper.PauseForUser();
            break;
    }
}

void ShowCurrentNICConfig(IPConfiguration config)
{
    ConsoleHelper.WriteSuccess("Current NIC Configuration:");
    Console.WriteLine("─────────────────────────────────────────────");
    
    string output = netshService.ShowAddresses(config.NICName);
    Console.WriteLine(output);
    ConsoleHelper.PauseForUser();
}

void ShowConfigFile(IPConfiguration config)
{
    ConsoleHelper.WriteSuccess("Configuration File Settings:");
    Console.WriteLine("─────────────────────────────────────────────");
    Console.WriteLine($"NIC Name:      {config.NICName}");
    Console.WriteLine($"Primary IP:    {config.PrimaryIP}");
    Console.WriteLine($"Subnet Mask:   {config.SubnetMask}");
    Console.WriteLine($"CIDR:          /{config.CIDR}");
    Console.WriteLine();
    Console.WriteLine("Alias IP Addresses:");
    
    for (int i = 0; i < config.AliasIPs.Count; i++)
    {
        var alias = config.AliasIPs[i];
        Console.WriteLine($"  [{i + 1}] {alias.IPAddress}/{alias.CIDR} (SkipAsSource: {alias.SkipAsSource})");
    }
    
    ConsoleHelper.PauseForUser();
}

void CheckAliasStatus(IPConfiguration config)
{
    ConsoleHelper.WriteSuccess("Checking Alias IP Status:");
    Console.WriteLine("─────────────────────────────────────────────");

    foreach (var alias in config.AliasIPs)
    {
        bool isStacked = netshService.IsIPStacked(config.NICName, alias.IPAddress);
        Console.Write($"  {alias.IPAddress}: ");
        
        if (isStacked)
        {
            ConsoleHelper.WriteSuccess("✓ STACKED");
        }
        else
        {
            ConsoleHelper.WriteWarning("✗ NOT STACKED");
        }
    }
    
    ConsoleHelper.PauseForUser();
}

void ManageAliasIPs(IPConfiguration config)
{
    ConsoleHelper.WriteSuccess("Manage Alias IP Addresses:");
    Console.WriteLine("─────────────────────────────────────────────");

    Console.WriteLine("Available Alias IPs:");
    for (int i = 0; i < config.AliasIPs.Count; i++)
    {
        var alias = config.AliasIPs[i];
        bool isStacked = netshService.IsIPStacked(config.NICName, alias.IPAddress);
        string status = isStacked ? "[STACKED]" : "[NOT STACKED]";
        string action = isStacked ? "Remove" : "Add";
        
        Console.WriteLine($"  {i + 1}. {alias.IPAddress} {status} - {action}");
    }
    Console.WriteLine($"  {config.AliasIPs.Count + 1}. Back to Main Menu");
    Console.WriteLine();
    Console.Write("Select an alias IP to toggle: ");

    if (int.TryParse(Console.ReadLine(), out int selection))
    {
        if (selection > 0 && selection <= config.AliasIPs.Count)
        {
            var alias = config.AliasIPs[selection - 1];
            bool isStacked = netshService.IsIPStacked(config.NICName, alias.IPAddress);
            
            if (isStacked)
            {
                RemoveAliasIP(config, alias);
            }
            else
            {
                AddAliasIP(config, alias);
            }
        }
        else if (selection == config.AliasIPs.Count + 1)
        {
            return;
        }
        else
        {
            ConsoleHelper.WriteError("ERROR: Invalid selection.");
            ConsoleHelper.PauseForUser();
        }
    }
    else
    {
        ConsoleHelper.WriteError("ERROR: Invalid input. Please enter a number.");
        ConsoleHelper.PauseForUser();
    }
}

void AddAliasIP(IPConfiguration config, AliasIP alias)
{
    Console.WriteLine();
    ConsoleHelper.WriteWarning($"Adding alias IP: {alias.IPAddress}");

    bool success = netshService.AddAddress(
        config.NICName, 
        alias.IPAddress, 
        alias.SubnetMask, 
        alias.SkipAsSource);
    
    if (success)
    {
        ConsoleHelper.WriteSuccess($"SUCCESS: Alias IP {alias.IPAddress} added successfully!");
    }
    else
    {
        ConsoleHelper.WriteError($"ERROR: Failed to add alias IP {alias.IPAddress}");
    }
    
    ConsoleHelper.PauseForUser();
}

void RemoveAliasIP(IPConfiguration config, AliasIP alias)
{
    Console.WriteLine();
    ConsoleHelper.WriteWarning($"Removing alias IP: {alias.IPAddress}");

    bool success = netshService.RemoveAddress(config.NICName, alias.IPAddress);
    
    if (success)
    {
        ConsoleHelper.WriteSuccess($"SUCCESS: Alias IP {alias.IPAddress} removed successfully!");
    }
    else
    {
        ConsoleHelper.WriteError($"ERROR: Failed to remove alias IP {alias.IPAddress}");
    }
    
    ConsoleHelper.PauseForUser();
}