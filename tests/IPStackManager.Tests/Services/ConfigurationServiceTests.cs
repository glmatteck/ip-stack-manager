using System;
using System.Collections.Generic;
using System.IO;
using FluentAssertions;
using IPStackManager.Models;
using IPStackManager.Services;
using Xunit;

namespace IPStackManager.Tests.Services
{
    public class ConfigurationServiceTests : IDisposable
    {
        private readonly ConfigurationService _service;
        private readonly string _testConfigPath;

        public ConfigurationServiceTests()
        {
            _service = new ConfigurationService();
            _testConfigPath = Path.Combine(Path.GetTempPath(), $"test-config-{Guid.NewGuid()}.json");
        }

        public void Dispose()
        {
            if (File.Exists(_testConfigPath))
            {
                File.Delete(_testConfigPath);
            }
        }

        [Fact]
        public void CreateSampleConfiguration_ShouldCreateValidFile()
        {
            // Act
            _service.CreateSampleConfiguration(_testConfigPath);

            // Assert
            File.Exists(_testConfigPath).Should().BeTrue();
            var config = _service.LoadConfiguration(_testConfigPath);
            config.Should().NotBeNull();
            config.NICName.Should().NotBeNullOrEmpty();
            config.AliasIPs.Should().NotBeEmpty();
        }

        [Fact]
        public void LoadConfiguration_WithMissingFile_ShouldThrowException()
        {
            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => 
                _service.LoadConfiguration("nonexistent.json"));
        }

        [Fact]
        public void LoadConfiguration_WithValidFile_ShouldReturnConfiguration()
        {
            // Arrange
            _service.CreateSampleConfiguration(_testConfigPath);

            // Act
            var config = _service.LoadConfiguration(_testConfigPath);

            // Assert
            config.Should().NotBeNull();
            config.NICName.Should().Be("Ethernet");
            config.PrimaryIP.Should().Be("192.168.1.10");
            config.SubnetMask.Should().Be("255.255.255.0");
            config.CIDR.Should().Be(24);
            config.AliasIPs.Should().HaveCount(1);
            config.AliasIPs[0].IPAddress.Should().Be("192.168.1.20");
        }

        [Fact]
        public void ValidateConfiguration_WithValidConfig_ShouldReturnTrue()
        {
            // Arrange
            var config = new IPConfiguration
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

            // Act
            var result = _service.ValidateConfiguration(config, out string errorMessage);

            // Assert
            result.Should().BeTrue();
            errorMessage.Should().BeEmpty();
        }

        [Fact]
        public void ValidateConfiguration_WithNullConfig_ShouldReturnFalse()
        {
            // Act
            var result = _service.ValidateConfiguration(null!, out string errorMessage);

            // Assert
            result.Should().BeFalse();
            errorMessage.Should().Contain("null");
        }

        [Fact]
        public void ValidateConfiguration_WithEmptyNICName_ShouldReturnFalse()
        {
            // Arrange
            var config = new IPConfiguration
            {
                NICName = "",
                PrimaryIP = "192.168.1.10",
                SubnetMask = "255.255.255.0",
                CIDR = 24,
                AliasIPs = new List<AliasIP>
                {
                    new AliasIP { IPAddress = "192.168.1.20", SubnetMask = "255.255.255.0", CIDR = 24, SkipAsSource = false }
                }
            };

            // Act
            var result = _service.ValidateConfiguration(config, out string errorMessage);

            // Assert
            result.Should().BeFalse();
            errorMessage.Should().Contain("NICName");
        }

        [Fact]
        public void ValidateConfiguration_WithInvalidIPFormat_ShouldReturnFalse()
        {
            // Arrange
            var config = new IPConfiguration
            {
                NICName = "Ethernet",
                PrimaryIP = "999.999.999.999",
                SubnetMask = "255.255.255.0",
                CIDR = 24,
                AliasIPs = new List<AliasIP>
                {
                    new AliasIP { IPAddress = "192.168.1.20", SubnetMask = "255.255.255.0", CIDR = 24, SkipAsSource = false }
                }
            };

            // Act
            var result = _service.ValidateConfiguration(config, out string errorMessage);

            // Assert
            result.Should().BeFalse();
            errorMessage.Should().Contain("Invalid PrimaryIP format");
        }

        [Fact]
        public void ValidateConfiguration_WithInvalidCIDR_ShouldReturnFalse()
        {
            // Arrange
            var config = new IPConfiguration
            {
                NICName = "Ethernet",
                PrimaryIP = "192.168.1.10",
                SubnetMask = "255.255.255.0",
                CIDR = 33,
                AliasIPs = new List<AliasIP>
                {
                    new AliasIP { IPAddress = "192.168.1.20", SubnetMask = "255.255.255.0", CIDR = 24, SkipAsSource = false }
                }
            };

            // Act
            var result = _service.ValidateConfiguration(config, out string errorMessage);

            // Assert
            result.Should().BeFalse();
            errorMessage.Should().Contain("Invalid CIDR value");
        }

        [Fact]
        public void ValidateConfiguration_WithNoAliasIPs_ShouldReturnFalse()
        {
            // Arrange
            var config = new IPConfiguration
            {
                NICName = "Ethernet",
                PrimaryIP = "192.168.1.10",
                SubnetMask = "255.255.255.0",
                CIDR = 24,
                AliasIPs = new List<AliasIP>()
            };

            // Act
            var result = _service.ValidateConfiguration(config, out string errorMessage);

            // Assert
            result.Should().BeFalse();
            errorMessage.Should().Contain("At least one AliasIP is required");
        }

        [Fact]
        public void ValidateConfiguration_WithInvalidAliasIP_ShouldReturnFalse()
        {
            // Arrange
            var config = new IPConfiguration
            {
                NICName = "Ethernet",
                PrimaryIP = "192.168.1.10",
                SubnetMask = "255.255.255.0",
                CIDR = 24,
                AliasIPs = new List<AliasIP>
                {
                    new AliasIP
                    {
                        IPAddress = "invalid.ip.address",
                        SubnetMask = "255.255.255.0",
                        CIDR = 24,
                        SkipAsSource = false
                    }
                }
            };

            // Act
            var result = _service.ValidateConfiguration(config, out string errorMessage);

            // Assert
            result.Should().BeFalse();
            errorMessage.Should().Contain("Invalid IP format");
        }

        [Theory]
        [InlineData("192.168.1.1", true)]
        [InlineData("10.0.0.1", true)]
        [InlineData("255.255.255.255", true)]
        [InlineData("0.0.0.0", true)]
        [InlineData("256.1.1.1", false)]
        [InlineData("1.1.1", false)]
        [InlineData("invalid", false)]
        [InlineData("", false)]
        public void ValidateConfiguration_IPAddressValidation_ShouldWork(string ipAddress, bool shouldBeValid)
        {
            // Arrange
            var config = new IPConfiguration
            {
                NICName = "Ethernet",
                PrimaryIP = ipAddress,
                SubnetMask = "255.255.255.0",
                CIDR = 24,
                AliasIPs = new List<AliasIP>
                {
                    new AliasIP { IPAddress = "192.168.1.20", SubnetMask = "255.255.255.0", CIDR = 24, SkipAsSource = false }
                }
            };

            // Act
            var result = _service.ValidateConfiguration(config, out _);

            // Assert
            result.Should().Be(shouldBeValid);
        }

        [Theory]
        [InlineData(0, true)]
        [InlineData(8, true)]
        [InlineData(16, true)]
        [InlineData(24, true)]
        [InlineData(32, true)]
        [InlineData(-1, false)]
        [InlineData(33, false)]
        public void ValidateConfiguration_CIDRValidation_ShouldWork(int cidr, bool shouldBeValid)
        {
            // Arrange
            var config = new IPConfiguration
            {
                NICName = "Ethernet",
                PrimaryIP = "192.168.1.10",
                SubnetMask = "255.255.255.0",
                CIDR = cidr,
                AliasIPs = new List<AliasIP>
                {
                    new AliasIP { IPAddress = "192.168.1.20", SubnetMask = "255.255.255.0", CIDR = 24, SkipAsSource = false }
                }
            };

            // Act
            var result = _service.ValidateConfiguration(config, out _);

            // Assert
            result.Should().Be(shouldBeValid);
        }
    }
}