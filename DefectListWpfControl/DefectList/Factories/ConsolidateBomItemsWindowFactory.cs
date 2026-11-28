using System.Collections.Generic;
using System.Threading.Tasks;
using DefectListDomain.Commands;
using DefectListDomain.CreatingReports;
using DefectListDomain.ExternalData;
using DefectListDomain.Models;
using DefectListDomain.Queries;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.DefectList.Views;

namespace DefectListWpfControl.DefectList.Factories
{
    public class ConsolidateBomItemsWindowFactory
    {
        private readonly IRouteMapFactory _routeMapFactory;
        private readonly IGetAllProductDtoQuery _getAllProductDtoQuery;
        private readonly IGetAllWpDtoQuery _getAllWpDtoQuery;
        private readonly IGetAllMapsBomItemToRouteChartsQuery _getAllMapsBomItemToRouteChartsQuery;
        private readonly ICreateMapBomItemToRouteChartCommand _createMapBomItemToRouteChartCommand;
        private readonly IGetAllRouteMapDtoQuery _getAllRouteMapDtoQuery;
        private readonly IExportCreatedRouteMapsReport _exportCreatedRouteMapsReport;

        public ConsolidateBomItemsWindowFactory(
            IRouteMapFactory routeMapFactory,
            IGetAllProductDtoQuery getAllProductDtoQuery,
            IGetAllWpDtoQuery getAllWpDtoQuery,
            IGetAllMapsBomItemToRouteChartsQuery getAllMapsBomItemToRouteChartsQuery,
            ICreateMapBomItemToRouteChartCommand createMapBomItemToRouteChartCommand,
            IGetAllRouteMapDtoQuery getAllRouteMapDtoQuery,
            IExportCreatedRouteMapsReport exportCreatedRouteMapsReport)
        {
            _routeMapFactory = routeMapFactory;
            _getAllProductDtoQuery = getAllProductDtoQuery;
            _getAllWpDtoQuery = getAllWpDtoQuery;
            _getAllMapsBomItemToRouteChartsQuery = getAllMapsBomItemToRouteChartsQuery;
            _createMapBomItemToRouteChartCommand = createMapBomItemToRouteChartCommand;
            _getAllRouteMapDtoQuery = getAllRouteMapDtoQuery;
            _exportCreatedRouteMapsReport = exportCreatedRouteMapsReport;
        }

        public async Task<ConsolidateBomItemsWindow> CreateAsync(IBomHeader bomHeader, IEnumerable<BomItemViewModel> consolidateBomItems)
        {
            var vm = await ConsolidateBomItemsViewModel.CreateAsync(
                bomHeader,
                consolidateBomItems,
                _routeMapFactory,
                _getAllProductDtoQuery,
                _getAllWpDtoQuery,
                _getAllMapsBomItemToRouteChartsQuery,
                _createMapBomItemToRouteChartCommand,
                _getAllRouteMapDtoQuery,
                _exportCreatedRouteMapsReport);

            return new ConsolidateBomItemsWindow() { DataContext = vm };
        }
    }
}