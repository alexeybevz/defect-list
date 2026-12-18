namespace ReporterShared.Services.ActiveDirectoryService
{
    public interface IAuthenticationService
    {
        IUser User { get; }
        bool Authenticate();
    }
}