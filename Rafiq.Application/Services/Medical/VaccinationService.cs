using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.Medical
{
    public class VaccinationService : IVaccinationService
    {
        private readonly IVaccinationRepository _vaccinationRepo;

        public VaccinationService(IVaccinationRepository vaccinationRepo)
        {
            _vaccinationRepo = vaccinationRepo;
        }

        public async Task<VaccinationResponseDto> CreateVaccinationAsync(CreateVaccinationDto dto)
        {
            var vaccination = new Vaccination
            {
                ChildID = dto.ChildId,
                VaccineName = dto.VaccineName,
                AgeGroup = dto.AgeGroup,
                DueDate = dto.DueDate
            };

            await _vaccinationRepo.AddAsync(vaccination);
            await _vaccinationRepo.SaveChangesAsync();

            return MapToResponse(vaccination);
        }

        public async Task<VaccinationResponseDto?> GetVaccinationByIdAsync(Guid id)
        {
            var vaccination = await _vaccinationRepo.GetByIdAsync(id);
            if (vaccination == null) return null;
            return MapToResponse(vaccination);
        }

        public async Task<List<VaccinationResponseDto>> GetAllVaccinationsByChildIdAsync(Guid childId)
        {
            var vaccinations = await _vaccinationRepo.GetAllByChildIdAsync(childId);
            return vaccinations.Select(MapToResponse).ToList();
        }

        public async Task<VaccinationResponseDto?> ScheduleVaccinationAsync(Guid id, ScheduleVaccinationDto dto)
        {
            var vaccination = await _vaccinationRepo.GetByIdAsync(id);
            if (vaccination == null) return null;

            vaccination.ScheduledDate = dto.ScheduledDate;
            
            await _vaccinationRepo.UpdateAsync(vaccination);
            await _vaccinationRepo.SaveChangesAsync();

            return MapToResponse(vaccination);
        }

        public async Task<VaccinationResponseDto?> MarkAsTakenAsync(Guid id, DateTime takenDate)
        {
            var vaccination = await _vaccinationRepo.GetByIdAsync(id);
            if (vaccination == null) return null;

            vaccination.IsTaken = true;
            vaccination.TakenDate = takenDate;

            await _vaccinationRepo.UpdateAsync(vaccination);
            await _vaccinationRepo.SaveChangesAsync();

            return MapToResponse(vaccination);
        }

        public async Task DeleteVaccinationAsync(Guid id)
        {
            var vaccination = await _vaccinationRepo.GetByIdAsync(id);
            if (vaccination != null)
            {
                await _vaccinationRepo.RemoveAsync(vaccination);
                await _vaccinationRepo.SaveChangesAsync();
            }
        }

        private VaccinationResponseDto MapToResponse(Vaccination vaccination)
        {
            return new VaccinationResponseDto
            {
                Id = vaccination.Id,
                ChildId = vaccination.ChildID,
                VaccineName = vaccination.VaccineName,
                AgeGroup = vaccination.AgeGroup,
                DueDate = vaccination.DueDate,
                ScheduledDate = vaccination.ScheduledDate,
                TakenDate = vaccination.TakenDate,
                IsTaken = vaccination.IsTaken,
                Notes = vaccination.Notes
            };
        }
    }
}
