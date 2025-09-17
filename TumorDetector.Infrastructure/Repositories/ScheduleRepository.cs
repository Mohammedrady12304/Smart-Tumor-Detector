using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TumorDetecto.Core.IRepositories;
using TumorDetecto.Core.ModelsDtos.PatientDtos;
using TumorDetector.Core.Entities;
using TumorDetector.infrastructure.Data;

namespace TumorDetector.Infrastructure.Repositories
{
    public class ScheduleRepository : IScheduleRepository
    {
        public readonly ApplicationDbContext _context;

        public ScheduleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int?> GetClinicId(int scheduleId)
        {
            var schedule = await _context.Schedules.FirstOrDefaultAsync(x => x.Id == scheduleId);

            if (schedule == null)
            {
                return null;
            }
            return schedule.ClinicId;
        }

        public async Task<IEnumerable<Schedule>> GetClinicSchedulesById(int clinicId)
        => await _context.Schedules.Where(s => s.ClinicId == clinicId).ToListAsync();

        public bool IsPatientInClinic(PatientRateDto dto)
           => _context.Schedules.Any(s => s.ClinicId == dto.ClinicId && s.PatientId == dto.PatientId);
    }
}
