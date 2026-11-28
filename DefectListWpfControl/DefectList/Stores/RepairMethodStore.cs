using System.Collections.Generic;
using System.Threading.Tasks;
using DefectListDomain.Models;
using DefectListDomain.Queries;
using DefectListDomain.Commands;

namespace DefectListWpfControl.DefectList.Stores
{
    public class RepairMethodStore
    {
        private readonly IGetAllRepairMethodsQuery _getAllQuery;
        private readonly ICreateRepairMethodCommand _createCommand;
        private readonly IDeleteRepairMethodCommand _deleteCommand;

        private readonly List<RepairMethod> _items = new List<RepairMethod>();
        public IReadOnlyList<RepairMethod> Items => _items;

        public event System.Action ItemsLoaded;
        public event System.Action<RepairMethod> ItemAdded;
        public event System.Action<int> ItemDeleted;

        public RepairMethodStore(IGetAllRepairMethodsQuery getAllQuery, ICreateRepairMethodCommand createCommand, IDeleteRepairMethodCommand deleteCommand)
        {
            _getAllQuery = getAllQuery;
            _createCommand = createCommand;
            _deleteCommand = deleteCommand;
        }

        public async Task LoadAsync()
        {
            var result = await _getAllQuery.Execute();
            _items.Clear();
            _items.AddRange(result);
            ItemsLoaded?.Invoke();
        }

        public async Task<RepairMethod> CreateAsync(string name)
        {
            var rm = new RepairMethod { Name = name };
            rm.Id = await _createCommand.Execute(rm);
            _items.Insert(0, rm);
            ItemAdded?.Invoke(rm);
            return rm;
        }

        public async Task DeleteAsync(int id)
        {
            await _deleteCommand.Execute(id);
            _items.RemoveAll(x => x.Id == id);
            ItemDeleted?.Invoke(id);
        }
    }
}
