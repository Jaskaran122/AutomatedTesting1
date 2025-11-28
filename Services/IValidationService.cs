namespace AutomatedTesting1.Services
{
    public interface IValidationService
    {
        bool IsPasswordStrong(string? password);
    }
}
