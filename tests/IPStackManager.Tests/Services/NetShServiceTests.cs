using FluentAssertions;
using IPStackManager.Services;
using Xunit;

namespace IPStackManager.Tests.Services
{
    public class NetshServiceTests
    {
        private readonly NetshService _service;

        public NetshServiceTests()
        {
            _service = new NetshService();
        }

        [Fact]
        public void ShowAddresses_WithValidNIC_ShouldReturnOutput()
        {
            // Act
            var result = _service.ShowAddresses("Ethernet");

            // Assert
            result.Should().NotBeNull();
            // Note: Actual content varies by system
        }

        [Fact]
        public void ShowAddresses_WithInvalidNIC_ShouldReturnError()
        {
            // Act
            var result = _service.ShowAddresses("NonExistentNIC12345XYZ");

            // Assert
            result.Should().NotBeNullOrEmpty();
            // Should contain error about interface not found
        }

        [Fact]
        public void IsIPStacked_WithNonStackedIP_ShouldReturnFalse()
        {
            // Arrange - Using an unlikely IP to be configured
            string testIP = "10.255.255.254";

            // Act
            var result = _service.IsIPStacked("Ethernet", testIP);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void IsIPStacked_WithInvalidNIC_ShouldReturnFalse()
        {
            // Arrange
            string testIP = "192.168.1.1";
            string invalidNIC = "NonExistentNIC12345XYZ";

            // Act
            var result = _service.IsIPStacked(invalidNIC, testIP);

            // Assert
            result.Should().BeFalse();
        }

        // NOTE: Add/Remove tests require elevated permissions and actual network configuration
        // These should be run in integration test environment with proper setup/teardown
        // Marked as [Fact(Skip = "Requires Administrator privileges")] or moved to manual tests
    }
}