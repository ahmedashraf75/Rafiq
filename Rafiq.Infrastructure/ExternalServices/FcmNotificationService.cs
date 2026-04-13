using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.General;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Threading.Tasks;
// Note: FirebaseAdmin.Messaging types are fully qualified below to avoid CS0104 ambiguity
// with Rafiq.Domain.Entities.General.Notification.

namespace Rafiq.Infrastructure.ExternalServices
{
    /// <summary>
    /// Sends Firebase Cloud Messaging (FCM) push notifications to mobile devices
    /// and saves in-app notification records to the database.
    ///
    /// Registered as a Singleton because FirebaseApp must only be initialised once.
    /// Uses IServiceScopeFactory to safely resolve the Scoped ApplicationDbContext
    /// from within this Singleton service.
    /// </summary>
    public class FcmNotificationService : INotificationService
    {
        // Used to create a fresh DI scope each time we need the Scoped DbContext.
        // This is the correct pattern for consuming Scoped services from a Singleton.
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<FcmNotificationService> _logger;

        public FcmNotificationService(IServiceScopeFactory scopeFactory, IConfiguration configuration, ILogger<FcmNotificationService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;

            // Initialise Firebase only once for the entire application lifetime
            if (FirebaseApp.DefaultInstance == null)
            {
                string? keyPath = configuration["Firebase:ServiceAccountKeyPath"];

                if (string.IsNullOrWhiteSpace(keyPath) || !System.IO.File.Exists(keyPath))
                {
                    _logger.LogWarning("Firebase:ServiceAccountKeyPath is not configured or the credential file does not exist. Push notifications will be disabled.");
                }
                else
                {
                    FirebaseApp.Create(new AppOptions
                    {
                        Credential = GoogleCredential.FromFile(keyPath)
                    });
                }
            }
        }

        /// <inheritdoc/>
        public async Task SendPushNotificationAsync(string deviceToken, string title, string body)
        {
            
            if (string.IsNullOrWhiteSpace(deviceToken))
            {
                _logger.LogWarning("Attempted to send FCM notification but device token is empty.");
                return;
            }

            if (FirebaseApp.DefaultInstance == null)
            {
                _logger.LogWarning("Firebase is not initialized. Skipping push notification.");
                return;
            }

            var message = new Message
            {
                Token = deviceToken,
                Notification = new FirebaseAdmin.Messaging.Notification
                {
                    Title = title,
                    Body = body
                }, 
                Android = new AndroidConfig
                {
                    // Ensures the notification appears even when the app is in the background
                    Priority = Priority.High
                },
                Apns = new ApnsConfig
                {
                    Aps = new Aps
                    {
                        // Plays the default sound on iOS
                        Sound = "default"
                    }
                }
            };

            try
            {
                _logger.LogInformation("Sending FCM notification to token: {DeviceToken}", deviceToken);
                string messageId = await FirebaseMessaging.DefaultInstance.SendAsync(message);
                _logger.LogInformation("Firebase response: {MessageId}", messageId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send Firebase notification: {ErrorMessage}", ex.Message);
            }
        }

        /// <inheritdoc/>
        public async Task SaveInAppNotificationAsync(
            Guid userId,
            string title,
            string message,
            string? relatedEntityType = null,
            Guid? relatedEntityId = null)
        {
            // Create a new scope to safely resolve the Scoped ApplicationDbContext
            // from within this Singleton service.
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Use fully-qualified type to distinguish from FirebaseAdmin.Messaging.Notification
            var notification = new Domain.Entities.General.Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                IsRead = false,
                RelatedEntityType = relatedEntityType,
                RelatedEntityId = relatedEntityId
            };

            context.Notifications.Add(notification);
            await context.SaveChangesAsync();
        }
    }
}
