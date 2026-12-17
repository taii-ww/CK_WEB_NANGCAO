using SpaceBook.API.ML;

namespace SpaceBook.API.Services;

public interface IRoomForecastService
{
    Task<ModelMetricsInfo> TrainAsync(CancellationToken cancellationToken = default);
    Task<ForecastResult> GetForecastAsync(CancellationToken cancellationToken = default);
}
