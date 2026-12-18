using System.Linq;
using System.Security.Principal;

namespace ReporterShared.Services.Auth
{
    public class CustomPrincipal : IPrincipal
    {
        private CustomIdentity _identity;

        public CustomIdentity Identity
        {
            get { return _identity ?? new AnonymousIdentity(); }
            set { _identity = value; }
        }

        #region IPrincipal Members
        IIdentity IPrincipal.Identity => Identity;

        public bool IsInRole(string role)
        {
            return _identity.Roles.Select(x => x.RoleName).Contains(role);
        }
        #endregion
    }
}