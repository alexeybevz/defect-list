using System.Collections.Generic;

namespace ReporterShared.Services.ActiveDirectoryService
{
    public class LdapUser : IUser
    {
        public string Name { get; set; }
        public string CN { get; set; }
        public string Email { get; set; }
        public List<string> Roles { get; set; }
    }
}