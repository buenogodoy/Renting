using Renting.Domain.Enums;
using Renting.Domain.Ports;

namespace Renting.Api.BackgroundJobs
{
    /// <summary>
    /// Background service that periodically retires vehicles older than the configured age threshold.
    /// </summary>
    public sealed class VehicleRetirementBackgroundService : BackgroundService
    {
        private readonly ILogger<VehicleRetirementBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private static readonly TimeSpan ExecutionInterval = TimeSpan.FromHours(24);

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleRetirementBackgroundService"/> class.
        /// </summary>
        /// <param name="logger">Structured logger instance.</param>
        /// <param name="serviceProvider">Service provider used to create scoped dependencies.</param>
        public VehicleRetirementBackgroundService(
            ILogger<VehicleRetirementBackgroundService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc />
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Vehicle retirement background service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await RetireOldVehicles(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error while retiring old vehicles.");
                }

                try
                {
                    await Task.Delay(ExecutionInterval, stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }

            _logger.LogInformation("Vehicle retirement background service stopped.");
        }

        private async Task RetireOldVehicles(CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();

            var vehicleRepository = scope.ServiceProvider.GetRequiredService<IVehicleRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var allVehicles = await vehicleRepository.GetAll(cancellationToken);
            var cutoff = DateTime.UtcNow.AddYears(-5);

            var candidates = allVehicles
                .Where(v => v.Status != VehicleStatus.Retired && v.ManufacturedAtUtc < cutoff)
                .ToList();

            if (candidates.Count == 0)
            {
                return;
            }

            foreach (var vehicle in candidates)
            {
                vehicle.MarkRetired();
                await vehicleRepository.Update(vehicle, cancellationToken);
            }

            await unitOfWork.Commit(cancellationToken);

            _logger.LogInformation(
                "Retired {Count} vehicles older than cutoff date {CutoffUtc}.",
                candidates.Count,
                cutoff);
        }
    }
}
