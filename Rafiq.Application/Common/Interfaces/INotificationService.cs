using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface INotificationService
    {
        /// <summary>
        /// Sends a Firebase Cloud Messaging (FCM) push notification to a specific device.
        /// </summary>
        /// <param name="deviceToken">The FCM registration token of the target device.</param>
        /// <param name="title">The notification title shown on the device.</param>
        /// <param name="body">The notification body text shown on the device.</param>
        Task SendPushNotificationAsync(string deviceToken, string title, string body);

        /// <summary>
        /// Saves a notification record to the database for in-app notification history.
        /// </summary>
        /// <param name="userId">The user who receives the in-app notification.</param>
        /// <param name="title">Notification title.</param>
        /// <param name="message">Notification message body.</param>
        /// <param name="relatedEntityType">Optional — e.g. "PostpartumSurvey".</param>
        /// <param name="relatedEntityId">Optional — the ID of the related entity.</param>
        Task SaveInAppNotificationAsync(Guid userId, string title, string message,
            string? relatedEntityType = null, Guid? relatedEntityId = null);
    }
}
