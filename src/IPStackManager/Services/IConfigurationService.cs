using IPStackManager.Models;

namespace IPStackManager.Services
{
    public interface IConfigurationService
    {
        IPConfiguration LoadConfiguration(string filePath);
        void CreateSampleConfiguration(string filePath);
        bool ValidateConfiguration(IPConfiguration config, out string errorMessage);
    }
}