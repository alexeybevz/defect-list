namespace ReporterShared.Services.ActiveDirectoryService
{
    public interface ILdapServer
    {
        string Path { get; }
        string Domain { get; }
    }
}