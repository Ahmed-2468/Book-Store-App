using BookStoreApp.Services.Interfaces;

namespace BookStoreApp.Services.Implementations
{
    public class ConsoleEmailService : IEmailService
    {

        private readonly ILogger<ConsoleEmailService> _logger;
        public ConsoleEmailService(ILogger<ConsoleEmailService> logger) => _logger = logger;

        public Task SendAsync(string to, string subject, string body)
        {
            _logger.LogWarning("EMAIL to {To} | {Subject} | {Body}", to, subject, body);
            return Task.CompletedTask;
        }
    }
}

