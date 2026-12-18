using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using ReporterShared.Services.ActiveDirectoryService;

namespace ReporterBusinessLogic.Services.ActiveDirectoryService
{
    public class LdapUserSearcher
    {
        private readonly ILdapServer ldapServer;

        public LdapUserSearcher(ILdapServer ldapServer)
        {
            this.ldapServer = ldapServer;
        }

        public IEnumerable<IUser> GetAllUsers()
        {
            var ldapUsers = new List<IUser>();

            using (var context = new PrincipalContext(ContextType.Domain, ldapServer.Domain))
            {
                using (var searcher = new PrincipalSearcher(new UserPrincipal(context)))
                {
                    var actualUsers = searcher
                        .FindAll()
                        .Select(x => x.GetUnderlyingObject() as DirectoryEntry)
                        .Where(x => x.Path.Contains("CN=Users"))
                        .ToList();

                    foreach (var user in actualUsers)
                    {
                        var ldapUser = new LdapUser();
                        ldapUser.CN = (string)user.Properties["cn"][0];
                        ldapUser.Name = (string)user.Properties["samAccountName"][0];

                        try
                        {
                            ldapUser.Email = (string)user.Properties["mail"][0];
                        }
                        catch (Exception)
                        {
                            ldapUser.Email = "";
                        }

                        if (!(string.IsNullOrEmpty(ldapUser.Email)))
                            ldapUsers.Add(ldapUser);
                    }
                }
            }

            return ldapUsers.OrderBy(x => x.Name).ToList();
        }
    }
}