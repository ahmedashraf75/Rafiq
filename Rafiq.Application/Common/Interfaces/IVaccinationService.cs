using Rafiq.Application.DTOs.Medical;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IVaccinationService
    {
        Task<VaccinationResponseDto> CreateVaccinationAsync(CreateVaccinationDto dto);
        Task<VaccinationResponseDto?> GetVaccinationByIdAsync(Guid id);
        Task<List<VaccinationResponseDto>> GetAllVaccinationsByChildIdAsync(Guid childId);
        Task<VaccinationResponseDto?> ScheduleVaccinationAsync(Guid id, ScheduleVaccinationDto dto);
        Task<VaccinationResponseDto?> MarkAsTakenAsync(Guid id, DateTime takenDate);
        Task DeleteVaccinationAsync(Guid id);
    }
}
