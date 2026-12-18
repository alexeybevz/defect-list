using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DefectListDomain.Models;
using DefectListDomain.Queries;
using DefectListDomain.Commands;

namespace DefectListWpfControl.DefectList.Stores
{
    public class RepairMethodToItemStore
    {
        private readonly IGetAllRepairMethodToItemQuery _getAllQuery;
        private readonly ICreateRepairMethodToItemCommand _createCommand;
        private readonly IReplaceRepairMethodToItemBindingsCommand _replaceCommand;
        private readonly IDeleteRepairMethodToItemCommand _deleteCommand;

        private readonly List<RepairMethodToItem> _items = new List<RepairMethodToItem>();
        public IReadOnlyList<RepairMethodToItem> Items => _items;

        public event System.Action ItemsLoaded;
        public event System.Action<RepairMethodToItem> ItemAdded;
        public event System.Action<int> ItemDeleted;

        public RepairMethodToItemStore(
            IGetAllRepairMethodToItemQuery getAllQuery,
            ICreateRepairMethodToItemCommand createCommand,
            IReplaceRepairMethodToItemBindingsCommand replaceCommand,
            IDeleteRepairMethodToItemCommand deleteCommand)
        {
            _getAllQuery = getAllQuery;
            _createCommand = createCommand;
            _replaceCommand = replaceCommand;
            _deleteCommand = deleteCommand;
        }

        public async Task LoadAsync()
        {
            var result = await _getAllQuery.Execute();
            _items.Clear();
            _items.AddRange(result);
            ItemsLoaded?.Invoke();
        }

        public async Task<RepairMethodToItem> CreateAsync(RepairMethodToItem item)
        {
            item.Id = await _createCommand.Execute(item);
            _items.Insert(0, item);
            ItemAdded?.Invoke(item);
            return item;
        }

        public async Task ReplaceAsync(IEnumerable<int> existingIds, IList<RepairMethodToItem> items)
        {
            var ids = existingIds.ToArray();
            var insertedItems = await _replaceCommand.Execute(ids, items);

            _items.RemoveAll(x => ids.Contains(x.Id));
            for (var i = 0; i < items.Count; i++)
            {
                items[i].Id = insertedItems[i].Id;
                items[i].CreateDate = insertedItems[i].CreateDate;
                _items.Insert(i, items[i]);
            }

            ItemsLoaded?.Invoke();
        }

        public async Task DeleteAsync(int id)
        {
            await _deleteCommand.Execute(id);
            _items.RemoveAll(x => x.Id == id);
            ItemDeleted?.Invoke(id);
        }
    }
}
