namespace Shared.Interfaces
{
    public interface IConfigSettingService
    {
        string GetBaseUrl();
        string GetSenderEmail();
        string GetSenderEmailPassword();
    }
}
