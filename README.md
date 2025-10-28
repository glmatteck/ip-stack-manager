# IP Stack Manager

A Windows console application for managing IPv4 address stacking on network interfaces using Windows `netsh`.

## Table of Contents
- [Overview](#overview)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Project Structure](#project-structure)
- [Development](#development)
- [Troubleshooting](#troubleshooting)

---

## Overview

### Features
- ✅ Interactive console menu
- ✅ JSON-based configuration
- ✅ Real-time IP status checking
- ✅ Smart add/remove operations
- ✅ Comprehensive error handling
- ✅ Full unit test coverage

### Requirements
- **.NET 9.0** or later
- **Windows OS** (Windows 10/11, Windows Server 2016+)
- **Administrator privileges** (required for netsh operations)

### Architecture
- **Service Layer Pattern** - Business logic in services
- **Dependency Injection Ready** - Interface-based design
- **SOLID Principles** - Clean, testable code

**Technology Stack**: C# 13, .NET 9.0, xUnit, Moq, FluentAssertions, coverlet.collector

---

## Getting Started

### Quick Start

1. **Build and test**
   ```powershell
   dotnet build
   dotnet test
   ```

2. **Run as Administrator**
   ```powershell
   cd src/IPStackManager
   dotnet run
   ```

### First Run Setup

The application creates a sample `ipconfig.json` on first run:

```json
{
  "nicName": "Ethernet",
  "primaryIP": "192.168.1.10",
  "subnetMask": "255.255.255.0",
  "cidr": 24,
  "aliasIPs": [
    {
      "ipAddress": "192.168.1.20",
      "subnetMask": "255.255.255.0",
      "cidr": 24,
      "skipAsSource": true
    }
  ]
}
```

**Edit this file** with your actual network settings before proceeding.

---

## Configuration

### Finding Your NIC Name

```powershell
# PowerShell
Get-NetAdapter | Select-Object Name, InterfaceDescription

# Command Prompt
netsh interface show interface
```

### Configuration Properties

| Property | Type | Description |
|----------|------|-------------|
| `nicName` | string | Network interface name (e.g., "Ethernet", "Wi-Fi") |
| `primaryIP` | string | Primary IP address of the NIC |
| `subnetMask` | string | Subnet mask in dotted decimal notation |
| `cidr` | integer | CIDR notation (0-32) |
| `aliasIPs` | array | List of alias IP configurations |

**Alias IP Properties:**
- `ipAddress` - Alias IP to stack
- `subnetMask` - Subnet mask for alias
- `cidr` - CIDR notation
- `skipAsSource` - Skip as source address (boolean)

### Example with Multiple IPs

```json
{
  "nicName": "Ethernet",
  "primaryIP": "192.168.100.10",
  "subnetMask": "255.255.255.0",
  "cidr": 24,
  "aliasIPs": [
    {
      "ipAddress": "192.168.100.20",
      "subnetMask": "255.255.255.0",
      "cidr": 24,
      "skipAsSource": true
    },
    {
      "ipAddress": "192.168.100.30",
      "subnetMask": "255.255.255.0",
      "cidr": 24,
      "skipAsSource": false
    }
  ]
}
```

---

## Project Structure

```
IPStackManager/
├── IPStackManager.sln
├── README.md
│
├── src/IPStackManager/
│   ├── IPStackManager.csproj
│   ├── Program.cs                   # Entry point
│   ├── Models/                      # Data models
│   │   ├── IPConfiguration.cs
│   │   └── AliasIP.cs
│   ├── Services/                    # Business logic
│   │   ├── IConfigurationService.cs
│   │   ├── ConfigurationService.cs
│   │   ├── INetshService.cs
│   │   └── NetshService.cs
│   └── Utils/
│       └── ConsoleHelper.cs         # Console utilities
│
└── tests/IPStackManager.Tests/
    ├── Services/                    # Service tests (18 tests)
    ├── TestData/MockNetshService.cs # Test mocks
    └── IntegrationTests.cs          # End-to-end tests (8 tests)
```

---

## Development

### Building and Running

```powershell
# Build
dotnet build

# Run tests with coverage
dotnet test /p:CollectCoverage=true

# Run application (requires admin)
cd src/IPStackManager
dotnet run

# Publish self-contained
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

**Output location**: `src/IPStackManager/bin/Release/net9.0/win-x64/publish/`

### Code Guidelines

- **Naming**: PascalCase for public members, camelCase for locals
- **Organization**: One class per file, interfaces start with 'I'
- **Testing**: Maintain 80%+ coverage, especially for services

### Key Services

**IConfigurationService**: JSON config management, validation
**INetshService**: Network interface operations via netsh
**ConsoleHelper**: Color-coded console output utilities

---

## Troubleshooting

### Common Issues

**"Must be run as Administrator"**
- Right-click executable → "Run as administrator"
- Or use elevated PowerShell/Command Prompt

**"Configuration file not found" / "Invalid NIC name"**
- First run creates sample config automatically
- Find correct NIC name: `netsh interface show interface`
- Update `ipconfig.json` with exact interface name

**"Failed to add/remove IP"**
- Check if IP already exists: `netsh interface ipv4 show addresses`
- Verify administrator privileges
- Ensure configuration syntax is correct

**Integration Tests Failing**
- Unit tests should always pass (use mocks)
- Integration tests require administrator rights and valid network config

---

## Contributing

1. Fork repository and create feature branch
2. Write tests for new functionality
3. Ensure all tests pass: `dotnet test`
4. Follow project coding standards
5. Submit pull request

### Test Coverage Goals
- **Services**: 100% coverage (critical business logic)
- **Overall**: 80%+ code coverage
- **Current**: 26 tests total

---

## License

MIT License

---

## Changelog

### Version 1.0.0 (Current)
- Initial release with JSON configuration
- Interactive console menu
- Full test coverage with mocks
- Add/remove alias IP operations

### Planned Features
- [ ] Multiple configuration file support
- [ ] Batch operations
- [ ] PowerShell module wrapper
- [ ] Configuration file watching

---

**Last Updated**: October 2025  
**Version**: 1.0.0