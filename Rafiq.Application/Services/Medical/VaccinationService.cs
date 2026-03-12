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
        private readonly IChildRepository _childRepository;

        public VaccinationService(IVaccinationRepository vaccinationRepo, IChildRepository childRepository)
        {
            _vaccinationRepo = vaccinationRepo;
            _childRepository = childRepository;
        }

        public async Task<VaccinationResponseDto> CreateVaccinationAsync(CreateVaccinationDto dto)
        {
            if (dto.ChildId == null || dto.ChildId == Guid.Empty)
            {
                throw new ArgumentException("ChildId is required.");
            }

            var child = await _childRepository.GetByIdAsync(dto.ChildId.Value);
            if (child == null)
            {
                throw new KeyNotFoundException("Child not found.");
            }

            var vaccination = new Vaccination
            {
                ChildID = dto.ChildId.Value,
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

            if (!dto.ScheduledDate.HasValue || dto.ScheduledDate.Value == default)
            {
                throw new ArgumentException("Scheduled date is required.");
            }

            vaccination.ScheduledDate = dto.ScheduledDate.Value;
            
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
