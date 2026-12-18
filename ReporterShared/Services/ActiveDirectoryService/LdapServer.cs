using ReporterShared.Services.ActiveDirectoryService;

namespace ReporterBusinessLogic.Services.ActiveDirectoryService
{
    public class LdapServer : ILdapServer
    {
        private readonly string path;
        private readonly string domain;

        public string Path { get { return path; } }
        public string Domain { get { return domain; } }

        public LdapServer(string path, string domain)
        {
            this.path = path;
            this.domain = domain;
        }
    }
}