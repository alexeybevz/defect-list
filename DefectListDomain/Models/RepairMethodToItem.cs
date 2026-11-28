using System;

namespace DefectListDomain.Models
{
    public class RepairMethodToItem
    {
        public int Id { get; set; }
        public int RootItemId { get; set; }
        public string ParentItem { get; set; }
        public string ChildItem { get; set; }
        public int RepairMethodId { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
