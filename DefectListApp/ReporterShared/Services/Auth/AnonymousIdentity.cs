using ReporterShared.Services.ActiveDirectoryService;

namespace ReporterShared.Services.Auth
{
    public class AnonymousIdentity : CustomIdentity
    {
        public AnonymousIdentity()
            : base(new LdapUser(), 0, null)
        { }
    }
}