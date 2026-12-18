using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DefectListDomain.Models;
using DefectListDomain.Queries;
using DefectListDomain.Services.NotificationDispatchesService;

namespace DefectListBusinessLogic.Services.NotificationDispatchesService
{
    public class BomItemsBzrChangesDailyDigestHandler : INotificationHandler
    {
        private readonly IBomItemsBzrChangesDailyDigestBuilder _bomItemsChangesDailyDigestBuilder;
        private readonly IDefectListEmailService _emailService;
        private readonly IGetUserQuery _getUserQuery;

        public BomItemsBzrChangesDailyDigestHandler(
            IBomItemsBzrChangesDailyDigestBuilder bomItemsChangesDailyDigestBuilder,
            IDefectListEmailService emailService,
            IGetUserQuery getUserQuery)
        {
            _bomItemsChangesDailyDigestBuilder = bomItemsChangesDailyDigestBuilder;
            _emailService = emailService;
            _getUserQuery = getUserQuery;
        }

        public NotificationEventType EventType => NotificationEventType.BomItemsBzrChangesDailyDigest;

        public async Task SendAsync(int userId, DateTime digestDate)
        {
            var dbUser = await _getUserQuery.Execute(userId);
            if (dbUser == null || !dbUser.IsActive)
                return;

            var content = await _bomItemsChangesDailyDigestBuilder.ExecuteAsync(digestDate);

            if (string.IsNullOrEmpty(content))
                return;

            await _emailService.SendNotificationAsync(
                dbUser.Email,
                "Изменения по БЗР в ДВ",
                content,
                true,
                new List<string>());
        }
    }
}