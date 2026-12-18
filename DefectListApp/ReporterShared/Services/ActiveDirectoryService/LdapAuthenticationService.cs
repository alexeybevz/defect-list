using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Net;
using ReporterShared.Services.ActiveDirectoryService;

namespace ReporterBusinessLogic.Services.ActiveDirectoryService
{
    public class LdapAuthenticationService : IAuthenticationService
    {
        private readonly ILdapServer ldapServer;
        private IUser ldapUser;
        private readonly NetworkCredential networkCredential;
        private readonly bool isUseCurrentAuthorizeUser;

        public IUser User { get { return ldapUser; } }

        public LdapAuthenticationService(ILdapServer ldapServer, NetworkCredential networkCredential, bool isUseCurrentAuthorizeUser)
        {
            this.ldapServer = ldapServer;
            this.networkCredential = networkCredential;
            this.isUseCurrentAuthorizeUser = isUseCurrentAuthorizeUser;
        }

        public bool Authenticate()
        {
            DirectoryEntry entry;

            if (isUseCurrentAuthorizeUser)
                entry = new DirectoryEntry(ldapServer.Path, null, null);
            else
            {
                string domainAndUsername = $@"{ldapServer.Domain}\{networkCredential.UserName}";
                entry = new DirectoryEntry(ldapServer.Path, domainAndUsername, networkCredential.Password);
            }

            try
            {
                // Bind to the native AdsObject to force authentication.
                object obj = entry.NativeObject;

                SearchResult result = GetUser(entry, networkCredential.UserName);
                if (result == null)
                    return false;

                ldapUser = new LdapUser();
                ldapUser.Name = networkCredential.UserName;
                ldapUser.CN = (string)result.Properties["cn"][0];
                ldapUser.Email = (string)result.Properties["mail"][0];
                ldapUser.Roles = GetUserRoles(entry);
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        private List<string> GetUserRoles(DirectoryEntry entry)
        {
            var groupNames = new List<string>();

            try
            {
                using (var search = new DirectorySearcher(entry))
                {
                    search.Filter = string.Format("(cn={0})", ldapUser.CN);
                    search.PropertiesToLoad.Add("memberOf");

                    SearchResult result = search.FindOne();

                    foreach (string property in result.Properties["memberOf"])
                    {
                        string dn = property;
                        string groupValue = "";

                        string[] keyValuePair = dn.Split(',');
                        string[] groupKeyValuePair = keyValuePair[0].Split('=');
                        groupValue = groupKeyValuePair[1];

                        groupNames.Add(groupValue);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error obtaining group names. " + ex.Message);
            }

            return groupNames.OrderBy(x => x).ToList();
        }

        private SearchResult GetUser(DirectoryEntry entry, string userName)
        {
            using (var search = new DirectorySearcher(entry))
            {
                search.Filter = String.Format("(SAMAccountName={0})", userName);
                search.PropertiesToLoad.Add("cn");
                search.PropertiesToLoad.Add("mail");
                return search.FindOne();
            }
        }
    }
}