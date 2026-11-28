using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DefectListDomain.Dtos;
using DefectListDomain.ExternalData;

namespace DefectListWpfControl.DefectList.Stores
{
    public class ProductsStore
    {
        private readonly IGetAllProductDtoQuery _getAllProductDtoQuery;
        private readonly IGetAllDistinctShopEntriesQuery _getAllDistinctShopEntriesQuery;
        private readonly SemaphoreSlim _designSpecificationsLock = new SemaphoreSlim(1, 1);
        private IReadOnlyList<ProductDto> _designSpecifications;
        public bool HasLoadedDesignSpecifications => _designSpecifications != null;

        public IReadOnlyList<ProductDto> LoadedDesignSpecifications
        {
            get
            {
                if (_designSpecifications == null)
                    throw new System.InvalidOperationException("Номенклатура еще не загружена.");

                return _designSpecifications;
            }
        }

        public ProductsStore(
            IGetAllProductDtoQuery getAllProductDtoQuery,
            IGetAllDistinctShopEntriesQuery getAllDistinctShopEntriesQuery)
        {
            _getAllProductDtoQuery = getAllProductDtoQuery;
            _getAllDistinctShopEntriesQuery = getAllDistinctShopEntriesQuery;
        }

        public async Task<IEnumerable<ProductDto>> GetAllDesignSpecifications(bool useCache = false)
        {
            if (!useCache)
                return await _getAllProductDtoQuery.ExecuteDesignSpecification();

            if (_designSpecifications != null)
                return _designSpecifications;

            await _designSpecificationsLock.WaitAsync();
            try
            {
                if (_designSpecifications == null)
                {
                    var products = await _getAllProductDtoQuery.ExecuteDesignSpecification();
                    _designSpecifications = products.ToList();
                }

                return _designSpecifications;
            }
            finally
            {
                _designSpecificationsLock.Release();
            }
        }

        public async Task<ProductDto> GetProductByDetals(string detals)
        {
            return await _getAllProductDtoQuery.ExecuteByDetals(detals);
        }

        public async Task<Dictionary<int, string>> GetAllDistinctShopEntries()
        {
            return await _getAllDistinctShopEntriesQuery.Execute();
        }
    }
}