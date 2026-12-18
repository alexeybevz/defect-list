using System;
using System.Collections.Generic;

namespace DefectListDomain.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string ActiveDirectoryCN { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public string IsActiveLabel => IsActive ? "Активен" : "Отключен";
        public DateTime CreateDate { get; set; }
        public DateTime RecordDate { get; set; }
        public List<Role> Roles { get; set; }
        public DateTime? LastAuthenticationDate { get; set; }
    }
}