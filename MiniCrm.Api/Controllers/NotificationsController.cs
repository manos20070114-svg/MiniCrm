using Microsoft.AspNetCore.Mvc;
using MiniCrm.Application.Notifications.GetNotificationHistory;
using MiniCrm.Application.Notifications.SendNotification;

namespace MiniCrm.Api.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly SendNotificationHandler _sendNotificationHandler;
        private readonly GetNotificationHistoryHandler _getNotificationHistoryHandler;

        public NotificationsController(SendNotificationHandler sendNotificationHandler,
            GetNotificationHistoryHandler getNotificationHistoryHandler)
        {
            _sendNotificationHandler = sendNotificationHandler;
            _getNotificationHistoryHandler = getNotificationHistoryHandler;
        }

        [HttpPost]
        public async Task<IActionResult> SendNotification(SendNotificationCommand command, CancellationToken cancellationToken)
        {
            var results = await _sendNotificationHandler.HandleAsync(command, cancellationToken);

            return Ok(results);
        }

        // GET api/notifications/{contactId} -> the history of one contact, newest first
        [HttpGet("{contactId}")]
        public async Task<IActionResult> GetHistory(Guid contactId, CancellationToken cancellationToken)
        {
            var history = await _getNotificationHistoryHandler.HandleAsync(new GetNotificationHistoryQuery(contactId), cancellationToken);

            return Ok(history);
        }
    }
}
