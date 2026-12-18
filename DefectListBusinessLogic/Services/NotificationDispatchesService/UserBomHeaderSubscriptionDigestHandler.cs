using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using DefectListDomain.Models;
using DefectListDomain.Queries;
using DefectListDomain.Services.NotificationDispatchesService;

namespace DefectListBusinessLogic.Services.NotificationDispatchesService
{
    public class UserBomHeaderSubscriptionDigestHandler : INotificationHandler
    {
        private readonly IUserBomHeaderSubscriptionDigestBuilder _userBomHeaderSubscriptionDigestBuilder;
        private readonly IDefectListEmailService _emailService;
        private readonly IGetUserQuery _getUserQuery;

        public UserBomHeaderSubscriptionDigestHandler(
            IUserBomHeaderSubscriptionDigestBuilder userBomHeaderSubscriptionDigestBuilder,
            IDefectListEmailService emailService,
            IGetUserQuery getUserQuery)
        {
            _userBomHeaderSubscriptionDigestBuilder = userBomHeaderSubscriptionDigestBuilder;
            _emailService = emailService;
            _getUserQuery = getUserQuery;
        }

        public NotificationEventType EventType => NotificationEventType.UserBomHeaderSubscriptionDailyDigest;

        public async Task SendAsync(int userId, DateTime digestDate)
        {
            var dbUser = await _getUserQuery.Execute(userId);
            if (dbUser == null || !dbUser.IsActive)
                return;

            var content = await _userBomHeaderSubscriptionDigestBuilder.ExecuteAsync(userId, digestDate);

            if (string.IsNullOrEmpty(content))
                return;

            await _emailService.SendNotificationAsync(
                dbUser.Email,
                "Уведомление об изменениях в ДВ",
                content,
                true,
                new List<string>());
        }
    }
}