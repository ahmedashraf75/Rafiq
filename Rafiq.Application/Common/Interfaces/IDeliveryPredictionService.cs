using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IDeliveryPredictionService
    {
        Task<string> PredictAsync(
            IReadOnlyList<double> features,
            CancellationToken cancellationToken = default);
    }
}
