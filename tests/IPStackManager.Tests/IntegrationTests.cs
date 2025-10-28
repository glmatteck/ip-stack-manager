using System;
using System.IO;
using FluentAssertions;
using IPStackManager.Services;
using IPStackManager.Tests.TestData;
using Xunit;

namespace IPStackManager.Tests
{
    public class IntegrationTests : IDisposable
    {
        private readonly ConfigurationService _configService;
        private readonly MockNetshService _netshService;
        private readonly string _testConfigPath;

        public IntegrationTests()
        {
            _configService = new ConfigurationService();
            _netshService = new MockNetshService();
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
        public void EndToEnd_CreateLoadValidate_ShouldSucceed()
        {
            // Arrange & Act
            _configService.CreateSampleConfiguration(_testConfigPath);
            var config = _configService.LoadConfiguration(_testConfigPath);
            var isValid = _configService.ValidateConfiguration(config, out string errorMessage);

            // Assert
            isValid.Should().BeTrue();
            errorMessage.Should().BeEmpty();
            config.NICName.Should().Be("Ethernet");
            config.AliasIPs.Should().HaveCount(1);
        }

        [Fact]
        public void EndToEnd_AddAliasIP_ShouldSucceed()
        {
            // Arrange
            _configService.CreateSampleConfiguration(_testConfigPath);
            var config = _configService.LoadConfiguration(_testConfigPath);
            var aliasIP = config.AliasIPs[0];

            // Act
            var isStackedBefore = _netshService.IsIPStacked(config.NICName, aliasIP.IPAddress);
            var addResult = _netshService.AddAddress(
                config.NICName, 
                aliasIP.IPAddress, 
                aliasIP.SubnetMask, 
                aliasIP.SkipAsSource);
            var isStackedAfter = _netshService.IsIPStacked(config.NICName, aliasIP.IPAddress);

            // Assert
            isStackedBefore.Should().BeFalse();
            addResult.Should().BeTrue();
            isStackedAfter.Should().BeTrue();
            _netshService.AddCallCount.Should().Be(1);
            _netshService.IsIPStackedCallCount.Should().Be(2);
        }

        [Fact]
        public void EndToEnd_RemoveAliasIP_ShouldSucceed()
        {
            // Arrange
            _configService.CreateSampleConfiguration(_testConfigPath);
            var config = _configService.LoadConfiguration(_testConfigPath);
            var aliasIP = config.AliasIPs[0];
            
            // Pre-stack the IP
            _netshService.AddAddress(
                config.NICName, 
                aliasIP.IPAddress, 
                aliasIP.SubnetMask, 
                aliasIP.SkipAsSource);

            // Act
            var isStackedBefore = _netshService.IsIPStacked(config.NICName, aliasIP.IPAddress);
            var removeResult = _netshService.RemoveAddress(config.NICName, aliasIP.IPAddress);
            var isStackedAfter = _netshService.IsIPStacked(config.NICName, aliasIP.IPAddress);

            // Assert
            isStackedBefore.Should().BeTrue();
            removeResult.Should().BeTrue();
            isStackedAfter.Should().BeFalse();
            _netshService.RemoveCallCount.Should().Be(1);
        }

        [Fact]
        public void EndToEnd_AddDuplicateIP_ShouldFail()
        {
            // Arrange
            _configService.CreateSampleConfiguration(_testConfigPath);
            var config = _configService.LoadConfiguration(_testConfigPath);
            var aliasIP = config.AliasIPs[0];
            
            // Add IP first time
            _netshService.AddAddress(
                config.NICName, 
                aliasIP.IPAddress, 
                aliasIP.SubnetMask, 
                aliasIP.SkipAsSource);

            // Act - Try to add again
            var addResult = _netshService.AddAddress(
                config.NICName, 
                aliasIP.IPAddress, 
                aliasIP.SubnetMask, 
                aliasIP.SkipAsSource);

            // Assert
            addResult.Should().BeFalse();
            _netshService.AddCallCount.Should().Be(2);
        }

        [Fact]
        public void EndToEnd_RemoveNonExistentIP_ShouldReturnFalse()
        {
            // Arrange
            _configService.CreateSampleConfiguration(_testConfigPath);
            var config = _configService.LoadConfiguration(_testConfigPath);
            var aliasIP = config.AliasIPs[0];

            // Act - Try to remove IP that's not stacked
            var removeResult = _netshService.RemoveAddress(config.NICName, aliasIP.IPAddress);

            // Assert
            removeResult.Should().BeFalse();
            _netshService.RemoveCallCount.Should().Be(1);
        }

        [Fact]
        public void EndToEnd_ShowAddresses_ShouldContainStackedIPs()
        {
            // Arrange
            _configService.CreateSampleConfiguration(_testConfigPath);
            var config = _configService.LoadConfiguration(_testConfigPath);
            var aliasIP = config.AliasIPs[0];
            
            _netshService.AddAddress(
                config.NICName, 
                aliasIP.IPAddress, 
                aliasIP.SubnetMask, 
                aliasIP.SkipAsSource);

            // Act
            var output = _netshService.ShowAddresses(config.NICName);

            // Assert
            output.Should().Contain(aliasIP.IPAddress);
            output.Should().Contain(config.NICName);
        }

        [Fact]
        public void EndToEnd_MockFailureScenario_ShouldHandleErrors()
        {
            // Arrange
            _configService.CreateSampleConfiguration(_testConfigPath);
            var config = _configService.LoadConfiguration(_testConfigPath);
            var aliasIP = config.AliasIPs[0];
            
            _netshService.SimulateFailure = true;

            // Act
            var addResult = _netshService.AddAddress(
                config.NICName, 
                aliasIP.IPAddress, 
                aliasIP.SubnetMask, 
                aliasIP.SkipAsSource);
            var removeResult = _netshService.RemoveAddress(config.NICName, aliasIP.IPAddress);
            var showOutput = _netshService.ShowAddresses(config.NICName);

            // Assert
            addResult.Should().BeFalse();
            removeResult.Should().BeFalse();
            showOutput.Should().Contain("Error");
        }
    }
}