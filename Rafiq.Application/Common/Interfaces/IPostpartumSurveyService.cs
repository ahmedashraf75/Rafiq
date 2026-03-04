using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IPostpartumSurveyService
    {
        Task<PostpartumSurvey> ProcessSurveyAsync(List<int> answers, Guid motherId);
    }
}
