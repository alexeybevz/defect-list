using System.Collections.Generic;

namespace ReporterShared.Services.ActiveDirectoryService
{
    public interface IUser
    {
        string Name { get; set; }
        string CN { get; set; }
        string Email { get; set; }
        List<string> Roles { get; set; }
    }
}