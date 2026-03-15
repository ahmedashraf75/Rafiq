using System.Collections.Generic;

namespace Rafiq.Application.DTOs
{
    public class DeliveryPredictionRequestDto
    {
        public List<double> Features { get; set; } = new();
    }
}
