using System.Collections.Generic;
using System.Security.Principal;
using ReporterShared.Services.ActiveDirectoryService;

namespace ReporterShared.Services.Auth
{
    public class CustomIdentity : IIdentity
    {
        public CustomIdentity(IUser user, int appUserId, List<Role> appRoles)
        {
            UserId = appUserId;
            Name = user.Name;
            CN = user.CN;
            Email = user.Email;
            ActiveDirectoryRoles = user.Roles;
            Roles = appRoles;
        }

        public int UserId { get; }
        public string Name { get; }
        public string CN { get; }
        public string Email { get; }
        public List<string> ActiveDirectoryRoles { get; }
        public List<Role> Roles { get; }

        #region IIdentity Members
        public string AuthenticationType => "Custom authentication";
        public bool IsAuthenticated => !string.IsNullOrEmpty(Name);
        #endregion
    }
}