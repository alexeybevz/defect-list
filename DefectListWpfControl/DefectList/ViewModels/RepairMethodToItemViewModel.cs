using System;

namespace DefectListWpfControl.DefectList.ViewModels
{
    public class RepairMethodToItemViewModel
    {
        public int Id { get; set; }
        public int RootItemId { get; set; }
        public string RootItemName { get; set; }
        public string ParentItem { get; set; }
        public string ChildItem { get; set; }
        public int RepairMethodId { get; set; }
        public string RepairMethodName { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
